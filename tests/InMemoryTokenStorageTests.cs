// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Reflection;
using System.Threading.Tasks;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    [TestFixture]
    public class InMemoryTokenStorageTests
    {
        private class FixedDevice : IDeviceIdProvider
        {
            public string GetDeviceId() => "dev-in-memory-test";
        }

        private static StoredTokenData Sample(string token) => new StoredTokenData
        {
            EncodedRefreshToken = token,
            ExpiresAt = new DateTime(2030, 1, 2, 3, 4, 5, DateTimeKind.Utc),
        };

        [Test]
        public void SaveThenLoad_RoundTrips()
        {
            var storage = new InMemoryTokenStorage();
            storage.Save("LastLoginUser", Sample("enc-1"));

            var loaded = storage.Load("LastLoginUser");
            Assert.IsNotNull(loaded);
            Assert.AreEqual("enc-1", loaded.EncodedRefreshToken);
            Assert.AreEqual(new DateTime(2030, 1, 2, 3, 4, 5, DateTimeKind.Utc), loaded.ExpiresAt);
        }

        [Test]
        public void Load_UnknownKey_ReturnsNull()
        {
            Assert.IsNull(new InMemoryTokenStorage().Load("missing"));
        }

        [Test]
        public void Save_OverwritesSameKey()
        {
            var storage = new InMemoryTokenStorage();
            storage.Save("k", Sample("first"));
            storage.Save("k", Sample("second"));
            Assert.AreEqual("second", storage.Load("k").EncodedRefreshToken);
        }

        [Test]
        public void Delete_RemovesEntry()
        {
            var storage = new InMemoryTokenStorage();
            storage.Save("k", Sample("x"));
            storage.Delete("k");
            Assert.IsNull(storage.Load("k"));
        }

        [Test]
        public void Delete_UnknownKey_IsNoOp()
        {
            Assert.DoesNotThrow(() => new InMemoryTokenStorage().Delete("never-saved"));
        }

        [Test]
        public void TwoInstances_DoNotShareData()
        {
            var a = new InMemoryTokenStorage();
            var b = new InMemoryTokenStorage();
            a.Save("k", Sample("only-in-a"));

            Assert.IsNotNull(a.Load("k"));
            Assert.IsNull(b.Load("k"));
        }

        [Test]
        public void Load_ReturnsCopy_CallerMutationDoesNotChangeStore()
        {
            var storage = new InMemoryTokenStorage();
            storage.Save("k", Sample("orig"));
            storage.Load("k").EncodedRefreshToken = "mutated";
            Assert.AreEqual("orig", storage.Load("k").EncodedRefreshToken);
        }

        [Test]
        public void NullKey_IsIgnored()
        {
            var storage = new InMemoryTokenStorage();
            Assert.DoesNotThrow(() => storage.Save(null, Sample("x")));
            Assert.IsNull(storage.Load(null));
            Assert.DoesNotThrow(() => storage.Delete(null));
        }

        [Test]
        public void ConcurrentSaveAndLoad_AreThreadSafe()
        {
            var storage = new InMemoryTokenStorage();
            Parallel.For(0, 500, i =>
            {
                storage.Save("key-" + i, Sample("v-" + i));
                var got = storage.Load("key-" + i);
                if (got == null || got.EncodedRefreshToken != "v-" + i)
                    throw new InvalidOperationException("lost write for key-" + i);
            });
            for (int i = 0; i < 500; i++)
                Assert.AreEqual("v-" + i, storage.Load("key-" + i).EncodedRefreshToken);
        }

        [Test]
        public void NoOpTokenStorage_StillAvailable_AndRetainsNothing()
        {
            var storage = new NoOpTokenStorage();
            storage.Save("k", Sample("x"));
            Assert.IsNull(storage.Load("k"));
        }

        [Test]
        public void CredentialManager_NullStorage_DefaultsToInMemory()
        {
            var cm = new DefaultCredentialManager(null, new FixedDevice(), "LastLoginUser");
            var field = typeof(DefaultCredentialManager).GetField("storage", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsInstanceOf<InMemoryTokenStorage>(field.GetValue(cm));
        }

        [Test]
        public void AccelByteInstance_DefaultTokenStorage_IsInMemory()
        {
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame")
                    .WithDeviceIdProvider(new FixedDevice()));
            var field = typeof(DefaultCredentialManager).GetField("storage", BindingFlags.NonPublic | BindingFlags.Instance);
            Assert.IsInstanceOf<InMemoryTokenStorage>(field.GetValue(sdk.Credentials));
        }

        [Test]
        public void AccelByteInstance_DefaultStorage_StoreThenLoadRefreshToken_RoundTrips()
        {
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame")
                    .WithDeviceIdProvider(new FixedDevice()));
            var cm = (DefaultCredentialManager)sdk.Credentials;
            cm.StoreToken(new TokenData
            {
                AccessToken = "access",
                RefreshToken = "refresh-plain",
                ExpiresIn = 3600,
                RefreshExpiresIn = 86400,
                IssuedAt = DateTime.UtcNow,
            });

            var loaded = cm.LoadStoredRefreshTokenAsync().GetAwaiter().GetResult();
            Assert.AreEqual("refresh-plain", loaded);
        }

        [Test]
        public void AccelByteInstance_DefaultStorage_IsNotSharedAcrossInstances()
        {
            var cfg = new AccelByteConfig()
                .WithBaseURL("https://test.accelbyte.io")
                .WithClientID("client-abc")
                .WithNamespace("mygame")
                .WithDeviceIdProvider(new FixedDevice());
            var first = new AccelByteInstance(cfg);
            var second = new AccelByteInstance(cfg);
            ((DefaultCredentialManager)first.Credentials).StoreToken(new TokenData
            {
                AccessToken = "access",
                RefreshToken = "refresh-plain",
                ExpiresIn = 3600,
                RefreshExpiresIn = 86400,
                IssuedAt = DateTime.UtcNow,
            });

            Assert.IsNull(((DefaultCredentialManager)second.Credentials).LoadStoredRefreshTokenAsync().GetAwaiter().GetResult());
        }
    }
}
