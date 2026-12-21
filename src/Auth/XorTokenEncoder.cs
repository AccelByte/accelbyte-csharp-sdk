// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.
using System;
using System.Text;

namespace AccelByte.SDK
{
    public class XorTokenEncoder
    {
        private readonly byte[] keyBytes;

        public XorTokenEncoder(string deviceId)
        {
            if (string.IsNullOrEmpty(deviceId))
                throw new ArgumentException("Device ID must not be empty.", nameof(deviceId));
            keyBytes = Encoding.UTF8.GetBytes(deviceId);
        }

        /// <summary>XOR-obfuscates the token with the device ID (not encryption) and returns a Base64 string safe for storage.</summary>
        public string Encode(string plainToken)
        {
            if (string.IsNullOrEmpty(plainToken)) return "";
            var result = XorBytes(Encoding.UTF8.GetBytes(plainToken));
            return Convert.ToBase64String(result);
        }

        /// <summary>
        /// Decodes a Base64 string produced by <see cref="Encode"/>.
        /// Returns null if the input is not valid Base64.
        /// </summary>
        public string Decode(string encodedToken)
        {
            if (string.IsNullOrEmpty(encodedToken)) return "";
            try
            {
                var result = XorBytes(Convert.FromBase64String(encodedToken));
                return Encoding.UTF8.GetString(result);
            }
            catch (FormatException)
            {
                return null;
            }
        }

        private byte[] XorBytes(byte[] input)
        {
            var result = new byte[input.Length];
            for (int i = 0; i < input.Length; i++)
                result[i] = (byte)(input[i] ^ keyBytes[i % keyBytes.Length]);
            return result;
        }
    }
}
