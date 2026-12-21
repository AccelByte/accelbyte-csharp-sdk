// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using NUnit.Framework;
using Newtonsoft.Json;
using AccelByte.SDK.Auth.Models;

namespace AccelByte.SDK.Tests.EditMode.Auth
{
    public class JwksParsingTests
    {
        [Test]
        public void JwkSet_Parse_SingleKey_ExtractsFields()
        {
            const string json = @"{
                ""keys"": [{
                    ""kty"": ""RSA"",
                    ""use"": ""sig"",
                    ""kid"": ""key-abc"",
                    ""n"": ""modulus-value"",
                    ""e"": ""AQAB""
                }]
            }";

            var jwkSet = JsonConvert.DeserializeObject<JwkSet>(json);

            Assert.AreEqual(1, jwkSet.Keys.Count);
            var key = jwkSet.Keys[0];
            Assert.AreEqual("RSA",           key.Kty);
            Assert.AreEqual("sig",           key.Use);
            Assert.AreEqual("key-abc",       key.Kid);
            Assert.AreEqual("modulus-value", key.N);
            Assert.AreEqual("AQAB",          key.E);
        }

        [Test]
        public void JwkSet_Parse_MultipleKeys_AllParsed()
        {
            const string json = @"{
                ""keys"": [
                    {""kty"":""RSA"",""use"":""sig"",""kid"":""key-1"",""n"":""mod1"",""e"":""AQAB""},
                    {""kty"":""RSA"",""use"":""sig"",""kid"":""key-2"",""n"":""mod2"",""e"":""AQAB""}
                ]
            }";

            var jwkSet = JsonConvert.DeserializeObject<JwkSet>(json);
            Assert.AreEqual(2, jwkSet.Keys.Count);
            Assert.AreEqual("key-1", jwkSet.Keys[0].Kid);
            Assert.AreEqual("key-2", jwkSet.Keys[1].Kid);
        }

        [Test]
        public void RsaPublicKey_FromJwkKey_PreservesFields()
        {
            var jwkKey = new JwkKey { Kid = "k1", N = "nnn", E = "AQAB", Kty = "RSA", Use = "sig" };
            var rsa = RsaPublicKey.FromJwkKey(jwkKey);

            Assert.AreEqual("k1",   rsa.Kid);
            Assert.AreEqual("nnn",  rsa.Modulus);
            Assert.AreEqual("AQAB", rsa.Exponent);
        }
    }
}
