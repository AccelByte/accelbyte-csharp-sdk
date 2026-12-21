// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Text;
using System.Threading;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    public class InMemoryCacheTests
    {
        private InMemoryCache _cache;

        [SetUp]
        public void SetUp() { _cache = new InMemoryCache(); }

        [Test]
        public void Set_ThenGet_ReturnsValue()
        {
            var val = Encoding.UTF8.GetBytes("hello");
            _cache.Set("key1", val, TimeSpan.Zero);
            var got = _cache.Get("key1");
            Assert.AreEqual(val, got);
        }

        [Test]
        public void Get_MissingKey_ReturnsNull()
        {
            Assert.IsNull(_cache.Get("nonexistent"));
        }

        [Test]
        public void Has_ExistingKey_ReturnsTrue()
        {
            _cache.Set("k", new byte[] { 1 }, TimeSpan.Zero);
            Assert.IsTrue(_cache.Has("k"));
        }

        [Test]
        public void Has_MissingKey_ReturnsFalse()
        {
            Assert.IsFalse(_cache.Has("missing"));
        }

        [Test]
        public void Remove_DeletesKey()
        {
            _cache.Set("k", new byte[] { 1 }, TimeSpan.Zero);
            _cache.Remove("k");
            Assert.IsNull(_cache.Get("k"));
        }

        [Test]
        public void Clear_RemovesAllKeys()
        {
            _cache.Set("a", new byte[] { 1 }, TimeSpan.Zero);
            _cache.Set("b", new byte[] { 2 }, TimeSpan.Zero);
            _cache.Clear();
            Assert.AreEqual(0, _cache.Size());
        }

        [Test]
        public void Set_WithTTL_ExpiresAfterDelay()
        {
            _cache.Set("expiring", new byte[] { 9 }, TimeSpan.FromMilliseconds(50));
            Assert.IsNotNull(_cache.Get("expiring")); // still valid

            Thread.Sleep(100); // wait for expiry

            Assert.IsNull(_cache.Get("expiring")); // should be expired now
        }

        [Test]
        public void Size_CountsOnlyLiveEntries()
        {
            _cache.Set("live", new byte[] { 1 }, TimeSpan.Zero);
            _cache.Set("dead", new byte[] { 2 }, TimeSpan.FromMilliseconds(50));
            Thread.Sleep(100);
            Assert.AreEqual(1, _cache.Size());
        }
    }
}
