// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using AccelByte.SDK;
using NUnit.Framework;

namespace AccelByte.SDK.Tests.EditMode
{
    public class ServiceRegistryTests
    {
        // ── Reflection fallback (pure .NET path) ─────────────────────────────

        [Test]
        public void Get_UnregisteredService_ReflectionFallback_ReturnsInstance()
        {
            // Pure .NET consumers: sdk.Get<T>() works without any registration.
            // IL2CPP consumers (Unity adapter) must pre-register to avoid this path.
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame"));

            // ReflectableService has ctor(IAccelByteInstance) — reflection succeeds
            var svc = sdk.Get<ReflectableService>();
            Assert.IsNotNull(svc);
        }

        [Test]
        public void Get_UnregisteredService_ReflectionFallback_IsCached()
        {
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame"));

            var first  = sdk.Get<ReflectableService>();
            var second = sdk.Get<ReflectableService>();
            Assert.AreSame(first, second);
        }

        [Test]
        public void Get_UnregisteredService_ReflectionFallback_ReceivesSdkInstance()
        {
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame"));

            var svc = sdk.Get<ReflectableService>();
            Assert.AreEqual("https://test.accelbyte.io", svc.BaseUrl);
        }

        // ── Explicit factory registration ─────────────────────────────────────

        [Test]
        public void Get_RegisteredService_ReturnsSameInstanceEveryCall()
        {
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame"));

            sdk.RegisterService<ReflectableService>((s) => new ReflectableService(s));

            var first  = sdk.Get<ReflectableService>();
            var second = sdk.Get<ReflectableService>();
            Assert.AreSame(first, second);
        }

        [Test]
        public void Get_TwoInstances_HaveSeparateRegistries()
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

            sdkA.RegisterService<ReflectableService>((s) => new ReflectableService(s));

            var svcA = sdkA.Get<ReflectableService>();
            var svcB = sdkB.Get<ReflectableService>();  // reflection fallback on sdkB

            Assert.AreNotSame(svcA, svcB);
            Assert.AreEqual("https://a.accelbyte.io", svcA.BaseUrl);
            Assert.AreEqual("https://b.accelbyte.io", svcB.BaseUrl);
        }

        [Test]
        public void IamOauth2Service_CanBeConstructedFromInterface()
        {
            IAccelByteInstance sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame"));

            // Verifies Oauth2Service ctor takes IAccelByteInstance (not concrete AccelByteInstance)
            var svc = new AccelByte.SDK.Services.Iam.Oauth2Resource(sdk);
            Assert.IsNotNull(svc);
        }

        [Test]
        public void Get_UnregisteredService_ReflectionFallback_ThenWithService_ReturnsReflectionInstance()
        {
            // First-writer wins: reflection factory is stored on first Get<T> call.
            // Subsequent RegisterService is a no-op — consistent with idempotent registration rule.
            var sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame"));

            var first = sdk.Get<ReflectableService>();           // stores reflection factory
            sdk.RegisterService<ReflectableService>((s) => new ReflectableService(s));  // no-op
            var second = sdk.Get<ReflectableService>();

            Assert.AreSame(first, second);
        }
    }

    // Has ctor(IAccelByteInstance) — usable by both explicit registration and reflection fallback
    internal class ReflectableService : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        public ReflectableService(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public string BaseUrl => _sdk.Config.BaseURL();
    }
}
