// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    [TestFixture]
    public class TokenStoragePersistenceTests
    {
        // ── In-memory stub storage ─────────────────────────────────────────
        private class StubTokenStorage : ITokenStorage
        {
            private readonly Dictionary<string, StoredTokenData> _store
                = new Dictionary<string, StoredTokenData>();
            public void Save(string key, StoredTokenData data) => _store[key] = data;
            public StoredTokenData Load(string key) =>
                _store.TryGetValue(key, out var d) ? d : null;
            public void Delete(string key) => _store.Remove(key);
        }

        // ── Stub device ID provider ────────────────────────────────────────
        private class StubDeviceIdProvider : IDeviceIdProvider
        {
            private readonly string _id;
            public StubDeviceIdProvider(string id) => _id = id;
            public string GetDeviceId() => _id;
        }

        private StubTokenStorage  _storage;
        private StubDeviceIdProvider _device;
        private DefaultCredentialManager _mgr;

        [SetUp]
        public void SetUp()
        {
            _storage = new StubTokenStorage();
            _device  = new StubDeviceIdProvider("test-device-id-abcdef");
            _mgr     = new DefaultCredentialManager(_storage, _device, "TestUser");
        }

        [Test]
        public void StoreToken_PersistsToStorage()
        {
            _mgr.StoreToken(new TokenData
            {
                AccessToken      = "access",
                RefreshToken     = "my-refresh-token",
                ExpiresIn        = 3600,
                RefreshExpiresIn = 86400,
                IssuedAt         = DateTime.UtcNow
            });

            var stored = _storage.Load("TestUser");
            Assert.IsNotNull(stored);
            Assert.IsFalse(string.IsNullOrEmpty(stored.EncodedRefreshToken));
            // Encoded value must differ from plain token
            Assert.AreNotEqual("my-refresh-token", stored.EncodedRefreshToken);
        }

        [Test]
        public void StoreToken_StoredToken_IsXorEncoded()
        {
            _mgr.StoreToken(new TokenData
            {
                AccessToken      = "access",
                RefreshToken     = "my-refresh-token",
                ExpiresIn        = 3600,
                RefreshExpiresIn = 86400,
                IssuedAt         = DateTime.UtcNow
            });

            var stored  = _storage.Load("TestUser");
            var encoder = new XorTokenEncoder("test-device-id-abcdef");
            var decoded = encoder.Decode(stored.EncodedRefreshToken);
            Assert.AreEqual("my-refresh-token", decoded);
        }

        [Test]
        public void LoadStoredRefreshToken_AfterStore_ReturnsPlainToken()
        {
            _mgr.StoreToken(new TokenData
            {
                AccessToken      = "access",
                RefreshToken     = "my-refresh-token",
                ExpiresIn        = 3600,
                RefreshExpiresIn = 86400,
                IssuedAt         = DateTime.UtcNow
            });

            // LoadStoredRefreshTokenAsync uses Task.FromResult internally — safe to block
            var result = _mgr.LoadStoredRefreshTokenAsync().GetAwaiter().GetResult();
            Assert.AreEqual("my-refresh-token", result);
        }

        [Test]
        public void LoadStoredRefreshToken_WhenEmpty_ReturnsNull()
        {
            var result = _mgr.LoadStoredRefreshTokenAsync().GetAwaiter().GetResult();
            Assert.IsNull(result);
        }

        [Test]
        public void LoadStoredRefreshToken_WhenExpired_ReturnsNull()
        {
            _mgr.StoreToken(new TokenData
            {
                AccessToken      = "access",
                RefreshToken     = "expired-token",
                ExpiresIn        = 3600,
                RefreshExpiresIn = 86400,
                IssuedAt         = DateTime.UtcNow
            });

            // Manually corrupt the expiry to simulate past expiry
            var stored = _storage.Load("TestUser");
            stored.ExpiresAt = DateTime.UtcNow.AddSeconds(-1);
            _storage.Save("TestUser", stored);

            var result = _mgr.LoadStoredRefreshTokenAsync().GetAwaiter().GetResult();
            Assert.IsNull(result);
        }

        [Test]
        public void ClearToken_DeletesFromStorage()
        {
            _mgr.StoreToken(new TokenData
            {
                AccessToken      = "access",
                RefreshToken     = "token",
                ExpiresIn        = 3600,
                RefreshExpiresIn = 86400,
                IssuedAt         = DateTime.UtcNow
            });

            _mgr.ClearToken();
            Assert.IsNull(_storage.Load("TestUser"));
        }
    }
}
