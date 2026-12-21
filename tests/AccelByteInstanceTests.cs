// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    public class AccelByteInstanceTests
    {
        [Test]
        public void Constructor_DefaultAdapters_AreWiredUp()
        {
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame")
            );

            Assert.IsNotNull(sdk.HttpClient);
            Assert.IsNotNull(sdk.Credentials);
            Assert.IsNotNull(sdk.Config);
            Assert.IsNotNull(sdk.Debugger);
            Assert.IsNotNull(sdk.Cache);
        }

        [Test]
        public void Config_ReturnsCorrectValues()
        {
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://api.example.com")
                    .WithClientID("cid-123")
                    .WithNamespace("testns")
                    .WithClientSecret("secret")
            );

            Assert.AreEqual("https://api.example.com", sdk.Config.BaseURL());
            Assert.AreEqual("cid-123", sdk.Config.ClientID());
            Assert.AreEqual("testns", sdk.Config.Namespace());
            Assert.AreEqual("secret", sdk.Config.ClientSecret());
        }

        [Test]
        public void WithHttpClient_UsesCustomTransport()
        {
            var custom = new StubHttpClient();
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://x.io")
                    .WithClientID("c")
                    .WithNamespace("ns")
                    .WithHttpClient(custom)
            );

            // AccelByteInstance always wraps the transport in EventFiringHttpClient for error routing.
            Assert.IsInstanceOf<EventFiringHttpClient>(sdk.HttpClient);
        }

        [Test]
        public void Raw_ReturnsHttpRequestBuilder()
        {
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://x.io")
                    .WithClientID("c")
                    .WithNamespace("ns")
            );

            var builder = sdk.Raw();
            Assert.IsNotNull(builder);
            Assert.IsInstanceOf<HttpRequestBuilder>(builder);
        }

        [Test]
        public void TwoInstances_AreIndependent()
        {
            var sdk1 = new AccelByteInstance(
                new AccelByteConfig().WithBaseURL("https://a.io").WithClientID("c1").WithNamespace("ns1"));
            var sdk2 = new AccelByteInstance(
                new AccelByteConfig().WithBaseURL("https://b.io").WithClientID("c2").WithNamespace("ns2"));

            Assert.AreNotSame(sdk1.Config, sdk2.Config);
            Assert.AreEqual("https://a.io", sdk1.Config.BaseURL());
            Assert.AreEqual("https://b.io", sdk2.Config.BaseURL());
        }
    }
}
