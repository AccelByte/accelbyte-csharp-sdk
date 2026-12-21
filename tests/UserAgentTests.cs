// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    public class UserAgentTests
    {
        private static AccelByteInstance NewInstance(StubHttpClient http)
            => new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://x.io")
                    .WithClientID("c")
                    .WithNamespace("ns")
                    .WithHttpClient(http));

        [Test]
        public void RawRequests_CarryTheDefaultUserAgent()
        {
            var http = new StubHttpClient();
            var sdk = NewInstance(http);

            sdk.Raw().Get("https://x.io/a").ExecuteAsync(CancellationToken.None).GetAwaiter().GetResult();

            Assert.AreEqual("accelbyte-csharp-sdk/" + SdkVersionUtil.Version, http.LastRequest.Headers["User-Agent"]);
        }

        [Test]
        public void TwoInstances_SendTheirOwnVersion_InHeaderAndUserAgent()
        {
            var httpA = new StubHttpClient();
            var httpB = new StubHttpClient();
            Build(httpA, "7.1.0");
            var sdkA = Build(httpA, "7.1.0");
            var sdkB = Build(httpB, "8.2.0"); // created last; must not affect A

            sdkA.Raw().Get("https://x.io/a").ExecuteAsync(CancellationToken.None).GetAwaiter().GetResult();
            sdkB.Raw().Get("https://x.io/a").ExecuteAsync(CancellationToken.None).GetAwaiter().GetResult();

            Assert.AreEqual("7.1.0", httpA.LastRequest.Headers[SdkVersionUtil.HeaderName]);
            Assert.AreEqual("accelbyte-csharp-sdk/7.1.0", httpA.LastRequest.Headers["User-Agent"]);
            Assert.AreEqual("8.2.0", httpB.LastRequest.Headers[SdkVersionUtil.HeaderName]);
            Assert.AreEqual("accelbyte-csharp-sdk/8.2.0", httpB.LastRequest.Headers["User-Agent"]);
        }

        [Test]
        public void CreatingAnInstance_DoesNotChangeTheProcessDefault()
        {
            var before = SdkVersionUtil.Version;
            Build(new StubHttpClient(), "9.9.9");
            Assert.AreEqual(before, SdkVersionUtil.Version);
        }

        private static AccelByteInstance Build(StubHttpClient http, string version)
            => new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://x.io")
                    .WithClientID("c")
                    .WithNamespace("ns")
                    .WithSDKVersion(version)
                    .WithHttpClient(http));

        [Test]
        public void ACallerSetUserAgent_IsKept()
        {
            var http = new StubHttpClient();
            var sdk = NewInstance(http);

            sdk.Raw().Get("https://x.io/a").WithHeader("User-Agent", "Mine/1").ExecuteAsync(CancellationToken.None).GetAwaiter().GetResult();

            Assert.AreEqual("Mine/1", http.LastRequest.Headers["User-Agent"]);
        }
    }
}
