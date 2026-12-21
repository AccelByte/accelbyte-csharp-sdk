// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AccelByte.SDK.Auth;
using Newtonsoft.Json.Linq;
using NUnit.Framework;

namespace AccelByte.SDK.Tests.EditMode.Auth
{
    public class TokenValidatorTests
    {
        private static readonly DateTimeOffset Base = new DateTimeOffset(2026, 12, 9, 0, 0, 0, TimeSpan.Zero);

        private static ValidateOptions OptionsOf(JToken tok)
        {
            var o = tok["options"];
            Permission perm = null;
            var p = o["permission"];
            if (p != null && p.Type != JTokenType.Null) perm = new Permission((string)p["resource"], (long)p["action"]);
            return new ValidateOptions { Permission = perm, Namespace = Fixtures.Text(o, "namespace"), UserId = Fixtures.Text(o, "userId") };
        }

        private static TokenValidatorOptions FromFixture(JToken tok)
        {
            var vo = tok["validatorOptions"];
            return new TokenValidatorOptions
            {
                ExpectedIssuer = Fixtures.Text(vo, "expectedIssuer"),
                ExpectedAudience = Fixtures.Text(vo, "expectedAudience"),
                RequirePermissionsClaim = Fixtures.Flag(vo, "requirePermissionsClaim"),
            };
        }

        private static string Jwt(JToken tok) => (string)tok["jwt"];

        private static Task<TokenValidationResult> Validate(TokenValidator v, JToken tok, ValidateOptions o = null, CancellationToken ct = default) =>
            v.ValidateAsync(Jwt(tok), o ?? OptionsOf(tok), ct);

        [Test]
        public void NonCanonicalSignatureSpellingsAreUnauthenticated()
        {
            const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789-_";
            var tok = Fixtures.Token("role_claim_grant");
            var jwt = Jwt(tok);
            var env = new TestEnv((JObject)tok);
            var v = TestEnv.Validator(env, FromFixture(tok));
            Assert.AreEqual("Ok", Async.Run(() => Validate(v, tok)).Outcome);

            var sig = jwt.Substring(jwt.LastIndexOf('.') + 1);
            Assert.AreEqual(342, sig.Length, "2048-bit signature: last char carries 4 spare bits");
            int canonical = alphabet.IndexOf(sig[sig.Length - 1]);
            Assert.AreEqual(0, canonical & 0xF, "fixture signature must be canonical");
            var failures = new List<string>();
            int tried = 0;
            for (int low = 1; low < 16; low++)
            {
                var spelled = jwt.Substring(0, jwt.Length - 1) + alphabet[canonical | low];
                tried++;
                var r = Async.Run(() => v.ValidateAsync(spelled, OptionsOf(tok), CancellationToken.None));
                if (r.Outcome != "Unauthenticated") failures.Add(spelled.Substring(spelled.Length - 4) + ": " + r.Outcome);
                else if (r.ToString().Contains(spelled)) failures.Add("message leaks token");
            }
            Assert.AreEqual(15, tried);
            Assert.That(failures, Is.Empty);
        }

        [Test]
        public void TokenOutcomes()
        {
            var tokens = Fixtures.Section("tokens");
            Assert.AreEqual(36, tokens.Count);
            var failures = new List<string>();
            foreach (var tok in tokens)
            {
                var env = new TestEnv((JObject)tok);
                var v = TestEnv.Validator(env, FromFixture(tok));
                var r = Async.Run(() => Validate(v, tok));
                if (r.Outcome != (string)tok["expected"]) failures.Add((string)tok["name"] + ": got " + r.Outcome + " want " + (string)tok["expected"]);
                if (r is TokenValidationResult.Ok ok && ok.Claims == null) failures.Add((string)tok["name"] + ": no claims");
            }
            Assert.That(failures, Is.Empty);
        }

        [Test]
        public void FailureMatrix()
        {
            var cases = Fixtures.Section("failureCases");
            Assert.AreEqual(19, cases.Count);
            var failures = new List<string>();
            foreach (var fc in cases)
            {
                var name = (string)fc["name"];
                var cfg = fc["config"];
                var clock = new MutableClock(Base);
                var steps = (JArray)fc["steps"];
                var env = new TestEnv(Fixtures.Token((string)steps[0]["token"]));
                var o = new TokenValidatorOptions
                {
                    RevocationTtl = TimeSpan.FromSeconds((long)cfg["revocationTtlSeconds"]),
                    RolePermissionTtl = TimeSpan.FromSeconds((long)cfg["rolePermissionTtlSeconds"]),
                    NamespaceContextTtl = TimeSpan.FromSeconds((long)cfg["namespaceContextTtlSeconds"]),
                    StaleGrace = TimeSpan.FromSeconds((long)cfg["staleGraceSeconds"]),
                    FailurePolicy = (string)cfg["failurePolicy"] == "FailOpen" ? FailurePolicy.FailOpen : FailurePolicy.FailClosed,
                    Clock = clock.Func,
                };
                var v = TestEnv.Validator(env, o);
                int si = 0;
                foreach (var st in steps)
                {
                    var tok = Fixtures.Token((string)st["token"]);
                    var pr = st["providers"];
                    env.Set(tok, (string)pr["revocation"], (string)pr["role"], (string)pr["namespaceContext"]);
                    clock.Set(Base.AddSeconds((long)st["atSeconds"]));
                    var r = Async.Run(() => Validate(v, tok));
                    if (r.Outcome != (string)st["expected"])
                        failures.Add(name + " step " + si + " (t=" + (long)st["atSeconds"] + "): got " + r.Outcome + " want " + (string)st["expected"]);
                    var cc = st["cumulativeCallCounts"];
                    if (cc != null && cc.Type != JTokenType.Null)
                    {
                        var got = new[] { env.RevCalls, env.RoleCalls, env.CtxCalls };
                        var want = new[] { (int)cc["revocation"], (int)cc["role"], (int)cc["namespaceContext"] };
                        if (!got.SequenceEqual(want)) failures.Add(name + " step " + si + " calls " + string.Join(",", got) + " want " + string.Join(",", want));
                    }
                    si++;
                }
            }
            Assert.That(failures, Is.Empty);
        }

        [Test]
        public void SingleFlightUnderConcurrency()
        {
            var tok = Fixtures.Token("role_claim_grant");
            var env = new TestEnv(tok);
            var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            env.Gate = gate.Task;
            var v = TestEnv.Validator(env, new TokenValidatorOptions());
            const int n = 50;
            var start = new ManualResetEventSlim(false);
            var results = new List<Task<TokenValidationResult>>();
            for (int i = 0; i < n; i++)
                results.Add(Task.Run(() => { start.Wait(); return Validate(v, tok); }));
            start.Set();
            // Release the provider only once every caller waits on the one shared revocation fetch.
            var sw = Stopwatch.StartNew();
            while (v.RevocationJoined < n)
            {
                Assert.Less(sw.Elapsed, TimeSpan.FromSeconds(10), "only " + v.RevocationJoined + " of " + n + " callers joined");
                Thread.Yield();
            }
            while (Volatile.Read(ref env.RevCalls) < 1)
            {
                Assert.Less(sw.Elapsed, TimeSpan.FromSeconds(10), "revocation provider never entered");
                Thread.Yield();
            }
            Assert.AreEqual(1, Volatile.Read(ref env.RevCalls));
            gate.SetResult(true);
            Assert.IsTrue(Task.WaitAll(results.ToArray(), TimeSpan.FromSeconds(20)));
            foreach (var r in results) Assert.AreEqual("Ok", r.Result.Outcome, r.Result.ToString());
            Assert.AreEqual(new[] { 1, 1, 1 }, new[] { env.RevCalls, env.RoleCalls, env.CtxCalls });
        }

        [Test]
        public void CancelledCallerDoesNotBreakSharedFetch()
        {
            var tok = Fixtures.Token("valid");
            var env = new TestEnv(tok);
            var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            env.Gate = gate.Task;
            var v = TestEnv.Validator(env, new TokenValidatorOptions());
            using var cts = new CancellationTokenSource();
            var a = Validate(v, tok, null, cts.Token);
            var b = Validate(v, tok);
            var sw = Stopwatch.StartNew();
            while (v.RevocationJoined < 2 && sw.Elapsed < TimeSpan.FromSeconds(10)) Thread.Yield();
            cts.Cancel();
            Assert.ThrowsAsync<OperationCanceledException>(async () => await a);
            gate.SetResult(true);
            Assert.AreEqual("Ok", b.GetAwaiter().GetResult().Outcome);
            Assert.AreEqual(1, env.RevCalls);
        }

        [Test]
        public void NoEmptyRoleCaching()
        {
            var tok = Fixtures.Token("role_claim_grant");
            var clock = new MutableClock(Base);
            var env = new TestEnv(tok);
            var v = TestEnv.Validator(env, new TokenValidatorOptions { FailurePolicy = FailurePolicy.FailOpen, Clock = clock.Func });

            env.Set(tok, "ok", "error", "ok");
            Assert.AreEqual("InsufficientPermissions", Async.Run(() => Validate(v, tok)).Outcome);
            env.Set(tok, "ok", "ok", "ok");
            Assert.AreEqual("Ok", Async.Run(() => Validate(v, tok)).Outcome);
            Assert.AreEqual(2, env.RoleCalls);

            // A successful empty answer lives for the TTL only.
            var env2 = new TestEnv(tok);
            env2.RoleOverride = () => new List<Permission>();
            var v2 = TestEnv.Validator(env2, new TokenValidatorOptions { Clock = clock.Func });
            Assert.AreEqual("InsufficientPermissions", Async.Run(() => Validate(v2, tok)).Outcome);
            env2.RoleOverride = null;
            clock.Set(clock.Now.AddHours(2));
            Assert.AreEqual("Ok", Async.Run(() => Validate(v2, tok)).Outcome);
        }

        [Test]
        public void AdditionalHeadersReachProviders()
        {
            var tok = Fixtures.Token("valid");
            var env = new TestEnv(tok);
            var v = TestEnv.Validator(env, new TokenValidatorOptions());
            var o = OptionsOf(tok);
            o.AdditionalHeaders = new Dictionary<string, string> { ["traceparent"] = "00-abc" };
            Assert.AreEqual("Ok", Async.Run(() => Validate(v, tok, o)).Outcome);
            Assert.AreEqual("00-abc", env.LastHeaders["traceparent"]);
        }

        /// <summary>First revocation call hangs (never completes); later calls answer.</summary>
        private sealed class HungRevocation : IRevocationListProvider
        {
            private readonly TestEnv env;
            public int Calls;
            public CancellationToken FirstToken;
            public HungRevocation(TestEnv env) { this.env = env; }

            public Task<RevocationList> GetAsync(ProviderContext ctx, CancellationToken ct)
            {
                if (Interlocked.Increment(ref Calls) == 1)
                {
                    FirstToken = ct;
                    return new TaskCompletionSource<RevocationList>().Task;
                }
                return env.GetAsync(ctx, ct);
            }
        }

        [Test]
        public void HungProviderTimesOutAndRecovers()
        {
            var tok = Fixtures.Token("valid");
            var env = new TestEnv(tok);
            var h = new HungRevocation(env);
            var v = TestEnv.Validator(new Providers(h, env, env), new TokenValidatorOptions { FetchTimeout = TimeSpan.FromMilliseconds(50) });
            var sw = Stopwatch.StartNew();
            var r = Async.Run(() => Validate(v, tok));
            Assert.AreEqual("Unavailable", r.Outcome, r.ToString());
            Assert.Less(sw.Elapsed, TimeSpan.FromSeconds(5));
            // The slot was cleared: a later call reaches the working provider.
            Assert.AreEqual("Ok", Async.Run(() => Validate(v, tok)).Outcome);
            Assert.AreEqual(2, h.Calls);
            Assert.IsTrue(h.FirstToken.IsCancellationRequested.Equals(true) || SpinWait.SpinUntil(() => h.FirstToken.IsCancellationRequested, 2000));
        }

        private sealed class ThrowingRevocation : IRevocationListProvider
        {
            public Task<RevocationList> GetAsync(ProviderContext ctx, CancellationToken ct) => throw new InvalidOperationException("boom");
        }

        private sealed class NullRevocation : IRevocationListProvider
        {
            public Task<RevocationList> GetAsync(ProviderContext ctx, CancellationToken ct) => null;
        }

        [Test]
        public void ProviderThrowingSynchronouslyIsUnavailable()
        {
            var tok = Fixtures.Token("valid");
            var env = new TestEnv(tok);
            foreach (IRevocationListProvider p in new IRevocationListProvider[] { new ThrowingRevocation(), new NullRevocation() })
            {
                var v = TestEnv.Validator(new Providers(p, env, env), new TokenValidatorOptions());
                Assert.AreEqual("Unavailable", Async.Run(() => Validate(v, tok)).Outcome);
            }
        }

        private sealed class HungOnly : IRevocationListProvider
        {
            public Task<RevocationList> GetAsync(ProviderContext ctx, CancellationToken ct) => new TaskCompletionSource<RevocationList>().Task;
        }

        [Test]
        public void BlockingContinuationAfterTimeoutDoesNotDelayOtherTimeouts()
        {
            var tok = Fixtures.Token("valid");
            var env = new TestEnv(tok);
            var o = new TokenValidatorOptions { FetchTimeout = TimeSpan.FromMilliseconds(100) };
            var a = TestEnv.Validator(new Providers(new HungOnly(), env, env), o);
            var b = TestEnv.Validator(new Providers(new HungOnly(), env, env), o);

            var aDone = a.ValidateAsync(Jwt(tok), new ValidateOptions()).ContinueWith(
                t => Thread.Sleep(600), TaskContinuationOptions.ExecuteSynchronously); // a caller continuation that blocks
            Thread.Sleep(50);
            var sw = Stopwatch.StartNew();
            var rb = b.ValidateAsync(Jwt(tok), new ValidateOptions()).GetAwaiter().GetResult();
            var ms = sw.ElapsedMilliseconds;
            Assert.AreEqual("Unavailable", rb.Outcome);
            // b times out ~100 ms after its start; a's blocked continuation (until ~700 ms) must not delay it.
            Assert.Less(ms, 450, "second timeout delayed by a blocking continuation");
            Assert.IsTrue(aDone.Wait(TimeSpan.FromSeconds(10)));
        }

        /// <summary>First revocation call blocks its calling thread synchronously until released; later calls answer.</summary>
        private sealed class ThreadBlockingRevocation : IRevocationListProvider
        {
            private readonly TestEnv env;
            public int Calls;
            public readonly ManualResetEventSlim Entered = new ManualResetEventSlim(false);
            public readonly ManualResetEventSlim Release = new ManualResetEventSlim(false);
            public ThreadBlockingRevocation(TestEnv env) { this.env = env; }

            public Task<RevocationList> GetAsync(ProviderContext ctx, CancellationToken ct)
            {
                if (Interlocked.Increment(ref Calls) == 1)
                {
                    Entered.Set();
                    Release.Wait(TimeSpan.FromSeconds(30));
                    return new TaskCompletionSource<RevocationList>().Task;
                }
                return env.GetAsync(ctx, ct);
            }
        }

        [Test]
        public void ThreadBlockingProviderTimesOutForFollowersAndRecovers()
        {
            var tok = Fixtures.Token("valid");
            var env = new TestEnv(tok);
            var h = new ThreadBlockingRevocation(env);
            var v = TestEnv.Validator(new Providers(h, env, env), new TokenValidatorOptions { FetchTimeout = TimeSpan.FromMilliseconds(100) });
            try
            {
                var leader = Task.Run(() => Validate(v, tok));
                Assert.IsTrue(h.Entered.Wait(TimeSpan.FromSeconds(10)), "leader never entered the provider");
                var sw = Stopwatch.StartNew();
                var follower = Task.Run(() => Validate(v, tok));
                Assert.IsTrue(follower.Wait(TimeSpan.FromSeconds(5)), "follower stuck behind a thread-blocking provider");
                Assert.AreEqual("Unavailable", follower.Result.Outcome, follower.Result.ToString());
                Assert.Less(sw.Elapsed, TimeSpan.FromSeconds(5));
                // The slot was cleared: a later call reaches the working provider although the leader is still blocked.
                Assert.AreEqual("Ok", Async.RunOffContext(() => Validate(v, tok)).Outcome);
                Assert.AreEqual(2, h.Calls);
            }
            finally { h.Release.Set(); }
        }

        /// <summary>A single-threaded context that is never pumped: posted work is queued and never runs.</summary>
        private sealed class DeadContext : SynchronizationContext
        {
            public int Posts;
            public override void Post(SendOrPostCallback d, object state) { Interlocked.Increment(ref Posts); }
            public override void Send(SendOrPostCallback d, object state) { throw new InvalidOperationException("Send on a dead context"); }
        }

        [Test]
        public void LeaderOnBlockedSynchronizationContextDoesNotStallFollowers()
        {
            var tok = Fixtures.Token("valid");
            var env = new TestEnv(tok);
            var h = new HungRevocation(env);
            var v = TestEnv.Validator(new Providers(h, env, env), new TokenValidatorOptions { FetchTimeout = TimeSpan.FromMilliseconds(100) });
            var ctx = new DeadContext();
            var started = new ManualResetEventSlim(false);
            var block = new ManualResetEventSlim(false);
            Task<TokenValidationResult> leaderTask = null;
            var leaderThread = new Thread(() =>
            {
                SynchronizationContext.SetSynchronizationContext(ctx);
                leaderTask = Validate(v, tok);
                started.Set();
                block.Wait(TimeSpan.FromSeconds(30)); // the context thread is blocked and never pumps
            });
            leaderThread.Start();
            try
            {
                Assert.IsTrue(started.Wait(TimeSpan.FromSeconds(10)));
                Assert.IsTrue(SpinWait.SpinUntil(() => h.Calls == 1, 10000), "leader never reached the provider");
                var follower = Task.Run(() => Validate(v, tok));
                Assert.IsTrue(follower.Wait(TimeSpan.FromSeconds(5)), "follower stalled behind a leader on a blocked context");
                Assert.AreEqual("Unavailable", follower.Result.Outcome, follower.Result.ToString());
                Assert.AreEqual("Ok", Async.RunOffContext(() => Validate(v, tok)).Outcome);
            }
            finally
            {
                block.Set();
                leaderThread.Join();
            }
        }

        [Test]
        public void HugeFetchTimeoutDoesNotThrow()
        {
            var tok = Fixtures.Token("valid");
            foreach (var t in new[] { TimeSpan.MaxValue, Timeout.InfiniteTimeSpan, TimeSpan.FromDays(365 * 100), TimeSpan.FromMilliseconds(int.MaxValue) })
            {
                var env = new TestEnv(tok);
                var v = TestEnv.Validator(env, new TokenValidatorOptions { FetchTimeout = t });
                Assert.AreEqual("Ok", Async.Run(() => Validate(v, tok)).Outcome, t.ToString());
            }
        }

        [Test]
        public void ValidateOptionsCoalescesNullStrings()
        {
            var o = new ValidateOptions { Namespace = null, UserId = null };
            Assert.AreEqual("", o.Namespace);
            Assert.AreEqual("", o.UserId);
            var tok = Fixtures.Token("valid");
            var v = TestEnv.Validator(new TestEnv(tok), new TokenValidatorOptions());
            Assert.AreEqual("Ok", Async.Run(() => v.ValidateAsync(Jwt(tok), o)).Outcome);
        }

        [Test]
        public void FailedFlightWithOnlyCancelledWaitersIsNotUnobserved()
        {
            var tok = Fixtures.Token("valid");
            var env = new TestEnv(tok);
            var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
            env.Gate = gate.Task;
            env.Revocation = "error";
            var v = TestEnv.Validator(env, new TokenValidatorOptions());
            var unobserved = new List<string>();
            EventHandler<UnobservedTaskExceptionEventArgs> handler = (s, e) =>
            {
                foreach (var ex in e.Exception.Flatten().InnerExceptions)
                    if (ex.Message.Contains("revocation down")) lock (unobserved) unobserved.Add(ex.Message);
            };
            TaskScheduler.UnobservedTaskException += handler;
            try
            {
                using (var cts = new CancellationTokenSource())
                {
                    var a = Validate(v, tok, null, cts.Token);
                    Assert.IsTrue(SpinWait.SpinUntil(() => v.RevocationJoined >= 1, 10000));
                    cts.Cancel();
                    Assert.ThrowsAsync<OperationCanceledException>(async () => await a);
                }
                gate.SetResult(true); // the provider now fails with nobody waiting
                // The slot clears when the flight settles: a fresh call starts a new fetch (second provider call).
                Assert.IsTrue(SpinWait.SpinUntil(() =>
                {
                    var r = Async.RunOffContext(() => Validate(v, tok));
                    return Volatile.Read(ref env.RevCalls) >= 2;
                }, 10000));
                for (int i = 0; i < 3; i++)
                {
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                }
            }
            finally { TaskScheduler.UnobservedTaskException -= handler; }
            Assert.That(unobserved, Is.Empty);
        }

        [Test]
        public void ParseAccessTokenHelper()
        {
            Assert.IsInstanceOf<ClaimsParseResult.Ok>(Claims.ParseAccessToken(Fixtures.Jwt("valid")));
        }

        [Test]
        public void NullAndGarbageTokensAreUnauthenticated()
        {
            var env = new TestEnv(Fixtures.Token("valid"));
            var v = TestEnv.Validator(env, new TokenValidatorOptions());
            Assert.AreEqual("Unauthenticated", Async.Run(() => v.ValidateAsync(null, new ValidateOptions())).Outcome);
            Assert.AreEqual("Unauthenticated", Async.Run(() => v.ValidateAsync("a.b.c", new ValidateOptions())).Outcome);
            Assert.AreEqual("Unauthenticated", Async.Run(() => v.ValidateAsync("", null)).Outcome);
            Assert.AreEqual(0, env.RevCalls);
        }

        private sealed class ThrowingJwtValidator : JwtValidator
        {
            public override JwtValidationResult Validate(string rawJwt, AccelByte.SDK.Auth.Models.RsaPublicKey key) =>
                throw new NullReferenceException("bug on malformed input");
        }

        [Test]
        public void ExceptionFromJwtValidateIsUnauthenticatedNotUnavailable()
        {
            var tok = Fixtures.Token("valid");
            var env = new TestEnv(tok);
            var jwks = new JwksCache(new JwksHttp(Fixtures.JwksJson()), new InMemorySettings("https://test.example.com", "client", "secret", "ns"));
            var v = new TokenValidator(new ThrowingJwtValidator(), jwks, env.Providers(), new TokenValidatorOptions());
            var r = Async.Run(() => v.ValidateAsync((string)tok["jwt"], new ValidateOptions()));
            Assert.AreEqual("Unauthenticated", r.Outcome);
            Assert.AreEqual(0, env.RevCalls);
        }

        private static string B64(byte[] b) => Convert.ToBase64String(b).TrimEnd('=').Replace('+', '-').Replace('/', '_');

        [Test]
        public void WrongTypedClaimsInSignedTokenAreUnauthenticated()
        {
            using var rsa = RSA.Create(2048);
            var prm = rsa.ExportParameters(false);
            var jwks = new JObject { ["keys"] = new JArray(new JObject
            {
                ["kty"] = "RSA", ["use"] = "sig", ["kid"] = "k1", ["n"] = B64(prm.Modulus), ["e"] = B64(prm.Exponent),
            }) }.ToString();
            string Sign(string payload)
            {
                var head = B64(Encoding.UTF8.GetBytes("{\"alg\":\"RS256\",\"kid\":\"k1\"}"));
                var body = B64(Encoding.UTF8.GetBytes(payload));
                var sig = rsa.SignData(Encoding.ASCII.GetBytes(head + "." + body), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                return head + "." + body + "." + B64(sig);
            }
            var env = new TestEnv(Fixtures.Token("valid"));
            var v = TestEnv.Validator(env.Providers(), new TokenValidatorOptions(), jwks);
            long exp = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 600;
            var payloads = new[]
            {
                "{\"exp\":" + exp + ",\"iat\":true}",
                "{\"exp\":" + exp + ",\"aud\":5}",
                "{\"exp\":" + exp + ",\"permissions\":[{\"Resource\":\"A\",\"Action\":true}]}",
                "{\"exp\":" + exp + ",\"permissions\":\"x\"}",
                "{\"exp\":" + exp + ",\"namespace\":1}",
                "{\"exp\":true}",
                "{\"exp\":\"soon\"}",
                "{\"exp\":99999999999999999999999}",
            };
            foreach (var p in payloads)
                Assert.AreEqual("Unauthenticated", Async.Run(() => v.ValidateAsync(Sign(p), new ValidateOptions())).Outcome, p);
            var ok = Sign("{\"exp\":" + exp + ",\"aud\":\"x\"}");
            Assert.AreEqual("Ok", Async.Run(() => v.ValidateAsync(ok, new ValidateOptions())).Outcome);
        }

        [Test]
        public void MissingPermissionsClaimIsRejectedOnlyWhenRequired()
        {
            using var rsa = RSA.Create(2048);
            var prm = rsa.ExportParameters(false);
            var jwks = new JObject { ["keys"] = new JArray(new JObject
            {
                ["kty"] = "RSA", ["use"] = "sig", ["kid"] = "k1", ["n"] = B64(prm.Modulus), ["e"] = B64(prm.Exponent),
            }) }.ToString();
            string Sign(string payload)
            {
                var head = B64(Encoding.UTF8.GetBytes("{\"alg\":\"RS256\",\"kid\":\"k1\"}"));
                var body = B64(Encoding.UTF8.GetBytes(payload));
                var sig = rsa.SignData(Encoding.ASCII.GetBytes(head + "." + body), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
                return head + "." + body + "." + B64(sig);
            }
            var env = new TestEnv(Fixtures.Token("valid"));
            long exp = DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 600;
            string noPerms = Sign("{\"exp\":" + exp + ",\"iat\":" + (exp - 700) + ",\"sub\":\"u\"}");
            string nullPerms = Sign("{\"exp\":" + exp + ",\"iat\":" + (exp - 700) + ",\"permissions\":null}");

            var on = TestEnv.Validator(env.Providers(), new TokenValidatorOptions { RequirePermissionsClaim = true }, jwks);
            var r = Async.Run(() => on.ValidateAsync(noPerms, new ValidateOptions()));
            Assert.AreEqual("Unauthenticated", r.Outcome);
            Assert.AreEqual("token is not an access token (no permissions claim)", ((TokenValidationResult.Unauthenticated)r).Reason);
            Assert.AreEqual("Ok", Async.Run(() => on.ValidateAsync(nullPerms, new ValidateOptions())).Outcome, "null permissions counts as present");

            var off = TestEnv.Validator(env.Providers(), new TokenValidatorOptions(), jwks);
            Assert.AreEqual("Ok", Async.Run(() => off.ValidateAsync(noPerms, new ValidateOptions())).Outcome, "default is unaffected");
        }
    }
}
