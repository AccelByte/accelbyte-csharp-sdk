// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using NUnit.Framework;
using AccelByte.SDK.WsUtil;

namespace AccelByte.SDK.Tests.EditMode
{
    public class AwesomeFormatTests
    {
        [Test]
        public void DecodeArray_TrailingCommaForm_DropsTheEmptyElement()
        {
            CollectionAssert.AreEqual(new[] { "a", "b" }, AwesomeFormat.DecodeArray("[a,b,]"));
        }

        [Test]
        public void DecodeArray_CommaSpaceForm_TrimsEachElement()
        {
            CollectionAssert.AreEqual(new[] { "a", "b", "c" }, AwesomeFormat.DecodeArray("[a, b, c]"));
        }

        [Test]
        public void DecodeArray_Empty_ReturnsEmptyList()
        {
            Assert.AreEqual(0, AwesomeFormat.DecodeArray("").Count);
            Assert.AreEqual(0, AwesomeFormat.DecodeArray("[]").Count);
        }

        [Test]
        public void DecodeDict_JsonObject_ReturnsEntries()
        {
            var d = AwesomeFormat.DecodeDict<Dictionary<string, object>>("{\"k\":\"v\",\"n\":1}");
            Assert.IsNotNull(d);
            Assert.AreEqual(2, d.Count);
            Assert.AreEqual("v", d["k"]);
            Assert.AreEqual(1L, Convert.ToInt64(d["n"]));
        }

        [Test]
        public void DecodeDict_TypedValues_UsesGenericArgument()
        {
            var ports = AwesomeFormat.DecodeDict<Dictionary<string, long>>("{\"game\":7777}");
            Assert.IsNotNull(ports);
            Assert.AreEqual(7777L, ports["game"]);
        }

        [Test]
        public void DecodeDict_DateLikeString_StaysString()
        {
            var d = AwesomeFormat.DecodeDict<Dictionary<string, object>>("{\"t\":\"2026-01-01T00:00:00Z\"}");
            Assert.IsNotNull(d);
            Assert.IsInstanceOf<string>(d["t"]);
            Assert.AreEqual("2026-01-01T00:00:00Z", d["t"]);
        }

        [Test]
        public void DecodeDict_EmptyObject_ReturnsEmptyDictionary()
        {
            var d = AwesomeFormat.DecodeDict<Dictionary<string, object>>("{}");
            Assert.IsNotNull(d);
            Assert.AreEqual(0, d.Count);
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("   ")]
        [TestCase("null")]
        [TestCase("not json")]
        [TestCase("{bad")]
        [TestCase("[1,2]")]
        [TestCase("\"text\"")]
        [TestCase("{\"a\":\"x\"}")]
        public void DecodeDict_NullEmptyOrUnparsable_ReturnsNull(string raw)
        {
            // The last case is valid JSON whose values do not fit Dictionary<string, long>.
            Assert.IsNull(AwesomeFormat.DecodeDict<Dictionary<string, long>>(raw));
        }

        [Test]
        public void DecodeDict_NeverThrows_ForAnyInput()
        {
            Assert.DoesNotThrow(() => AwesomeFormat.DecodeDict<Dictionary<string, object>>("{\"a\":"));
            Assert.DoesNotThrow(() => AwesomeFormat.DecodeDict<Dictionary<string, object>>("\u0000"));
        }
    }
}
