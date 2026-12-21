// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using AccelByte.SDK;
using NUnit.Framework;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK.Tests.EditMode
{
    public class CustomServiceTests
    {
        [Test]
        public void CustomService_RegisterAndGet_Works()
        {
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame"));

            sdk.RegisterService<MyLootService>((s) => new MyLootService(s));

            var loot = sdk.Get<MyLootService>();
            Assert.IsNotNull(loot);
        }

        [Test]
        public void CustomService_IsCached_SameInstanceReturned()
        {
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame"));

            sdk.RegisterService<MyLootService>((s) => new MyLootService(s));

            var first = sdk.Get<MyLootService>();
            var second = sdk.Get<MyLootService>();
            Assert.AreSame(first, second);
        }

        [Test]
        public void CustomService_HasAccessToSdkInfrastructure()
        {
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame"));

            sdk.RegisterService<MyLootService>((s) => new MyLootService(s));

            var loot = sdk.Get<MyLootService>();
            Assert.AreEqual("https://test.accelbyte.io", loot.BaseUrl);
        }

        // ── Builder-time registration (WithService<T>) ───────────────────────

        [Test]
        public void CustomService_WithService_RegisteredAtBuildTime()
        {
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame")
                    .WithService<MyLootService>(s => new MyLootService(s)));

            var loot = sdk.Get<MyLootService>();
            Assert.IsNotNull(loot);
        }

        [Test]
        public void CustomService_WithService_HasAccessToSdkInfrastructure()
        {
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame")
                    .WithService<MyLootService>(s => new MyLootService(s)));

            Assert.AreEqual("https://test.accelbyte.io", sdk.Get<MyLootService>().BaseUrl);
        }

        [Test]
        public void CustomService_WithService_IsCached_SameInstanceReturned()
        {
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame")
                    .WithService<MyLootService>(s => new MyLootService(s)));

            Assert.AreSame(sdk.Get<MyLootService>(), sdk.Get<MyLootService>());
        }

        [Test]
        public void CustomService_WithService_TwoInstances_AreIndependent()
        {
            var sdkA = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://a.accelbyte.io")
                    .WithClientID("client-a")
                    .WithNamespace("game-a")
                    .WithService<MyLootService>(s => new MyLootService(s)));

            var sdkB = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://b.accelbyte.io")
                    .WithClientID("client-b")
                    .WithNamespace("game-b")
                    .WithService<MyLootService>(s => new MyLootService(s)));

            Assert.AreNotSame(sdkA.Get<MyLootService>(), sdkB.Get<MyLootService>());
            Assert.AreEqual("https://a.accelbyte.io", sdkA.Get<MyLootService>().BaseUrl);
            Assert.AreEqual("https://b.accelbyte.io", sdkB.Get<MyLootService>().BaseUrl);
        }

        [Test]
        public void CustomService_WithService_DoesNotOverridePostConstructionRegistration()
        {
            // Builder-registered factory should NOT override a later RegisterService call
            // because Register is idempotent (first-writer wins).
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame")
                    .WithService<MyLootService>(s => new MyLootService(s)));

            // Second registration ignored — builder factory already won
            sdk.RegisterService<MyLootService>(s => new MyLootService(s));

            Assert.IsNotNull(sdk.Get<MyLootService>());
        }

        [Test]
        public void CustomService_TwoInstances_AreIndependent()
        {
            var sdkA = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://a.accelbyte.io")
                    .WithClientID("client-a")
                    .WithNamespace("game-a"));

            var sdkB = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://b.accelbyte.io")
                    .WithClientID("client-b")
                    .WithNamespace("game-b"));

            sdkA.RegisterService<MyLootService>((s) => new MyLootService(s));
            sdkB.RegisterService<MyLootService>((s) => new MyLootService(s));

            var lootA = sdkA.Get<MyLootService>();
            var lootB = sdkB.Get<MyLootService>();

            Assert.AreNotSame(lootA, lootB);
            Assert.AreEqual("https://a.accelbyte.io", lootA.BaseUrl);
            Assert.AreEqual("https://b.accelbyte.io", lootB.BaseUrl);
        }
    }

    internal class MyLootService : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        public MyLootService(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public string BaseUrl
        {
            get { return _sdk.Config.BaseURL(); }
        }

        public Task<string> GrantAsync(string userId, string itemId, CancellationToken ct = default)
        {
            // In a real service: build request, call _sdk.Raw(), return response.
            return Task.FromResult($"granted {itemId} to {userId}");
        }
    }
}
