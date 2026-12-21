// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System.Collections.Generic;
using System.Text;
using AccelByte.SDK.Auth;
using NUnit.Framework;

namespace AccelByte.SDK.Tests.EditMode.Auth
{
    public class Murmur3Tests
    {
        [Test]
        public void Murmur3Vectors()
        {
            var vectors = Fixtures.Section("murmur3Vectors");
            Assert.AreEqual(7, vectors.Count);
            var failures = new List<string>();
            foreach (var v in vectors)
            {
                var input = (string)v["input"];
                var (h1, h2) = Murmur3.Sum128(Encoding.UTF8.GetBytes(input));
                if (h1.ToString("x16") != (string)v["h1"]) failures.Add("h1 of '" + input + "'");
                if (h2.ToString("x16") != (string)v["h2"]) failures.Add("h2 of '" + input + "'");
            }
            Assert.That(failures, Is.Empty);
        }
    }
}
