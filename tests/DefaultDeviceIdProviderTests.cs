// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    [TestFixture]
    public class DefaultDeviceIdProviderTests
    {
        private string _tmpFile;

        [Test]
        public void HmacSha1Hex_MatchesKnownVector()
        {
            // RFC-style HMAC-SHA1 test vector (key "key").
            Assert.AreEqual("de7c9b85b8b78aa6bc8a7a36f70a90701c9db4d9",
                DefaultDeviceIdProvider.HmacSha1Hex("The quick brown fox jumps over the lazy dog", "key"));
        }

        [Test]
        public void HmacSha1Hex_EmptyKey_FallsBackToSingleZeroByte()
        {
            Assert.AreEqual(DefaultDeviceIdProvider.HmacSha1Hex("msg", "\u0000"),
                DefaultDeviceIdProvider.HmacSha1Hex("msg", ""));
        }

        [Test]
        public void PersistedId_WinsOverMac()
        {
            File.WriteAllText(_tmpFile, "persisted-id-123");
            var provider = new DefaultDeviceIdProvider(_tmpFile, "publisher-ns", "ns");
            Assert.AreEqual("persisted-id-123", provider.GetDeviceId());
        }

        [Test]
        public void DerivedId_IsPersisted_AndIsNotRawMac()
        {
            var id = new DefaultDeviceIdProvider(_tmpFile, "publisher-ns", "ns").GetDeviceId();
            Assert.AreEqual(id, File.ReadAllText(_tmpFile).Trim(), "derived id is persisted at the level 2 path");
            // The raw MAC (12 hex chars) is never returned or persisted.
            StringAssert.DoesNotMatch("^[0-9a-f]{12}$", id);
            Assert.IsTrue(id.Length == 40 || id.Length == 32, "HMAC-SHA1 hex (40) or new GUID (32)");
        }

        [Test]
        public void MacDerivedId_IsHmacOfLowestMac_KeyedWithPublisherNamespace()
        {
            var method = typeof(DefaultDeviceIdProvider).GetMethod("GetLowestMacAddress",
                BindingFlags.NonPublic | BindingFlags.Static);
            var mac = (string)method.Invoke(null, null);
            if (mac == null) Assert.Ignore("no non-loopback interface with a hardware address on this machine");

            var id = new DefaultDeviceIdProvider(_tmpFile, "publisher-ns", "ns").GetDeviceId();
            Assert.AreEqual(DefaultDeviceIdProvider.HmacSha1Hex(mac, "publisher-ns"), id);
        }

        [Test]
        public void MacDerivedId_FallsBackToNamespace_WhenPublisherEmpty()
        {
            var method = typeof(DefaultDeviceIdProvider).GetMethod("GetLowestMacAddress",
                BindingFlags.NonPublic | BindingFlags.Static);
            var mac = (string)method.Invoke(null, null);
            if (mac == null) Assert.Ignore("no non-loopback interface with a hardware address on this machine");

            var id = new DefaultDeviceIdProvider(_tmpFile, "", "ns").GetDeviceId();
            Assert.AreEqual(DefaultDeviceIdProvider.HmacSha1Hex(mac, "ns"), id);
        }

        [SetUp]
        public void SetUp()
        {
            _tmpFile = Path.Combine(Path.GetTempPath(), $"ab_test_device_{System.Guid.NewGuid():N}");
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(_tmpFile)) File.Delete(_tmpFile);
        }

        [Test]
        public void GetDeviceId_ReturnsNonEmpty()
        {
            var provider = new DefaultDeviceIdProvider(_tmpFile);
            Assert.IsFalse(string.IsNullOrEmpty(provider.GetDeviceId()));
        }

        [Test]
        public void GetDeviceId_IsStableAcrossCalls()
        {
            var provider = new DefaultDeviceIdProvider(_tmpFile);
            var id1 = provider.GetDeviceId();
            var id2 = provider.GetDeviceId();
            Assert.AreEqual(id1, id2);
        }

        [Test]
        public void GetDeviceId_IsStableAcrossInstances()
        {
            // First instance generates and persists the ID
            var id1 = new DefaultDeviceIdProvider(_tmpFile).GetDeviceId();
            // Second instance reads back the same ID from the file
            var id2 = new DefaultDeviceIdProvider(_tmpFile).GetDeviceId();
            Assert.AreEqual(id1, id2);
        }

        [Test]
        public void GetDeviceId_WhenFileDeleted_GeneratesNewId()
        {
            var id1 = new DefaultDeviceIdProvider(_tmpFile).GetDeviceId();
            File.Delete(_tmpFile);
            var id2 = new DefaultDeviceIdProvider(_tmpFile).GetDeviceId();
            // New ID may or may not match depending on MAC availability — just check non-empty
            Assert.IsFalse(string.IsNullOrEmpty(id2));
        }

        [Test]
        public void GetDeviceId_DifferentFilePaths_MayDiffer()
        {
            var fileA = _tmpFile + "_A";
            var fileB = _tmpFile + "_B";
            try
            {
                var idA = new DefaultDeviceIdProvider(fileA).GetDeviceId();
                var idB = new DefaultDeviceIdProvider(fileB).GetDeviceId();
                // Both must be non-empty — equality depends on whether MAC is available
                Assert.IsFalse(string.IsNullOrEmpty(idA));
                Assert.IsFalse(string.IsNullOrEmpty(idB));
            }
            finally
            {
                if (File.Exists(fileA)) File.Delete(fileA);
                if (File.Exists(fileB)) File.Delete(fileB);
            }
        }
    }
}
