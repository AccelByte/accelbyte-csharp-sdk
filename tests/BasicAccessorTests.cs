// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using AccelByte.SDK;
using AccelByte.SDK.Services.Basic;
using AccelByte.SDK.Services.Iam;
using NUnit.Framework;
using System.Threading;
using System.Threading.Tasks;

namespace AccelByte.SDK.Tests.EditMode
{
    public class BasicAccessorTests
    {
        private AccelByteInstance _sdk;

        [SetUp]
        public void SetUp()
        {
            _sdk = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-abc")
                    .WithNamespace("mygame"));
        }

        // ── Extension method ──────────────────────────────────────────────────

        [Test]
        public void Basic_ExtensionMethod_ReturnsNonNull()
        {
            Assert.IsNotNull(_sdk.Basic());
        }

        [Test]
        public void Basic_ExtensionMethod_ReturnsSameInstanceOnMultipleCalls()
        {
            var first  = _sdk.Basic();
            var second = _sdk.Basic();
            Assert.AreSame(first, second);
        }

        // ── Resource accessors ────────────────────────────────────────────────

        [Test]
        public void Basic_NamespacesAccessor_IsNotNull()
        {
            Assert.IsNotNull(_sdk.Basic().Namespaces);
        }

        [Test]
        public void Basic_ProfilesAccessor_IsNotNull()
        {
            Assert.IsNotNull(_sdk.Basic().Profiles);
        }

        [Test]
        public void Basic_NamespacesAccessor_Admin_IsNotNull()
        {
            // Admin-in-middle: sdk.Basic().Namespaces.Admin.{Method}(...)
            Assert.IsNotNull(_sdk.Basic().Namespaces.Admin);
        }

        [Test]
        public void Basic_ProfilesAccessor_Admin_IsNotNull()
        {
            Assert.IsNotNull(_sdk.Basic().Profiles.Admin);
        }

        // ── Service registry isolation ────────────────────────────────────────

        [Test]
        public void Basic_TwoInstances_HaveSeparateBasicInstances()
        {
            var sdkB = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-xyz")
                    .WithNamespace("othergame"));

            Assert.AreNotSame(_sdk.Basic(), sdkB.Basic());
        }

        [Test]
        public void Basic_AndIam_OnSameInstance_AreIndependent()
        {
            var basic = _sdk.Basic();
            var iam   = _sdk.Iam();

            Assert.IsNotNull(basic);
            Assert.IsNotNull(iam);
            Assert.AreNotSame(basic, iam);
        }

        [Test]
        public void Get_Basic_AndExtensionMethod_ReturnSameInstance()
        {
            var fromExt = _sdk.Basic();
            var fromGet = _sdk.Get<Basic>();
            Assert.AreSame(fromExt, fromGet);
        }

        // ── Custom service coexistence ────────────────────────────────────────

        [Test]
        public void Basic_Iam_AndCustomService_OnSameInstance_AllCoexist()
        {
            _sdk.RegisterService<MyValidationService>((s) => new MyValidationService(s));

            var basic  = _sdk.Basic();
            var iam    = _sdk.Iam();
            var custom = _sdk.Get<MyValidationService>();

            Assert.IsNotNull(basic);
            Assert.IsNotNull(iam);
            Assert.IsNotNull(custom);

            // All three are distinct objects
            Assert.AreNotSame(basic,  iam);
            Assert.AreNotSame(basic,  custom);
            Assert.AreNotSame(iam,    custom);

            // Custom carries the sdk's config — same protocol as built-ins
            Assert.AreEqual("https://test.accelbyte.io", custom.BaseUrl);
        }
    }

    // Minimal custom service — identical constructor shape to generated services
    internal class MyValidationService : IAccelByteService
    {
        private readonly IAccelByteInstance _sdk;

        public MyValidationService(IAccelByteInstance sdk)
        {
            _sdk = sdk;
        }

        public string BaseUrl => _sdk.Config.BaseURL();

        public Task<string> DoSomethingAsync(CancellationToken ct = default)
            => Task.FromResult("ok");
    }
}
