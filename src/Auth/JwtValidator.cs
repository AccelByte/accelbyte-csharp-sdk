// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// Pure RS256 JWT validator. No HTTP, no side effects.
// Validation order: format → alg → kid → signature → exp → iat clock skew
using AccelByte.SDK.Auth.Models;
using Newtonsoft.Json.Linq;
using System;
using System.Security.Cryptography;
using System.Text;

namespace AccelByte.SDK.Auth
{
    public class JwtValidator
    {
        private const double ClockSkewToleranceSeconds = 10.0;

        /// <summary>
        /// Extracts the kid from the JWT header without verifying the signature.
        /// Returns null if the token is malformed or has no kid.
        /// </summary>
        public string ExtractKid(string rawJwt)
        {
            try
            {
                var parts = rawJwt?.Split('.');
                if (parts == null || parts.Length != 3) return null;
                var headerJson = Encoding.UTF8.GetString(Base64UrlDecode(parts[0]));
                var header = JObject.Parse(headerJson);
                return (string)header["kid"];
            }
            catch { return null; }
        }

        /// <summary>Full RS256 validation against the supplied public key.</summary>
        public virtual JwtValidationResult Validate(string rawJwt, RsaPublicKey key)
        {
            if (string.IsNullOrEmpty(rawJwt))
                return new JwtValidationResult.MalformedJwt("Token is null or empty");

            var parts = rawJwt.Split('.');
            if (parts.Length != 3)
                return new JwtValidationResult.MalformedJwt($"Expected 3 parts, got {parts.Length}");

            JObject header;
            try
            {
                var headerJson = Encoding.UTF8.GetString(Base64UrlDecode(parts[0]));
                header = JObject.Parse(headerJson);
            }
            catch (Exception ex)
            {
                return new JwtValidationResult.MalformedJwt($"Header decode failed: {ex.Message}");
            }

            var alg = (string)header["alg"];
            if (alg != "RS256")
                return new JwtValidationResult.AlgorithmMismatch(alg ?? "(missing)");

            var kid = (string)header["kid"];
            if (string.IsNullOrEmpty(kid))
                return new JwtValidationResult.MalformedJwt("Missing kid in JWT header");

            byte[] signatureBytes;
            try
            {
                signatureBytes = Base64UrlDecode(parts[2]);
                // Strict: reject spare-bit/padding respellings (revocation hashes the raw token text).
                var canonical = Convert.ToBase64String(signatureBytes).Replace('+', '-').Replace('/', '_').TrimEnd('=');
                if (!string.Equals(canonical, parts[2], StringComparison.Ordinal))
                    return new JwtValidationResult.MalformedJwt("Signature is not canonical unpadded base64url");
            }
            catch (Exception ex)
            {
                return new JwtValidationResult.MalformedJwt($"Signature decode failed: {ex.Message}");
            }

            // Signing input is the raw bytes of "header.payload" (before the last dot)
            var signingInput = Encoding.UTF8.GetBytes(parts[0] + "." + parts[1]);

            try
            {
                using var rsa = RSA.Create();
                rsa.ImportParameters(key.ToRsaParameters());
                bool valid = rsa.VerifyData(signingInput, signatureBytes,
                    HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                if (!valid)
                    return new JwtValidationResult.SignatureMismatch();
            }
            catch
            {
                return new JwtValidationResult.SignatureMismatch();
            }

            JObject payload;
            string payloadJson;
            try
            {
                payloadJson = Encoding.UTF8.GetString(Base64UrlDecode(parts[1]));
                payload = JObject.Parse(payloadJson);
            }
            catch (Exception ex)
            {
                return new JwtValidationResult.MalformedJwt($"Payload decode failed: {ex.Message}");
            }

            var expToken = payload["exp"];
            if (expToken == null)
                return new JwtValidationResult.MalformedJwt("Missing exp claim");

            var expAt = DateTimeOffset.FromUnixTimeSeconds(expToken.Value<long>()).UtcDateTime;
            if (DateTime.UtcNow >= expAt)
                return new JwtValidationResult.TokenExpired(expAt);

            // iat — optional, clock skew ±10s
            DateTime? iatAt = null;
            var iatToken = payload["iat"];
            if (iatToken != null)
            {
                iatAt = DateTimeOffset.FromUnixTimeSeconds(iatToken.Value<long>()).UtcDateTime;
                if (iatAt.Value > DateTime.UtcNow.AddSeconds(ClockSkewToleranceSeconds))
                    return new JwtValidationResult.ClockSkewViolation(iatAt.Value);
            }

            return new JwtValidationResult.Ok(new JwtClaims(expAt, iatAt, payloadJson));
        }

        private static byte[] Base64UrlDecode(string s)
        {
            string padded = s.Replace('-', '+').Replace('_', '/');
            switch (padded.Length % 4)
            {
                case 0: break;
                case 2: padded += "=="; break;
                case 3: padded += "=";  break;
                default: throw new ArgumentException($"Invalid Base64URL string length (mod 4 = {padded.Length % 4}): '{s}'");
            }
            return Convert.FromBase64String(padded);
        }
    }
}
