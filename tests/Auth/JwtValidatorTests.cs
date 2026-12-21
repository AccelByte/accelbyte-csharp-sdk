// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// com.AccelByte.SDKv2/Tests/EditMode/Auth/JwtValidatorTests.cs
// Pure unit tests for JwtValidator. No network, no Unity runtime.
// Test key pair: RSA-2048 generated offline 2026-06-09.
using System;
using NUnit.Framework;
using AccelByte.SDK.Auth;
using AccelByte.SDK.Auth.Models;

namespace AccelByte.SDK.Tests.EditMode.Auth
{
    public class JwtValidatorTests
    {
        private JwtValidator _validator;
        private RsaPublicKey _key;

        // ── Test RSA-2048 key (offline-generated 2026-06-09) ────────────────────
        private const string Kid      = "test-key-id-001";
        private const string Modulus  = "lNRp-oMNwKRspRsId5WWMJijwvdvRsW835W3kHHDqk1ROARAWfcmQivrcL3DOuGYkweIc2rK6d7civ4MkMWf-pr5Bl-FxaJgzXST9nlGjVKZjpI46CFdZOdMy-5IUatRQAnuUBTq7sLMSqhD0fGSyDE8UIWLSS7JhjlquV0kyQZ4otkm60ATeqLmcMg1gr0UL6NTazlyvIKgqsuNU0HOv6nVkQZ7SUuWs_hdf3WtTtKL4O1RG3Q7WKkd5zNLYK9fNuRcvQhaT7hwqrb7EiCAGZt5X2utMMtd3y2kNFdK10VKdp5I6_4KwGEj1rew62hp3_VoQLTmbX3b4cvFv4Z_vw";
        private const string Exponent = "AQAB";

        // Valid token: exp=9999999999 (year 2286), iat=60s ago
        private const string ValidToken =
            "eyJhbGciOiJSUzI1NiIsImtpZCI6InRlc3Qta2V5LWlkLTAwMSJ9" +
            ".eyJzdWIiOiJ1c2VyMTIzIiwiZXhwIjo5OTk5OTk5OTk5LCJpYXQiOjE3ODA5ODY4MzZ9" +
            ".TNAVvDdrHrbAq3YdkT4e7Q0GNpCODC51uJMHcth_0RBHSBSyUONVq1z46CvFNMTyhcX6tA8PVs4SV6Adxvf37QR62V6mPjeI4cwYLweptsfD92wmyyey55c61pav8Z_eAOlGGgux5xnHSd_5rJCjSINIXGbYrLcoyq-VIOH67U88VME7bvJwcuZBNsj7FtUSIQTIaAZghxEc9ShmBHZymK-PZC5SRhQwUi3NKXZfkVRMUjf9A27l_OANOr9-OpKWEEpjdMrFRkZzOqRqndqqzmG3JUwsCBhC2uYNgls1fEhN8evL1OmsXd5PwI5R47yOciBo-V4hNAecw6AxcSZmrA";

        // Expired token: exp=1000 (Unix epoch ~1970)
        private const string ExpiredToken =
            "eyJhbGciOiJSUzI1NiIsImtpZCI6InRlc3Qta2V5LWlkLTAwMSJ9" +
            ".eyJzdWIiOiJ1c2VyMTIzIiwiZXhwIjoxMDAwLCJpYXQiOjE3ODA5ODY3OTZ9" +
            ".FKpRh45MjhTIqiTmsD-OZFk_4ExDgNQmUneSKkCdlZVLlQLgKm7iIHOc1xz6fQLw-cL06gMZtS24XYBkLABg1_gu0IXfi5rbJTB3nFQ4ARMA0ymRdz1PkTEJr1yNBjL7KCHjCu8atigyc_fu0Iy0LwWf7TEciV_vn2XOZGPCkJqqtuWaoMDmPxFRBHPGXwSHzHAlrUy4Gj-li68maEqPKT8PWLSwG-fRwEu682otlTXDEuyKDP8qtjzafM23reM3dlHRzO9bSuhXqUgvE7TIOMrPDWndJWe8R4ylTnlSgxsNTsCYu_oNQm-XxbWtu_XY9nEdWE-2ECfUQBgbkfttYg";

        // No exp claim
        private const string NoExpToken =
            "eyJhbGciOiJSUzI1NiIsImtpZCI6InRlc3Qta2V5LWlkLTAwMSJ9" +
            ".eyJzdWIiOiJ1c2VyMTIzIiwiaWF0IjoxNzgwOTg2ODM2fQ" +
            ".KcivguplT4lqdE24A6Dqs9_Jrm2T--CqdG1FdWgHYzRFES_WgVNUwgdDLb_gV631u6AeXyACnfcZmIxMExJVl8J-86pbDHUKofkOlSl4vO4BAuLsOcSjxISpk6UKU03Rp_5-vf4YyEcIeG53FEHNjDIJThGC-DXYu_FzGG8Rf7KYoT_Mqncqd6HbwKFuISta3mCPgEqmp0sfnfDkKMM9CVK7yvQ6Ql2Sk5ZyjubOjkfOZW42IqAzD7IUjXE9wMTEXDAD5HawppMFkdkqHb0C17_UcARekBnpHb7Nfqr46akN0867HwgPwR5PwMVspmSmYTdmWUmrmQE7EDbsViqw6Q";

        // alg=HS256 in header — algorithm mismatch
        private const string Hs256Token =
            "eyJhbGciOiJIUzI1NiIsImtpZCI6InRlc3Qta2V5LWlkLTAwMSJ9" +
            ".eyJzdWIiOiJ1c2VyMTIzIiwiZXhwIjo5OTk5OTk5OTk5LCJpYXQiOjE3ODA5ODY4MzZ9" +
            ".YyoW37l8GwEXrOdicmgFVJsavg3AGEKk7s8FWwwAgzGckqkp8u0rOvYRLF0WG-t7qXMhkkVA9JBKD9LkmMcopvfw560IbN6uUwC8w6JTURFshJWvM-Fv8G4-EQsfcMpUxThDzoBG5Li3Osuv_PQ429wNPAfVl15k7IZc7SswvIXxOC2g9_Wz82oDCh8Hk4w6_gW2hy6GoVE_u2GT4Py2l0hPeG2t1htyrefq-mhtIIsmQA2WtjmpA80B-bdscmUlRmxUcf3I7wtxY3cLsRFSd3F0alarr1EzThqNn35x3YJTetPXSXsOS6aiiR7szcaWodGdJAaFLplishIm6Br7Rg";

        // Tampered: valid token with last char of payload changed — signature mismatch
        private const string TamperedToken =
            "eyJhbGciOiJSUzI1NiIsImtpZCI6InRlc3Qta2V5LWlkLTAwMSJ9" +
            ".eyJzdWIiOiJ1c2VyMTIzIiwiZXhwIjo5OTk5OTk5OTk5LCJpYXQiOjE3ODA5ODY4MzZA" +
            ".TNAVvDdrHrbAq3YdkT4e7Q0GNpCODC51uJMHcth_0RBHSBSyUONVq1z46CvFNMTyhcX6tA8PVs4SV6Adxvf37QR62V6mPjeI4cwYLweptsfD92wmyyey55c61pav8Z_eAOlGGgux5xnHSd_5rJCjSINIXGbYrLcoyq-VIOH67U88VME7bvJwcuZBNsj7FtUSIQTIaAZghxEc9ShmBHZymK-PZC5SRhQwUi3NKXZfkVRMUjf9A27l_OANOr9-OpKWEEpjdMrFRkZzOqRqndqqzmG3JUwsCBhC2uYNgls1fEhN8evL1OmsXd5PwI5R47yOciBo-V4hNAecw6AxcSZmrA";

        // No kid in header
        private const string NoKidToken =
            "eyJhbGciOiJSUzI1NiJ9" +
            ".eyJzdWIiOiJ1c2VyMTIzIiwiZXhwIjo5OTk5OTk5OTk5LCJpYXQiOjE3ODA5ODY4MzZ9" +
            ".VZqxIdLmBCb20B_MYa26ZzWRjYdQXJavnRnxxKnE6x8fECciObUBe744tEl5oxAnzfoeL3PFxkagqvx25iuIOr30n-BKBUteVrbHOXqcXvTfgBq73fc4GORu1AZQVJLf_CAJCM8m6Jaf61llC8ICbzyqPnqcXW9W6EsYykgM3Qz83j_qaedLQsHiKhkuSG5qmo4l7VcAPG4nF2uzjjM23hpirQz1Q1rqhJTkRKygQKKdjZEhpOTTG9mUWOagLUVeyDfAio5dRCwMyakHSXSxmS-4VDErRtDJStSbIZQNiakwEG7OfTdjJRkYH74ahPJcidZ0m-iBDeItEzNmh8PleQ";

        // No iat claim — clock skew check is skipped, should be Ok
        private const string NoIatToken =
            "eyJhbGciOiJSUzI1NiIsImtpZCI6InRlc3Qta2V5LWlkLTAwMSJ9" +
            ".eyJzdWIiOiJ1c2VyMTIzIiwiZXhwIjo5OTk5OTk5OTk5fQ" +
            ".VdY9USD_zJKMRv4fX7B8iCreOQxAMTlKwBTDaMoY18E2eiJl08EvhAGqwDVQvo5Yb1mm_KDr09tO-4nS8svtPIj5l0M8Uy57BiftZBvHoH6mNI6FY_fvqFdS-u2JXOsvukZdQRwqfRnpDeHDXSfKP2Pb8h4hPL5_3Z_XHg2DZX1iufLzxvlEbuaEDzWG-EXsACltep4bpu0ekem_4nvc_KTZP-5_uEjbWg7u8fdGkVt2d40wvxMHd0Zhfe4VGbJeejorErtujg4KCd2YuYNXoCarp9TumzMV77t7tftzQI7TTNR_doMspDft7b9UmMTn5e06J0D15rlPeetV98ohCQ";
        // ────────────────────────────────────────────────────────────────────────

        [SetUp]
        public void SetUp()
        {
            _validator = new JwtValidator();
            _key = new RsaPublicKey(Kid, Modulus, Exponent);
        }

        [Test]
        public void Validate_ValidToken_ReturnsOk()
        {
            var result = _validator.Validate(ValidToken, _key);
            Assert.IsInstanceOf<JwtValidationResult.Ok>(result);
        }

        [Test]
        public void Validate_ValidToken_ClaimsExpIsPopulated()
        {
            var result = (JwtValidationResult.Ok)_validator.Validate(ValidToken, _key);
            Assert.Greater(result.Claims.Exp, DateTime.UtcNow);
        }

        [Test]
        public void Validate_ExpiredToken_ReturnsTokenExpired()
        {
            var result = _validator.Validate(ExpiredToken, _key);
            Assert.IsInstanceOf<JwtValidationResult.TokenExpired>(result);
        }

        [Test]
        public void Validate_MissingExpClaim_ReturnsMalformedJwt()
        {
            var result = _validator.Validate(NoExpToken, _key);
            var malformed = result as JwtValidationResult.MalformedJwt;
            Assert.IsNotNull(malformed);
            StringAssert.Contains("exp", malformed.Reason);
        }

        [Test]
        public void Validate_AlgorithmHS256_ReturnsAlgorithmMismatch()
        {
            var result = _validator.Validate(Hs256Token, _key);
            var mismatch = result as JwtValidationResult.AlgorithmMismatch;
            Assert.IsNotNull(mismatch);
            Assert.AreEqual("HS256", mismatch.Actual);
        }

        [Test]
        public void Validate_TamperedPayload_ReturnsSignatureMismatch()
        {
            var result = _validator.Validate(TamperedToken, _key);
            Assert.IsInstanceOf<JwtValidationResult.SignatureMismatch>(result);
        }

        [Test]
        public void Validate_MissingKidInHeader_ReturnsMalformedJwt()
        {
            var result = _validator.Validate(NoKidToken, _key);
            var malformed = result as JwtValidationResult.MalformedJwt;
            Assert.IsNotNull(malformed);
            StringAssert.Contains("kid", malformed.Reason);
        }

        [Test]
        public void Validate_MissingIat_ReturnsOk()
        {
            // iat is optional — missing iat skips clock skew check entirely
            var result = _validator.Validate(NoIatToken, _key);
            Assert.IsInstanceOf<JwtValidationResult.Ok>(result);
        }

        [Test]
        public void Validate_MalformedToken_TwoPartOnly_ReturnsMalformedJwt()
        {
            var result = _validator.Validate("onlytwoparts.here", _key);
            Assert.IsInstanceOf<JwtValidationResult.MalformedJwt>(result);
        }

        [Test]
        public void Validate_NullToken_ReturnsMalformedJwt()
        {
            var result = _validator.Validate(null, _key);
            Assert.IsInstanceOf<JwtValidationResult.MalformedJwt>(result);
        }

        [Test]
        public void ExtractKid_ValidToken_ReturnsKid()
        {
            var kid = _validator.ExtractKid(ValidToken);
            Assert.AreEqual(Kid, kid);
        }

        [Test]
        public void ExtractKid_MalformedToken_ReturnsNull()
        {
            // ExtractKid is best-effort — returns null on failure, does not throw
            var kid = _validator.ExtractKid("not.a.jwt");
            Assert.IsNull(kid);
        }

        // ── Clock skew tests — built at runtime so iat is truly in the future ──
        // These cannot use hardcoded tokens because iat must be relative to UtcNow.
        // We test the validator logic by constructing a token with a known-future iat
        // using the header+payload approach (signature will fail — we test before sig).
        // The validator checks alg BEFORE signature, so we can test iat indirectly
        // via the ExpiredToken (which has known-past exp). For clock skew specifically,
        // we rely on the NoIatToken (skipped) and the integration tests in Play Mode.
        //
        // The real clock skew test requires signing a JWT with iat=UtcNow+15 at runtime,
        // which requires the private key. The Play Mode test covers this via a live server
        // token. These unit tests cover all paths that don't need a runtime-signed token.
    }
}
