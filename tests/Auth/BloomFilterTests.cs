// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Numerics;
using AccelByte.SDK.Auth;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace AccelByte.SDK.Tests.EditMode.Auth
{
    public class BloomFilterTests
    {
        [Test]
        public void BloomVectors()
        {
            var vectors = Fixtures.Section("bloomVectors");
            Assert.AreEqual(8, vectors.Count);
            var failures = new List<string>();
            foreach (var v in vectors)
            {
                var name = (string)v["name"];
                var f = BloomFilter.Create(Fixtures.OptLong(v, "m"), (long)v["k"], Fixtures.Words(v["bits"]));
                foreach (var t in v["insertedTokens"])
                    if (!f.MightContain((string)t)) failures.Add(name + " inserted " + Short((string)t));
                foreach (var p in v["probes"])
                    if (f.MightContain((string)p["token"]) != (bool)p["expected"]) failures.Add(name + " probe " + Short((string)p["token"]));
            }
            Assert.That(failures, Is.Empty);
        }

        private static string Short(string s) => s.Length > 40 ? s.Substring(0, 40) : s;

        [Test]
        public void BloomRejectsBadParameters()
        {
            var invalid = Fixtures.Section("bloomInvalid");
            Assert.AreEqual(5, invalid.Count);
            foreach (var v in invalid)
            {
                Assert.Throws<ArgumentException>(
                    () => BloomFilter.Create(Fixtures.OptLong(v, "m"), (long)v["k"], Fixtures.Words(v["bits"])),
                    (string)v["name"]);
            }
            Assert.Throws<ArgumentException>(() => BloomFilter.Create(null, 13, new ulong[0]));
            Assert.Throws<ArgumentException>(() => BloomFilter.Create(null, 13, null));
        }

        [Test]
        public void BloomRejectsBadParametersThroughTokenValidator()
        {
            var jwt = Fixtures.Jwt("valid");
            foreach (var v in Fixtures.Section("bloomInvalid"))
            {
                var env = new TestEnv(Fixtures.Token("valid"));
                env.BloomOverride = new BloomParams(Fixtures.OptLong(v, "m"), (long)v["k"], Fixtures.Words(v["bits"]));
                var tv = TestEnv.Validator(env, new TokenValidatorOptions());
                var r = Async.Run(() => tv.ValidateAsync(jwt, new ValidateOptions()));
                Assert.IsInstanceOf<TokenValidationResult.Unavailable>(r, (string)v["name"]);
            }
        }

        [Test]
        public void WordsAreUnsigned64Bit()
        {
            Assert.AreEqual(ulong.MaxValue, BloomParams.WordOf(BigInteger.Parse("18446744073709551615")));
            Assert.AreEqual(9223372036854775808UL, BloomParams.WordOf(BigInteger.Parse("9223372036854775808")));
            Assert.AreEqual(7UL, BloomParams.WordOf(7L));
            Assert.AreEqual(7UL, BloomParams.WordOf(7));
            Assert.AreEqual(ulong.MaxValue, BloomParams.WordOf(ulong.MaxValue));
            Assert.AreEqual(ulong.MaxValue, BloomParams.WordOf("18446744073709551615"));
            Assert.Throws<ArgumentException>(() => BloomParams.WordOf(BigInteger.Parse("18446744073709551616")));
            Assert.Throws<ArgumentException>(() => BloomParams.WordOf(-1L));
            Assert.Throws<ArgumentException>(() => BloomParams.WordOf(1.0e19));
            Assert.Throws<ArgumentException>(() => BloomParams.WordOf("x"));
            Assert.Throws<ArgumentException>(() => BloomParams.WordOf(null));
        }

        [Test]
        public void NewtonsoftParsesBigWordsExactly()
        {
            var j = JArray.Parse("[18446744073709551615, 9223372036854775808, 3]");
            Assert.AreEqual(ulong.MaxValue, Fixtures.Word(j[0]));
            Assert.AreEqual(9223372036854775808UL, Fixtures.Word(j[1]));
            Assert.AreEqual(3UL, Fixtures.Word(j[2]));
        }
    }
}
