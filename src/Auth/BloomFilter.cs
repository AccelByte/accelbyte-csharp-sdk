// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

using System;
using System.Numerics;
using System.Text;

namespace AccelByte.SDK.Auth
{
    /// <summary>
    /// Raw revocation filter fields as the backend returns them. <c>Bits</c> are unsigned 64-bit words; build them with
    /// <see cref="WordOf"/> so no value goes through a double.
    /// </summary>
    public sealed class BloomParams
    {
        private static readonly BigInteger MaxWord = (BigInteger.One << 64) - BigInteger.One;

        /// <summary>The <c>m</c> field, null when absent (then m = Bits.Length * 64).</summary>
        public long? M { get; }
        /// <summary>The number of hash locations.</summary>
        public long K { get; }
        /// <summary>The filter words.</summary>
        public ulong[] Bits { get; }

        public BloomParams(long? m, long k, ulong[] bits)
        {
            M = m;
            K = k;
            Bits = bits == null ? new ulong[0] : (ulong[])bits.Clone();
        }

        /// <summary>
        /// Converts one parsed JSON number to an unsigned 64-bit word. Accepts the integer types, a
        /// <see cref="BigInteger"/> in 0..2^64-1 (what Newtonsoft yields above long range) and a decimal string. Floating
        /// point values are rejected: they cannot hold a 64-bit word exactly.
        /// </summary>
        /// <exception cref="ArgumentException">The value is not an unsigned 64-bit integer.</exception>
        public static ulong WordOf(object value)
        {
            BigInteger b;
            switch (value)
            {
                case null: throw new ArgumentException("bloom word is null");
                case BigInteger bi: b = bi; break;
                case ulong u: return u;
                case long l: b = l; break;
                case int i: b = i; break;
                case uint ui: b = ui; break;
                case short s: b = s; break;
                case ushort us: b = us; break;
                case byte by: b = by; break;
                case sbyte sb: b = sb; break;
                case string str:
                    if (!BigInteger.TryParse(str.Trim(), System.Globalization.NumberStyles.AllowLeadingSign,
                            System.Globalization.CultureInfo.InvariantCulture, out b))
                        throw new ArgumentException("bloom word is not an integer: " + str);
                    break;
                default: throw new ArgumentException("bloom word is not an exact integer: " + value);
            }
            if (b.Sign < 0 || b > MaxWord) throw new ArgumentException("bloom word out of unsigned 64-bit range: " + b);
            return (ulong)b;
        }
    }

    /// <summary>
    /// Revocation bloom filter, bit-compatible with the IAM backend: murmur3 x64 128 (seed 0) over the UTF-8 bytes of the
    /// raw token; combined = (long)h1; for each of k rounds the index is (combined and 0x7FFFFFFFFFFFFFFF) % m, then
    /// combined += (long)h2 (wraparound). Bit i is word i >> 6, bit i and 63 (least significant first).
    /// </summary>
    public sealed class BloomFilter
    {
        private readonly long m;
        private readonly long k;
        private readonly ulong[] bits;

        private BloomFilter(long m, long k, ulong[] bits)
        {
            this.m = m; this.k = k; this.bits = bits;
        }

        /// <summary>Validates and builds a filter.</summary>
        /// <param name="m">The m field when present; it must equal bits.Length * 64.</param>
        /// <param name="k">Hash count, 1..64.</param>
        /// <param name="bits">Unsigned 64-bit words, not empty.</param>
        /// <exception cref="ArgumentException">Empty bits, k outside 1..64, or m present and unequal to length * 64.</exception>
        public static BloomFilter Create(long? m, long k, ulong[] bits)
        {
            if (bits == null || bits.Length == 0) throw new ArgumentException("bloom filter: empty bits");
            if (k < 1 || k > 64) throw new ArgumentException("bloom filter: k=" + k + " out of range 1..64");
            long size = (long)bits.Length * 64;
            if (m.HasValue && m.Value != size)
                throw new ArgumentException("bloom filter: m=" + m.Value + " does not equal len(bits)*64=" + size);
            return new BloomFilter(size, k, (ulong[])bits.Clone());
        }

        /// <summary>Builds a filter from raw provider fields.</summary>
        public static BloomFilter Create(BloomParams p)
        {
            if (p == null) throw new ArgumentException("bloom filter: no parameters");
            return Create(p.M, p.K, p.Bits);
        }

        /// <summary>Whether <paramref name="token"/> is (probably) in the filter; false means definitely not revoked.</summary>
        public bool MightContain(string token)
        {
            var (h1, h2) = Murmur3.Sum128(Encoding.UTF8.GetBytes(token));
            unchecked
            {
                long combined = (long)h1;
                for (long i = 0; i < k; i++)
                {
                    long idx = (combined & 0x7FFFFFFFFFFFFFFFL) % m;
                    if ((bits[(int)(idx >> 6)] & (1UL << (int)(idx & 63))) == 0) return false;
                    combined += (long)h2;
                }
            }
            return true;
        }
    }
}
