// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using AccelByte.SDK;
using AccelByte.SDK.Services.Iam;
using NUnit.Framework;

namespace AccelByte.SDK.Tests.EditMode
{
    public class IamAccessorTests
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

        [Test]
        public void Iam_ExtensionMethod_ReturnsNonNull()
        {
            var iam = _sdk.Iam();
            Assert.IsNotNull(iam);
        }

        [Test]
        public void Iam_ExtensionMethod_ReturnsSameInstanceOnMultipleCalls()
        {
            var first = _sdk.Iam();
            var second = _sdk.Iam();
            Assert.AreSame(first, second);
        }

        [Test]
        public void Iam_Oauth2Accessor_IsNotNull()
        {
            Assert.IsNotNull(_sdk.Iam().Oauth2);
        }

        [Test]
        public void Iam_UsersAccessor_IsNotNull()
        {
            Assert.IsNotNull(_sdk.Iam().Users);
        }

        [Test]
        public void Iam_BansAccessor_IsNotNull()
        {
            Assert.IsNotNull(_sdk.Iam().Bans);
        }

        [Test]
        public void Iam_BansAccessor_Admin_IsNotNull()
        {
            // sdk.Iam().Bans.Admin.BulkBanUsersAsync(...) — Admin-in-middle pattern
            Assert.IsNotNull(_sdk.Iam().Bans.Admin);
        }

        [Test]
        public void Iam_UsersAccessor_Admin_IsNotNull()
        {
            Assert.IsNotNull(_sdk.Iam().Users.Admin);
        }

        [Test]
        public void Iam_TwoSdkInstances_HaveSeparateIamInstances()
        {
            var sdkB = new AccelByteInstance(
                new AccelByteConfig()
                    .WithBaseURL("https://test.accelbyte.io")
                    .WithClientID("client-xyz")
                    .WithNamespace("othergame"));

            var iamA = _sdk.Iam();
            var iamB = sdkB.Iam();

            Assert.AreNotSame(iamA, iamB);
        }

        [Test]
        public void Get_Iam_AndExtensionMethod_ReturnSameInstance()
        {
            var fromExt = _sdk.Iam();
            var fromGet = _sdk.Get<Iam>();
            Assert.AreSame(fromExt, fromGet);
        }
    }
}
