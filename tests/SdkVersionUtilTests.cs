// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    [TestFixture]
    public class SdkVersionUtilTests
    {
        [SetUp]
        public void Reset()
        {
            SdkVersionUtil.SetVersion(SdkVersionUtil.DefaultVersion);
        }

        [Test]
        public void DefaultVersion_IsTwoZeroZero()
        {
            Assert.AreEqual("2.0.0", SdkVersionUtil.Version);
        }

        [Test]
        public void SetVersion_UpdatesVersion()
        {
            SdkVersionUtil.SetVersion("4.1.0");
            Assert.AreEqual("4.1.0", SdkVersionUtil.Version);
        }

        [Test]
        public void SetVersion_IgnoresNull()
        {
            SdkVersionUtil.SetVersion("3.0.0");
            SdkVersionUtil.SetVersion(null);
            Assert.AreEqual("3.0.0", SdkVersionUtil.Version);
        }

        [Test]
        public void SetVersion_IgnoresEmpty()
        {
            SdkVersionUtil.SetVersion("3.0.0");
            SdkVersionUtil.SetVersion("");
            Assert.AreEqual("3.0.0", SdkVersionUtil.Version);
        }

        [Test]
        public void HeaderName_IsCorrect()
        {
            Assert.AreEqual("AccelByte-SDK-Version", SdkVersionUtil.HeaderName);
        }
    }
}
