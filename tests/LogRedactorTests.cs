// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    /// <summary>Body logging and redaction (Settings-Spec section 5). Drives the real request path with a stub transport.</summary>
    public class LogRedactorTests
    {
        private StubHttpClient _http;
        private StubCredentialManager _creds;

        // Every JSON / form key of the built-in minimum list (Settings-Spec section 5).
        private static readonly string[] BuiltInKeys =
        {
            "password", "newPassword", "clientSecret", "accessToken", "refreshToken", "idToken", "token", "code",
            "codeVerifier", "secret", "apiKey", "privateKey", "otp", "mfaCode",
            "email", "emailAddress", "phoneNumber", "dateOfBirth", "birthDate", "address", "userName",
            "displayName", "uniqueDisplayName", "ip", "ipAddress", "deviceId",
        };

        // Every query parameter whose value is logged as ***.
        private static readonly string[] UrlSecretParams =
        {
            "access_token", "refresh_token", "id_token", "token", "code", "code_verifier",
            "client_secret", "password", "api_key", "signature",
        };

        [SetUp]
        public void SetUp()
        {
            _http = new StubHttpClient();
            _creds = new StubCredentialManager();
        }

        private static CapturingTraceDebugger Dbg(bool bodies, LogLevel level = LogLevel.Trace)
        {
            var d = new CapturingTraceDebugger();
            d.SetLevel(level);
            d.EnableBodyLogging(bodies);
            return d;
        }

        private HttpRequestBuilder Builder(CapturingTraceDebugger d) => new HttpRequestBuilder(_http, _creds, null, d);

        private void Send(HttpRequestBuilder b) => Async.Run(() => b.ExecuteAsync(CancellationToken.None));

        private static string Logs(CapturingTraceDebugger d) => string.Join("\n", d.TraceLogs);

        // Unique, letters-only marker so that it cannot be a substring of another marker or of normal text.
        private static string Marker(string name) => "ZQ" + Regex.Replace(name, "[^A-Za-z]", "") + "Mk";

        private static HttpResponse JsonResponse(string json, int status = 200) => new HttpResponse
        {
            StatusCode = status,
            Body = Encoding.UTF8.GetBytes(json),
            Headers = new Dictionary<string, List<string>> { ["Content-Type"] = new List<string> { "application/json" } },
        };

        private static void AssertNoMarker(string logs, string marker)
            => StringAssert.DoesNotContain(marker, logs, "marker must not reach the log");

        [Test]
        public void Conformance_NoMarkerReachesLog_WithBodyLoggingAndTrace()
        {
            var d = Dbg(bodies: true);
            var markers = new List<string>();
            string Mk(string name) { var m = Marker(name); markers.Add(m); return m; }

            // Headers: request side (response Set-Cookie is included in the response below).
            var auth = Mk("bearer");
            var builder = Builder(d).Post("https://example.com/api/v1/things?" +
                    string.Join("&", UrlSecretParams.Select(p => p + "=" + Mk("url " + p))) + "&keep=visible#" + Mk("fragment"))
                .WithHeader("Authorization", "Bearer " + auth)
                .WithHeader("Proxy-Authorization", "Basic " + Mk("proxy"))
                .WithHeader("Cookie", "session=" + Mk("cookie"))
                .WithHeader("X-Api-Key", Mk("xapikey"))
                .WithHeader("X-Auth-Token", Mk("xauthtoken"));

            // JSON body: every key of the built-in list, one of them in SCREAMING_SNAKE form, plus nested objects and arrays.
            var json = new Dictionary<string, object>();
            foreach (var k in BuiltInKeys) json[k] = Mk("json " + k);
            json["CLIENT_SECRET"] = Mk("json upper");
            json["nested"] = new Dictionary<string, object>
            {
                ["inner"] = new List<object>
                {
                    new Dictionary<string, object> { ["secret"] = Mk("nested secret") },
                    new Dictionary<string, object> { ["keep"] = "visible" },
                },
            };
            builder.WithJSONBody(json);
            Send(builder);

            // Form body: every key of the built-in list and every URL secret name, as form fields.
            var form = Builder(d).Post("https://example.com/api/v1/form");
            foreach (var k in BuiltInKeys) form.WithFormParam(k, Mk("form " + k));
            foreach (var p in UrlSecretParams) form.WithFormParam(p, Mk("formurl " + p));
            Send(form);

            // Response: JSON with every key, and a Set-Cookie header.
            var respJson = new Dictionary<string, object>();
            foreach (var k in BuiltInKeys) respJson[k] = Mk("resp " + k);
            _http.ResponseToReturn = JsonResponse(ToJson(respJson));
            _http.ResponseToReturn.Headers["Set-Cookie"] = new List<string> { Mk("setcookie") };
            Send(Builder(d).Get("https://example.com/api/v1/resp"));

            var logs = Logs(d);
            StringAssert.Contains("[HTTP REQ]", logs, "the request path must have logged");
            StringAssert.Contains("[HTTP RES]", logs, "the response path must have logged");
            StringAssert.Contains("Authorization=Bearer ***", logs);
            StringAssert.Contains("\"password\":\"***\"", logs);
            StringAssert.Contains("access_token=***", logs);
            StringAssert.Contains("keep=visible", logs);
            foreach (var m in markers) AssertNoMarker(logs, m);
        }

        private static string ToJson(object o) => Newtonsoft.Json.JsonConvert.SerializeObject(o);

        [Test]
        public void BodyLoggingOff_NoBodyText()
        {
            var d = Dbg(bodies: false);
            var m = Marker("off body");
            Send(Builder(d).Post("https://example.com/api/v1/x").WithJSONBody(new Dictionary<string, object> { ["note"] = m }));
            var logs = Logs(d);
            StringAssert.DoesNotContain("body=", logs);
            AssertNoMarker(logs, m);
        }

        [Test]
        public void LevelAboveTrace_NoTraceLogAtAll()
        {
            var d = Dbg(bodies: true, level: LogLevel.Debug);
            var m = Marker("level body");
            Send(Builder(d).Post("https://example.com/api/v1/x").WithJSONBody(new Dictionary<string, object> { ["note"] = m }));
            Assert.AreEqual(0, d.TraceLogs.Count, "no trace log may be produced above Trace level");
            AssertNoMarker(Logs(d), m);
        }

        [Test]
        public void NonJsonContentType_LoggedAsByteCount()
        {
            var d = Dbg(bodies: true);
            var m = Marker("html");
            var html = "<html>" + m + "</html>";
            _http.ResponseToReturn = new HttpResponse
            {
                StatusCode = 200,
                Body = Encoding.UTF8.GetBytes(html),
                Headers = new Dictionary<string, List<string>> { ["Content-Type"] = new List<string> { "text/html; charset=utf-8" } },
            };
            Send(Builder(d).Get("https://example.com/page"));
            var logs = Logs(d);
            StringAssert.Contains("body=<" + Encoding.UTF8.GetByteCount(html) + " bytes, text/html>", logs);
            AssertNoMarker(logs, m);
        }

        [Test]
        public void Multipart_LoggedAsByteCount()
        {
            var d = Dbg(bodies: true);
            var m = Marker("multipart");
            Send(Builder(d).Post("https://example.com/upload")
                .WithFormParam("note", m)
                .WithMultipartFile("file", new System.IO.MemoryStream(Encoding.UTF8.GetBytes(m)), "a.txt"));
            var logs = Logs(d);
            StringAssert.IsMatch(@"body=<\d+ bytes, multipart/form-data>", logs);
            AssertNoMarker(logs, m);
        }

        [Test]
        public void OAuthAndLogoutPaths_BodyNeverLogged()
        {
            var d = Dbg(bodies: true);
            var m = Marker("oauth password");
            var r = Marker("oauth response");
            _http.ResponseToReturn = JsonResponse("{\"access_token\":\"" + r + "\"}");
            Send(Builder(d).Post("https://example.com/iam/v3/oauth/token").WithFormParam("password", m));
            var reqLen = _http.LastRequest.Body.Length;
            var respLen = Encoding.UTF8.GetByteCount("{\"access_token\":\"" + r + "\"}");

            var logoutMarker = Marker("logout body");
            Send(Builder(d).Post("https://example.com/iam/v3/logout").WithJSONBody(new Dictionary<string, object> { ["x"] = logoutMarker }));

            var logs = Logs(d);
            StringAssert.Contains("body=<" + reqLen + " bytes>", logs);
            StringAssert.Contains("body=<" + respLen + " bytes>", logs);
            AssertNoMarker(logs, m);
            AssertNoMarker(logs, r);
            AssertNoMarker(logs, logoutMarker);
        }

        [Test]
        public void LargeBody_CappedAt4096WithTruncationMarker()
        {
            var d = Dbg(bodies: true);
            Send(Builder(d).Post("https://example.com/api/v1/big")
                .WithJSONBody(new Dictionary<string, object> { ["blob"] = new string('a', 6000) }));
            var total = _http.LastRequest.Body.Length;
            var reqLog = d.TraceLogs[0];   // the [HTTP REQ] line; its body field is the last one
            var idx = reqLog.IndexOf("body=", StringComparison.Ordinal);
            Assert.That(idx, Is.GreaterThanOrEqualTo(0), "body field expected");
            var bodyPart = reqLog.Substring(idx + "body=".Length);
            var suffix = "...(truncated, " + total + " bytes)";
            StringAssert.EndsWith(suffix, bodyPart);
            Assert.LessOrEqual(Encoding.UTF8.GetByteCount(bodyPart.Substring(0, bodyPart.Length - suffix.Length)), LogRedactor.MaxBodyLogBytes);
        }

        [Test]
        public void UnparsableJson_LoggedAsUnparsed()
        {
            var d = Dbg(bodies: true);
            var m = Marker("unparsed");
            var raw = "not json " + m;
            _http.ResponseToReturn = JsonResponse(raw);
            Send(Builder(d).Get("https://example.com/api/v1/x"));
            var logs = Logs(d);
            StringAssert.Contains("body=<" + Encoding.UTF8.GetByteCount(raw) + " bytes, unparsed>", logs);
            AssertNoMarker(logs, m);
        }

        [Test]
        public void LogRedactKeys_ExtraKeysMasked_DefaultsKept()
        {
            var d = Dbg(bodies: true);
            var a = Marker("extra one");
            var b = Marker("extra two");
            Send(Builder(d).WithLogRedactKeys(new[] { "custom_secret", " Partner-Ref " })
                .Post("https://example.com/api/v1/x")
                .WithJSONBody(new Dictionary<string, object> { ["customSecret"] = a, ["partner_ref"] = b, ["other"] = "visible" }));
            var logs = Logs(d);
            StringAssert.Contains("\"customSecret\":\"***\"", logs);
            StringAssert.Contains("\"partner_ref\":\"***\"", logs);
            StringAssert.Contains("\"other\":\"visible\"", logs);
            AssertNoMarker(logs, a);
            AssertNoMarker(logs, b);
        }

        [Test]
        public void NestedJsonAndArrays_Masked()
        {
            var d = Dbg(bodies: true);
            var m1 = Marker("nested password");
            var m2 = Marker("nested token");
            var m3 = Marker("array secret");
            var body = "{\"outer\":{\"inner\":[{\"password\":\"" + m1 + "\"},{\"deep\":{\"Token\":\"" + m2 + "\"}}],\"keep\":\"visible\"},"
                + "\"list\":[[\"plain\",{\"secret\":\"" + m3 + "\"}]]}";
            _http.ResponseToReturn = JsonResponse(body);
            Send(Builder(d).Get("https://example.com/api/v1/x"));
            var logs = Logs(d);
            StringAssert.Contains("\"password\":\"***\"", logs);
            StringAssert.Contains("\"Token\":\"***\"", logs);
            StringAssert.Contains("\"secret\":\"***\"", logs);
            StringAssert.Contains("\"keep\":\"visible\"", logs);
            StringAssert.Contains("\"plain\"", logs);
            AssertNoMarker(logs, m1);
            AssertNoMarker(logs, m2);
            AssertNoMarker(logs, m3);
        }

        [Test]
        public void Headers_BasicAuthAndSecretHeaders_Redacted()
        {
            var d = Dbg(bodies: false);
            var m = Marker("basic");
            Send(Builder(d).Get("https://example.com/api/v1/x")
                .WithHeader("Authorization", "Basic " + m)
                .WithHeader("cookie", "sid=" + m)
                .WithHeader("X-Auth-Token", m));
            var logs = Logs(d);
            StringAssert.Contains("Authorization=Basic ***", logs);
            StringAssert.Contains("cookie=***", logs);
            StringAssert.Contains("X-Auth-Token=***", logs);
            AssertNoMarker(logs, m);
        }

        [Test]
        public void Url_SecretQueryValuesAndFragmentRedacted()
        {
            var d = Dbg(bodies: false);
            var m = Marker("url");
            var f = Marker("fragment");
            Send(Builder(d).Get("https://example.com/x?access_token=" + m + "&keep=1&Client_Secret=" + m + "#" + f));
            var logs = Logs(d);
            StringAssert.Contains("https://example.com/x?access_token=***&keep=1&Client_Secret=***", logs);
            AssertNoMarker(logs, m);
            AssertNoMarker(logs, f);
        }

        [Test]
        public void Settings_LogRedactKeys_FromEnvCommaSeparated()
        {
            var s = SettingsLoader.Load(new SettingsLoadOptions
            {
                SearchDirs = new string[0],
                ReadFile = _ => null,
                Args = new string[0],
                GetEnv = n => n == "AB_LOG_REDACT_KEYS" ? "a_b, c-d ,," : null,
                Validate = false,
            });
            CollectionAssert.AreEqual(new[] { "a_b", "c-d" }, s.LogRedactKeys.ToArray());
        }

        [Test]
        public void Settings_LogRedactKeys_FromJsonArray_AndDefaultEmpty()
        {
            var s = SettingsLoader.Load(new SettingsLoadOptions
            {
                SearchDirs = new[] { "dir" },
                ReadFile = p => p.EndsWith(SettingsSchema.ConfigFileName, StringComparison.Ordinal)
                    ? "{\"log_redact_keys\": [\"x_key\", \"y-key\"]}" : null,
                Args = new string[0],
                GetEnv = _ => null,
                Validate = false,
            });
            CollectionAssert.AreEqual(new[] { "x_key", "y-key" }, s.LogRedactKeys.ToArray());
            Assert.AreEqual(0, SdkSettings.Defaults().LogRedactKeys.Count);
        }

        // Builds "<scheme>://<rest>" from a scheme name, so no plain-scheme URL prefix is written out in full.
        private static string Url(string scheme, string rest) => scheme + "://" + rest;

        [Test]
        public void RedactText_SecretQueryValue_IsMasked()
        {
            var text = "Request failed: " + Url("https", "x.example.com/a?access_token=SECRET1&x=1") + " timed out";
            Assert.AreEqual("Request failed: " + Url("https", "x.example.com/a?access_token=***&x=1") + " timed out",
                LogRedactor.RedactText(text));
        }

        [Test]
        public void RedactText_WebSocketAndHttpSchemes_AreRedacted()
        {
            Assert.AreEqual(Url("wss", "h/ws?token=***"), LogRedactor.RedactText(Url("wss", "h/ws?token=T1")));
            Assert.AreEqual(Url("ws", "h/ws?code=***"), LogRedactor.RedactText(Url("ws", "h/ws?code=C1")));
            Assert.AreEqual(Url("HTTPS", "h/p?password=***"), LogRedactor.RedactText(Url("HTTPS", "h/p?password=P1")));
        }

        [Test]
        public void RedactText_FragmentDropped()
        {
            Assert.AreEqual(Url("https", "h/p?a=1"), LogRedactor.RedactText(Url("https", "h/p?a=1#fragSECRET")));
        }

        [Test]
        public void RedactText_TrailingPunctuation_KeptOutsideUrl()
        {
            Assert.AreEqual(Url("https", "h/p?token=***") + ".", LogRedactor.RedactText(Url("https", "h/p?token=T1") + "."));
            Assert.AreEqual("(" + Url("https", "h/p?token=***") + ")", LogRedactor.RedactText("(" + Url("https", "h/p?token=T1") + ")"));
        }

        [Test]
        public void RedactText_MultipleUrls_AllRedacted()
        {
            var text = Url("https", "a/x?code=C1") + " then " + Url("wss", "b/y?refresh_token=R1&k=v");
            Assert.AreEqual(Url("https", "a/x?code=***") + " then " + Url("wss", "b/y?refresh_token=***&k=v"),
                LogRedactor.RedactText(text));
        }

        [Test]
        public void RedactText_NonWebScheme_Untouched()
        {
            var text = Url("ftp", "h/x?token=KEEP");
            Assert.AreEqual(text, LogRedactor.RedactText(text));
        }

        [Test]
        public void RedactText_NoUrl_NullAndEmpty_Unchanged()
        {
            Assert.AreEqual("plain text, token=abc", LogRedactor.RedactText("plain text, token=abc"));
            Assert.IsNull(LogRedactor.RedactText(null));
            Assert.AreEqual("", LogRedactor.RedactText(""));
        }

        [Test]
        public void HttpErrLine_ExceptionMessageWithSecretUrl_IsRedacted()
        {
            var d = Dbg(false);
            _http.ErrorToThrow = new System.Net.Http.HttpRequestException("boom " + Url("https", "h/p?access_token=LEAKME"));
            Assert.Throws<System.Net.Http.HttpRequestException>(() =>
                Async.Run(() => Builder(d).Get(Url("https", "h/q?x=1")).ExecuteAsync(CancellationToken.None)));
            var logs = Logs(d);
            StringAssert.Contains("[HTTP ERR]", logs);
            StringAssert.DoesNotContain("LEAKME", logs);
            StringAssert.Contains("access_token=***", logs);
        }
    }
}
