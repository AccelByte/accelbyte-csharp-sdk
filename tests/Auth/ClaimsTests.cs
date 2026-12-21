// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Text;
using AccelByte.SDK.Auth;
using NUnit.Framework;

namespace AccelByte.SDK.Tests.EditMode.Auth
{
    public class ClaimsTests
    {
        private static string Enc(string s) =>
            Convert.ToBase64String(Encoding.UTF8.GetBytes(s)).TrimEnd('=').Replace('+', '-').Replace('/', '_');

        private static ClaimsParseResult ParsePayload(string json) => Claims.ParseAccessToken("a." + Enc(json) + ".c");

        private static Claims Ok(ClaimsParseResult r)
        {
            Assert.IsInstanceOf<ClaimsParseResult.Ok>(r);
            return ((ClaimsParseResult.Ok)r).Claims;
        }

        [Test]
        public void ParseAccessTokenMalformed()
        {
            var cases = new Dictionary<string, string>
            {
                ["empty"] = Fixtures.Jwt("empty_string"),
                ["two_parts"] = Fixtures.Jwt("malformed_two_parts"),
                ["four_parts"] = "a.b.c.d",
                ["non_base64"] = "a.!!!.c",
                ["non_json_payload"] = "a." + Enc("not json") + ".c",
                ["json_null"] = "a." + Enc("null") + ".c",
                ["json_array"] = "a." + Enc("[1]") + ".c",
                ["trailing_garbage"] = "a." + Enc("{} x") + ".c",
                ["wrong_types_permissions"] = "a." + Enc("{\"permissions\":\"x\"}") + ".c",
                ["boolean_exp"] = "a." + Enc("{\"exp\":true}") + ".c",
                ["boolean_iat"] = "a." + Enc("{\"iat\":false}") + ".c",
                ["string_exp"] = "a." + Enc("{\"exp\":\"1\"}") + ".c",
                ["boolean_action"] = "a." + Enc("{\"permissions\":[{\"Resource\":\"A\",\"Action\":true}]}") + ".c",
                ["float_action"] = "a." + Enc("{\"permissions\":[{\"Resource\":\"A\",\"Action\":6.0}]}") + ".c",
                ["aud_number"] = "a." + Enc("{\"aud\":5}") + ".c",
                ["aud_mixed_list"] = "a." + Enc("{\"aud\":[\"x\",1]}") + ".c",
                ["roles_not_strings"] = "a." + Enc("{\"roles\":[1]}") + ".c",
                ["namespace_number"] = "a." + Enc("{\"namespace\":1}") + ".c",
                ["permission_entry_not_object"] = "a." + Enc("{\"permissions\":[1]}") + ".c",
                ["exp_out_of_range"] = "a." + Enc("{\"exp\":1e400}") + ".c",
                ["exp_huge_integer"] = "a." + Enc("{\"exp\":99999999999999999999999}") + ".c",
                ["deeply_nested"] = "a." + Enc(new string('[', 5000)) + ".c",
            };
            foreach (var e in cases)
                Assert.IsInstanceOf<ClaimsParseResult.Failed>(Claims.ParseAccessToken(e.Value), e.Key);
            Assert.IsInstanceOf<ClaimsParseResult.Failed>(Claims.ParseAccessToken(null));
        }

        [Test]
        public void ParseAccessTokenFields()
        {
            var c = Ok(Claims.ParseAccessToken(Fixtures.Jwt("namespace_role_grant")));
            Assert.AreEqual("testns", c.Namespace);
            Assert.AreEqual("user-0001", c.Subject);
            Assert.AreEqual(4102444800L, c.ExpiresAt);
            Assert.AreEqual(1700000000L, c.IssuedAt);
            Assert.AreEqual("client-0001", c.ClientId);
            Assert.AreEqual("https://iam.test.example", c.Issuer);
            CollectionAssert.AreEqual(new[] { "testns" }, c.Audience);
            Assert.AreEqual(1, c.NamespaceRoles.Count);
            Assert.AreEqual("role-ns-1", c.NamespaceRoles[0].RoleId);
            Assert.AreEqual("testns", c.NamespaceRoles[0].Namespace);

            c = Ok(Claims.ParseAccessToken(Fixtures.Jwt("wildcard_grant")));
            Assert.AreEqual(1, c.Permissions.Count);
            Assert.AreEqual(new Permission("ADMIN:NAMESPACE:*:USER:*", 6), c.Permissions[0]);

            c = Ok(Claims.ParseAccessToken(Fixtures.Jwt("valid")));
            Assert.AreEqual("testpub", c.ParentNamespace);

            c = Ok(Claims.ParseAccessToken(Fixtures.Jwt("extend_namespace_mismatch")));
            Assert.AreEqual("othergame", c.ExtendNamespace);
        }

        [Test]
        public void AudienceStringOrList()
        {
            CollectionAssert.AreEqual(new[] { "x" }, Ok(ParsePayload("{\"aud\":\"x\"}")).Audience);
            CollectionAssert.AreEqual(new[] { "x", "y" }, Ok(ParsePayload("{\"aud\":[\"x\",\"y\"]}")).Audience);
            Assert.IsEmpty(Ok(ParsePayload("{}")).Audience);
        }

        [Test]
        public void AbsentAndNullClaimsAreEmpty()
        {
            var c = Ok(ParsePayload("{\"sub\":null,\"roles\":null,\"permissions\":null}"));
            Assert.AreEqual("", c.Subject);
            Assert.IsEmpty(c.Roles);
            Assert.IsEmpty(c.Permissions);
            Assert.AreEqual(0L, c.IssuedAt);
        }

        [Test]
        public void NumbersAreExactAndFloatTimesTruncate()
        {
            var c = Ok(ParsePayload("{\"exp\":4102444800,\"iat\":1700000000.9}"));
            Assert.AreEqual(4102444800L, c.ExpiresAt);
            Assert.AreEqual(1700000000L, c.IssuedAt);
        }

        [Test]
        public void DateLikeStringsStayStrings()
        {
            Assert.AreEqual("2020-01-01T00:00:00Z", Ok(ParsePayload("{\"sub\":\"2020-01-01T00:00:00Z\"}")).Subject);
        }

        [Test]
        public void FieldLookupIsExactCase()
        {
            // Same keys as JwtValidator uses for exp/iat: a differently cased key is not the claim.
            Assert.AreEqual("", Ok(ParsePayload("{\"Namespace\":\"ns\"}")).Namespace);
            Assert.AreEqual(0L, Ok(ParsePayload("{\"Iat\":5}")).IssuedAt);
        }

        [Test]
        public void JwtValidatorExposesFullPayload()
        {
            var jwks = new JwksCache(new JwksHttp(Fixtures.JwksJson()),
                new InMemorySettings("https://test.example.com", "client", "secret", "ns"));
            var jwt = new JwtValidator();
            var tok = Fixtures.Jwt("wildcard_grant");
            var key = Async.Run(() => jwks.GetKeyAsync(jwt.ExtractKid(tok)));
            var res = jwt.Validate(tok, key);
            Assert.IsInstanceOf<JwtValidationResult.Ok>(res);
            var claims = ((JwtValidationResult.Ok)res).Claims;
            Assert.That(claims.PayloadJson, Does.Contain("ADMIN:NAMESPACE:*:USER:*"));
            Assert.AreEqual(4102444800L, new DateTimeOffset(claims.Exp, TimeSpan.Zero).ToUnixTimeSeconds());
        }
    }
}
