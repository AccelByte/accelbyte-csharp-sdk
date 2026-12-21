// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using AccelByte.SDK;
using AccelByte.SDK.Services.Dshub;

namespace AccelByte.SDK.Tests.EditMode
{
    /// <summary>Settings-Spec section 4 resolution rule: pure function, REST pipeline, WebSocket URL.</summary>
    public class ServiceUrlOverrideTests
    {
        private const string Base = "https://x.io";

        private static string R(string url, Dictionary<string, string> map, string baseUrl = Base, bool ws = false)
            => ConfigProviderExtensions.ResolveServiceUrl(url, baseUrl, k => map.TryGetValue(k, out var v) ? v : null, ws);

        private static Dictionary<string, string> M(params string[] kv)
        {
            var d = new Dictionary<string, string>();
            for (int i = 0; i < kv.Length; i += 2) d[kv[i]] = kv[i + 1];
            return d;
        }

        [Test]
        public void Resolve_MatchingService_ReplacesBaseAndSegment()
            => Assert.AreEqual("https://iam.internal/v3/oauth/token", R("https://x.io/iam/v3/oauth/token", M("iam", "https://iam.internal")));

        [Test]
        public void Resolve_NoOverride_Unchanged()
            => Assert.AreEqual("https://x.io/iam/v3/a", R("https://x.io/iam/v3/a", M()));

        [Test]
        public void Resolve_NonMatchingService_Unchanged()
            => Assert.AreEqual("https://x.io/basic/v1/a", R("https://x.io/basic/v1/a", M("iam", "https://iam.internal")));

        [Test]
        public void Resolve_EmptyOverrideValue_Ignored()
            => Assert.AreEqual("https://x.io/iam/v3/a", R("https://x.io/iam/v3/a", M("iam", "")));

        [Test]
        public void Resolve_KeyMatchesExactlyAndCaseSensitively()
        {
            Assert.AreEqual("https://x.io/iam/v3/a", R("https://x.io/iam/v3/a", M("IAM", "https://iam.internal")));
            Assert.AreEqual("https://x.io/iam/v3/a", R("https://x.io/iam/v3/a", M("iam2", "https://iam.internal")));
            Assert.AreEqual("https://x.io/iam/v3/a", R("https://x.io/iam/v3/a", M("ia", "https://iam.internal")));
        }

        [Test]
        public void Resolve_OverrideWithPath_KeepsPath()
            => Assert.AreEqual("https://gw.example.com/iam-v2/v3/a", R("https://x.io/iam/v3/a", M("iam", "https://gw.example.com/iam-v2")));

        [Test]
        public void Resolve_UrlWithoutBasePrefix_Untouched()
        {
            Assert.AreEqual("https://other.io/iam/v3/a", R("https://other.io/iam/v3/a", M("iam", "https://iam.internal")));
            Assert.AreEqual("https://x.iox/iam/v3/a", R("https://x.iox/iam/v3/a", M("iam", "https://iam.internal")));
        }

        [Test]
        public void Resolve_BaseUrlWithAndWithoutTrailingSlash()
        {
            var m = M("iam", "https://iam.internal");
            Assert.AreEqual("https://iam.internal/v3/a", R("https://x.io/iam/v3/a", m, "https://x.io"));
            Assert.AreEqual("https://iam.internal/v3/a", R("https://x.io/iam/v3/a", m, "https://x.io/"));
            Assert.AreEqual("https://iam.internal/v3/a", R("https://x.io/iam/v3/a", m, "https://x.io//"));
        }

        [Test]
        public void Resolve_DoubleSlashAfterTrailingSlashBase_Rewritten()
            => Assert.AreEqual("https://iam.internal/v3/a", R("https://x.io//iam/v3/a", M("iam", "https://iam.internal"), "https://x.io/"));

        [Test]
        public void Resolve_OverrideTrailingSlashes_Removed()
            => Assert.AreEqual("https://iam.internal/v3/a", R("https://x.io/iam/v3/a", M("iam", "https://iam.internal//")));

        [Test]
        public void Resolve_QueryString_Preserved()
        {
            var m = M("iam", "https://iam.internal/");
            Assert.AreEqual("https://iam.internal/v3/a?x=1&y=2", R("https://x.io/iam/v3/a?x=1&y=2", m));
            Assert.AreEqual("https://iam.internal/?x=1", R("https://x.io/iam?x=1", m));
        }

        [Test]
        public void Resolve_NoPathAfterService_GetsTrailingSlash()
        {
            Assert.AreEqual("https://iam.internal/", R("https://x.io/iam", M("iam", "https://iam.internal")));
            Assert.AreEqual("https://iam.internal/", R("https://x.io/iam", M("iam", "https://iam.internal/")));
            Assert.AreEqual("https://iam.internal/", R("https://x.io/iam", M("iam", "https://iam.internal//")));
        }

        [Test]
        public void Resolve_QueryOnlyAfterService_GetsSlashBeforeQuery()
        {
            var m = M("iam", "https://iam.internal");
            Assert.AreEqual("https://iam.internal/?q=1", R("https://x.io/iam?q=1", m));
            Assert.AreEqual("https://gw.example.com/iam-v2/?q=1", R("https://x.io/iam?q=1", M("iam", "https://gw.example.com/iam-v2/")));
        }

        [Test]
        public void Resolve_Aliases()
        {
            Assert.AreEqual("https://gt.internal/v1/a", R("https://x.io/game-telemetry/v1/a", M("gametelemetry", "https://gt.internal")));
            Assert.AreEqual("https://legal.internal/v1/a", R("https://x.io/agreement/v1/a", M("legal", "https://legal.internal")));
            Assert.AreEqual("https://lq.internal/v1/a", R("https://x.io/login-queue/v1/a", M("loginqueue", "https://lq.internal")));
            // the segment spelling itself wins over the canonical key
            Assert.AreEqual("https://seg.internal/v1/a", R("https://x.io/agreement/v1/a", M("agreement", "https://seg.internal", "legal", "https://legal.internal")));
            // the canonical key does not apply to a different segment
            Assert.AreEqual("https://x.io/basic/v1/a", R("https://x.io/basic/v1/a", M("legal", "https://legal.internal")));
        }

        // plain-scheme URLs are built from parts (scheme + "://" + rest), never written as one literal
        private static string Plain(string scheme, string rest) => scheme + "://" + rest;

        [Test]
        public void Resolve_WebSocketScheme()
        {
            Assert.AreEqual("wss://lobby.internal/lobby/", R("https://x.io/lobby/", M("lobby", "https://lobby.internal/lobby"), ws: true));
            Assert.AreEqual("wss://lobby.internal/lobby/", R("https://x.io/lobby/", M("lobby", "wss://lobby.internal/lobby/"), ws: true));
            Assert.AreEqual("wss://x.io/chat/", R("https://x.io/chat/", M(), ws: true));
            // a non-WebSocket request keeps the override scheme as given
            Assert.AreEqual("wss://lobby.internal/v1/a", R("https://x.io/lobby/v1/a", M("lobby", "wss://lobby.internal")));
        }

        [TestCase("http", "lobby.internal/lobby")]
        [TestCase("ws", "lobby.internal/lobby")]
        [TestCase("http", "localhost:8080/lobby")]
        [TestCase("ws", "127.0.0.1:8080/lobby")]
        [TestCase("ws", "[::1]:8080/lobby")]
        public void Resolve_PlainScheme_AnyHost_IsInsecure_ForWebSocketAndRest(string scheme, string rest)
        {
            var ex = Assert.Throws<ConfigException>(() => R("https://x.io/lobby/", M("lobby", Plain(scheme, rest)), ws: true))!;
            Assert.AreEqual("ConfigError: insecure scheme is not allowed", ex.Message);
        }

        [Test]
        public void Resolve_PlainHttpOverrideOnRemoteHost_IsInsecure_ForRest()
        {
            var ex = Assert.Throws<ConfigException>(() => R("https://x.io/iam/v3/a", M("iam", Plain("http", "iam.internal"))))!;
            Assert.AreEqual("ConfigError: insecure scheme is not allowed", ex.Message);
        }

        [Test]
        public void Resolve_LoopbackPlainHttpOverride_IsInsecure_ForRest()
        {
            foreach (var host in new[] { "localhost:8080", "127.0.0.1:8080", "[::1]:8080" })
            {
                var ex = Assert.Throws<ConfigException>(() => R("https://x.io/iam/v3/a", M("iam", Plain("http", host))))!;
                Assert.AreEqual("ConfigError: insecure scheme is not allowed", ex.Message);
            }
        }

        [Test]
        public void Resolve_WebSocketFromBaseUrl_HttpsBecomesWss_PlainHttpIsRejectedOnAnyHost()
        {
            Assert.AreEqual("wss://x.io/chat/", R("https://x.io/chat/", M(), ws: true));
            foreach (var host in new[] { "localhost:8080", "x.io" })
            {
                var ex = Assert.Throws<ConfigException>(() => R(Plain("http", host) + "/chat/", M(), Plain("http", host), ws: true))!;
                Assert.AreEqual("ConfigError: insecure scheme is not allowed", ex.Message);
            }
        }

        private static SdkSettings LoadServiceUrls(string serviceUrlsJson)
        {
            var cfg = "{\"base_url\":\"https://x.io\",\"service_urls\":" + serviceUrlsJson + "}";
            return SettingsLoader.Load(new SettingsLoadOptions
            {
                SearchDirs = new List<string> { "/work" },
                ReadFile = p => p.Replace('\\', '/') == "/work/accelbyte_sdk_config.json" ? cfg : null,
                GetEnv = n => n == "AB_CLIENT_ID" ? "cid" : n == "AB_CLIENT_SECRET" ? "sec" : null,
                Args = new string[0],
                Validate = false,
            });
        }

        [Test]
        public void Validate_PlainServiceUrlOnRemoteHost_IsConfigError()
        {
            var s = LoadServiceUrls("{\"iam\":\"" + Plain("http", "iam.internal") + "\"}");
            var ex = Assert.Throws<ConfigException>(() => s.Validate())!;
            Assert.AreEqual("ConfigError: insecure scheme is not allowed", ex.Message);
            Assert.AreEqual("service_urls.iam", ex.Key);
        }

        [Test]
        public void Validate_LoopbackPlainServiceUrl_IsConfigError()
        {
            var ex = Assert.Throws<ConfigException>(() => LoadServiceUrls("{\"iam\":\"" + Plain("http", "localhost:8080") + "\"}").Validate())!;
            Assert.AreEqual("ConfigError: insecure scheme is not allowed", ex.Message);
        }

        // ---- real pipeline ----

        private class RecordingHttpClient : IHttpClient
        {
            public readonly List<string> Urls = new List<string>();
            public readonly Queue<int> Statuses = new Queue<int>();
            public event Action<HttpRequest, Exception> OnNetworkError;
            public event Action<HttpRequest, HttpResponse> OnServerError;
            public Task<HttpResponse> SendAsync(HttpRequest req, CancellationToken ct)
            {
                Urls.Add(req.URL);
                var status = Statuses.Count > 0 ? Statuses.Dequeue() : 200;
                return Task.FromResult(new HttpResponse { StatusCode = status, Body = new byte[0] });
            }
        }

        private static AccelByteInstance Instance(RecordingHttpClient http, string cfgJson)
        {
            var files = new Dictionary<string, string>
            {
                ["/work/accelbyte_sdk_config.json"] = cfgJson,
                ["/work/accelbyte_sdk_oauth.json"] = "{\"client_id\":\"cid\",\"client_secret\":\"sec\"}",
            };
            var provider = SettingsLoader.CreateProvider(new SettingsLoadOptions
            {
                SearchDirs = new List<string> { "/work" },
                ReadFile = p => files.TryGetValue(p.Replace('\\', '/'), out var c) ? c : null,
                GetEnv = n => null,
                Args = new string[0],
                Validate = false,
            });
            return new AccelByteInstance(new AccelByteConfig()
                .WithConfigProvider(provider)
                .WithHttpClient(http)
                .WithCredentialManager(new StubCredentialManager()));
        }

        private const string Cfg =
            "{\"base_url\":\"https://x.io/\",\"service_urls\":{\"iam\":\"https://iam.internal/\"," +
            "\"gametelemetry\":\"https://gt.internal\",\"dshub\":\"wss://dshub.internal/dshub/\"}}";

        private static string Send(AccelByteInstance sdk, RecordingHttpClient http, string url)
        {
            sdk.Raw().Get(url).ExecuteAsync(CancellationToken.None).GetAwaiter().GetResult();
            return http.Urls[http.Urls.Count - 1];
        }

        [Test]
        public void Pipeline_MatchingService_Rewritten()
        {
            var http = new RecordingHttpClient();
            var sdk = Instance(http, Cfg);
            Assert.AreEqual("https://iam.internal/v3/oauth/token", Send(sdk, http, sdk.Config.BaseURL() + "/iam/v3/oauth/token"));
        }

        [Test]
        public void Pipeline_NonMatchingService_Untouched()
        {
            var http = new RecordingHttpClient();
            var sdk = Instance(http, Cfg);
            Assert.AreEqual("https://x.io/basic/v1/a", Send(sdk, http, "https://x.io/basic/v1/a"));
        }

        [Test]
        public void Pipeline_AliasService_Rewritten()
        {
            var http = new RecordingHttpClient();
            var sdk = Instance(http, Cfg);
            Assert.AreEqual("https://gt.internal/v1/a", Send(sdk, http, "https://x.io/game-telemetry/v1/a"));
        }

        [Test]
        public void Pipeline_QueryString_FromBuilderAndInUrl_Preserved()
        {
            var http = new RecordingHttpClient();
            var sdk = Instance(http, Cfg);
            sdk.Raw().Get("https://x.io/iam/v3/a?z=0").WithQueryParam("k", "a b").ExecuteAsync(CancellationToken.None).GetAwaiter().GetResult();
            Assert.AreEqual("https://iam.internal/v3/a?z=0&k=a%20b", http.Urls[0]);
        }

        [Test]
        public void Pipeline_TrailingSlashOnBaseAndOverride()
        {
            var http = new RecordingHttpClient();
            var sdk = Instance(http, Cfg); // base_url "https://x.io/" and iam override "https://iam.internal/"
            Assert.AreEqual("https://iam.internal/v3/a", Send(sdk, http, "https://x.io/iam/v3/a"));
        }

        [Test]
        public void Pipeline_Retry_ResendsRewrittenUrl_WithoutRewritingAgain()
        {
            var http = new RecordingHttpClient();
            http.Statuses.Enqueue(503);
            http.Statuses.Enqueue(503);
            // override that itself starts with the base prefix would re-match if it were rewritten twice
            var sdk = Instance(http, "{\"base_url\":\"https://x.io\",\"service_urls\":{\"iam\":\"https://x.io/iam/v2\"}}");
            sdk.Raw().Get("https://x.io/iam/v3/a").WithRetry(new ExponentialRetry(3, 1, 5, 2.0, 0.25))
                .ExecuteAsync(CancellationToken.None).GetAwaiter().GetResult();
            Assert.AreEqual(3, http.Urls.Count);
            Assert.That(http.Urls, Is.All.EqualTo("https://x.io/iam/v2/v3/a"));
        }

        [Test]
        public void WebSocket_DshubConnectUrl_UsesOverride()
        {
            var http = new RecordingHttpClient();
            var sdk = Instance(http, Cfg);
            var sock = new StubWebSocketConnection();
            new DshubWsService(sdk, sock).ConnectAsync().GetAwaiter().GetResult();
            Assert.AreEqual("wss://dshub.internal/dshub/", sock.LastUrl);
        }

        [Test]
        public void WebSocket_NoOverride_UsesBaseUrlWithWssScheme()
        {
            var http = new RecordingHttpClient();
            var sdk = Instance(http, "{\"base_url\":\"https://x.io\"}");
            var sock = new StubWebSocketConnection();
            new DshubWsService(sdk, sock).ConnectAsync().GetAwaiter().GetResult();
            Assert.AreEqual("wss://x.io/dshub", sock.LastUrl);
        }
    }
}
