// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    public class CommandLineConfigProviderTests
    {
        private static InMemorySettings MakeBase(
            string ns = "base-ns",
            string pubNs = "base-pub",
            string baseUrl = "https://base.io",
            string clientId = "base-id",
            string clientSecret = "base-secret",
            string redirectUri = "https://base/cb")
        {
            return new InMemorySettings(baseUrl, clientId, clientSecret, ns, pubNs, redirectUri);
        }

        [Test]
        public void NoArgs_AllValuesFromBase()
        {
            var baseProvider = MakeBase();
            var provider = new CommandLineConfigProvider(baseProvider, new string[] { });

            Assert.AreEqual("https://base.io", provider.BaseURL());
            Assert.AreEqual("base-id", provider.ClientID());
            Assert.AreEqual("base-secret", provider.ClientSecret());
            Assert.AreEqual("base-ns", provider.Namespace());
            Assert.AreEqual("base-pub", provider.PublisherNamespace());
            Assert.AreEqual("https://base/cb", provider.RedirectURI());
        }

        [Test]
        public void SpaceSeparated_OverridesNamespace()
        {
            var baseProvider = MakeBase();
            var provider = new CommandLineConfigProvider(baseProvider, new string[] { "-ABNamespace", "qa-ns" });

            Assert.AreEqual("qa-ns", provider.Namespace());
            Assert.AreEqual("base-pub", provider.PublisherNamespace());
            Assert.AreEqual("https://base.io", provider.BaseURL());
        }

        [Test]
        public void EqualsSeparated_OverridesBaseUrl()
        {
            var baseProvider = MakeBase();
            var provider = new CommandLineConfigProvider(baseProvider, new string[] { "-ABBaseUrl=https://qa.io" });

            Assert.AreEqual("https://qa.io", provider.BaseURL());
            Assert.AreEqual("base-ns", provider.Namespace());
        }

        [Test]
        public void MultipleArgs_AllOverridden()
        {
            var baseProvider = MakeBase();
            var provider = new CommandLineConfigProvider(baseProvider, new string[] { "-ABClientId=x", "-ABClientSecret=y" });

            Assert.AreEqual("x", provider.ClientID());
            Assert.AreEqual("y", provider.ClientSecret());
            Assert.AreEqual("base-ns", provider.Namespace());
        }

        [Test]
        public void CaseInsensitivePrefix_Parsed()
        {
            var baseProvider = MakeBase();
            var provider = new CommandLineConfigProvider(baseProvider, new string[] { "-abnamespace", "lower-ns" });

            Assert.AreEqual("lower-ns", provider.Namespace());
        }

        [Test]
        public void UnknownAbKey_Ignored_BaseUsed()
        {
            var baseProvider = MakeBase();
            var provider = new CommandLineConfigProvider(baseProvider, new string[] { "-ABUnknownField", "xyz" });

            Assert.AreEqual("base-ns", provider.Namespace());
        }

        [Test]
        public void AbKeyAtEndOfArgs_NoValue_IgnoredGracefully()
        {
            var baseProvider = MakeBase();
            var provider = new CommandLineConfigProvider(baseProvider, new string[] { "-ABNamespace" });

            Assert.AreEqual("base-ns", provider.Namespace());
        }

        [Test]
        public void RedirectUri_Overridden()
        {
            var baseProvider = MakeBase();
            var provider = new CommandLineConfigProvider(baseProvider, new string[] { "-ABRedirectUri=https://qa/cb" });

            Assert.AreEqual("https://qa/cb", provider.RedirectURI());
        }

        [Test]
        public void NonAbArgs_Ignored()
        {
            var baseProvider = MakeBase();
            var provider = new CommandLineConfigProvider(baseProvider, new string[] { "-batchmode", "-nographics", "-ABNamespace", "qa-ns" });

            Assert.AreEqual("qa-ns", provider.Namespace());
            Assert.AreEqual("https://base.io", provider.BaseURL());
        }

        [Test]
        public void DelegatesNonOverriddenFields_ToBase()
        {
            var baseProvider = MakeBase();
            var provider = new CommandLineConfigProvider(baseProvider, new string[] { });

            Assert.AreEqual("0.0.0", provider.GameClientVersion());
            Assert.AreEqual(SdkEnvironment.Default, provider.GetEnvironment());
        }

        [Test]
        public void BuildConfigProvider_AlwaysWrapsInCommandLineProvider()
        {
            var cfg = new AccelByteConfig()
                .WithBaseURL("https://game.io")
                .WithClientID("cid")
                .WithNamespace("mygame");

            var provider = cfg.BuildConfigProvider();

            Assert.IsInstanceOf<CommandLineConfigProvider>(provider);
        }
    }
}
