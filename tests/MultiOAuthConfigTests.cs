// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using NUnit.Framework;
using AccelByte.SDK;
using Newtonsoft.Json;

namespace AccelByte.SDK.Tests.EditMode
{
    [TestFixture]
    public class MultiOAuthConfigTests
    {
        private const string Json = @"{
  ""Default"":     { ""ClientId"": ""def-id"",  ""ClientSecret"": ""def-secret""  },
  ""Development"": { ""ClientId"": ""dev-id"",  ""ClientSecret"": ""dev-secret""  },
  ""Production"":  { ""ClientId"": ""prod-id"", ""ClientSecret"": ""prod-secret"" }
}";

        [Test]
        public void DeserializesDefaultSlot()
        {
            var cfg = JsonConvert.DeserializeObject<MultiOAuthConfig>(Json);
            Assert.AreEqual("def-id",     cfg.Default.ClientId);
            Assert.AreEqual("def-secret", cfg.Default.ClientSecret);
        }

        [Test]
        public void DeserializesDevelopmentSlot()
        {
            var cfg = JsonConvert.DeserializeObject<MultiOAuthConfig>(Json);
            Assert.AreEqual("dev-id",     cfg.Development.ClientId);
            Assert.AreEqual("dev-secret", cfg.Development.ClientSecret);
        }

        [Test]
        public void GetSlotFallsBackToDefault()
        {
            var cfg = JsonConvert.DeserializeObject<MultiOAuthConfig>(Json);
            // Sandbox is not in the JSON; should fall back to Default slot
            OAuthConfigSlot slot = cfg.GetSlot(SdkEnvironment.Sandbox);
            Assert.AreEqual("def-id", slot.ClientId);
        }

        [Test]
        public void GetSlotReturnsCorrectEnv()
        {
            var cfg = JsonConvert.DeserializeObject<MultiOAuthConfig>(Json);
            OAuthConfigSlot slot = cfg.GetSlot(SdkEnvironment.Production);
            Assert.AreEqual("prod-id", slot.ClientId);
        }

        [Test]
        public void EmptyJsonReturnsEmptySlot()
        {
            var cfg = JsonConvert.DeserializeObject<MultiOAuthConfig>("{}") ?? new MultiOAuthConfig();
            OAuthConfigSlot slot = cfg.GetSlot(SdkEnvironment.Default);
            Assert.AreEqual("", slot.ClientId);
            Assert.AreEqual("", slot.ClientSecret);
        }
    }
}
