// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using NUnit.Framework;
using AccelByte.SDK;

namespace AccelByte.SDK.Tests.EditMode
{
    [TestFixture]
    public class XorTokenEncoderTests
    {
        [Test]
        public void EncodeDecodeSameKey_RoundTrips()
        {
            var encoder = new XorTokenEncoder("my-device-id-1234");
            var original = "eyJhbGciOiJSUzI1NiJ9.refresh_token_value";
            var encoded  = encoder.Encode(original);
            var decoded  = encoder.Decode(encoded);
            Assert.AreEqual(original, decoded);
        }

        [Test]
        public void EncodedValue_DiffersFromOriginal()
        {
            var encoder = new XorTokenEncoder("device-key");
            var original = "plaintext-refresh-token";
            var encoded  = encoder.Encode(original);
            Assert.AreNotEqual(original, encoded);
        }

        [Test]
        public void DifferentKeys_ProduceDifferentEncoding()
        {
            var original = "same-refresh-token";
            var e1 = new XorTokenEncoder("key-one").Encode(original);
            var e2 = new XorTokenEncoder("key-two").Encode(original);
            Assert.AreNotEqual(e1, e2);
        }

        [Test]
        public void SameKeyDifferentInstance_RoundTrips()
        {
            var original = "refresh-token-xyz";
            var encoded  = new XorTokenEncoder("stable-device-id").Encode(original);
            var decoded  = new XorTokenEncoder("stable-device-id").Decode(encoded);
            Assert.AreEqual(original, decoded);
        }

        [Test]
        public void KeyLongerThanInput_RoundTrips()
        {
            var encoder  = new XorTokenEncoder("this-key-is-much-longer-than-the-token");
            var original = "short";
            Assert.AreEqual(original, encoder.Decode(encoder.Encode(original)));
        }

        [Test]
        public void KeyShorterThanInput_RoundTrips()
        {
            var encoder  = new XorTokenEncoder("k");
            var original = "a-very-long-refresh-token-that-exceeds-the-key-length-many-times-over";
            Assert.AreEqual(original, encoder.Decode(encoder.Encode(original)));
        }

        [Test]
        public void EmptyToken_RoundTrips()
        {
            var encoder = new XorTokenEncoder("key");
            Assert.AreEqual("", encoder.Decode(encoder.Encode("")));
        }

        [Test]
        public void UnicodeToken_RoundTrips()
        {
            var encoder  = new XorTokenEncoder("device-id");
            var original = "tøken-wíth-unicödé";
            Assert.AreEqual(original, encoder.Decode(encoder.Encode(original)));
        }

        [Test]
        public void EncodeNullToken_ReturnsEmpty()
        {
            var encoder = new XorTokenEncoder("key");
            Assert.AreEqual("", encoder.Encode(null));
        }

        [Test]
        public void DecodeInvalidBase64_ReturnsNull()
        {
            var encoder = new XorTokenEncoder("key");
            Assert.IsNull(encoder.Decode("not-valid-base64!!!"));
        }
    }
}
