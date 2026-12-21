// Copyright (c) 2026 AccelByte Inc.
// Licensed under the MIT License. See the LICENSE.md file in the repository root for details.

// MurmurHash3 x64 128-bit, seed 0: the variant the IAM backend uses (spaolacci/murmur3 Sum128).
// In-tree so core takes no new dependency.
namespace AccelByte.SDK.Auth
{
    internal static class Murmur3
    {
        private const ulong C1 = 0x87c37b91114253d5UL;
        private const ulong C2 = 0x4cf5ad432745937fUL;

        private static ulong Rotl(ulong x, int r) => (x << r) | (x >> (64 - r));

        private static ulong Fmix(ulong k)
        {
            unchecked
            {
                k ^= k >> 33;
                k *= 0xff51afd7ed558ccdUL;
                k ^= k >> 33;
                k *= 0xc4ceb9fe1a85ec53UL;
                k ^= k >> 33;
                return k;
            }
        }

        private static ulong Le64(byte[] d, int off)
        {
            ulong v = 0;
            for (int i = 7; i >= 0; i--) v = (v << 8) | d[off + i];
            return v;
        }

        /// <summary>Hashes <paramref name="data"/> with seed 0 and returns the two 64-bit halves.</summary>
        internal static (ulong h1, ulong h2) Sum128(byte[] data)
        {
            unchecked
            {
                ulong h1 = 0, h2 = 0;
                int n = data.Length;
                int nblocks = n / 16;
                for (int i = 0; i < nblocks; i++)
                {
                    ulong k1 = Le64(data, i * 16);
                    ulong k2 = Le64(data, i * 16 + 8);

                    k1 *= C1; k1 = Rotl(k1, 31); k1 *= C2;
                    h1 ^= k1;
                    h1 = Rotl(h1, 27); h1 += h2; h1 = h1 * 5 + 0x52dce729UL;

                    k2 *= C2; k2 = Rotl(k2, 33); k2 *= C1;
                    h2 ^= k2;
                    h2 = Rotl(h2, 31); h2 += h1; h2 = h2 * 5 + 0x38495ab5UL;
                }

                int tailStart = nblocks * 16;
                int tailLen = n - tailStart;
                ulong t1 = 0, t2 = 0;
                for (int i = tailLen - 1; i >= 8; i--) t2 ^= (ulong)data[tailStart + i] << ((i - 8) * 8);
                if (tailLen > 8)
                {
                    t2 *= C2; t2 = Rotl(t2, 33); t2 *= C1;
                    h2 ^= t2;
                }
                int top = tailLen < 8 ? tailLen : 8;
                for (int i = top - 1; i >= 0; i--) t1 ^= (ulong)data[tailStart + i] << (i * 8);
                if (tailLen > 0)
                {
                    t1 *= C1; t1 = Rotl(t1, 31); t1 *= C2;
                    h1 ^= t1;
                }

                h1 ^= (ulong)n;
                h2 ^= (ulong)n;
                h1 += h2;
                h2 += h1;
                h1 = Fmix(h1);
                h2 = Fmix(h2);
                h1 += h2;
                h2 += h1;
                return (h1, h2);
            }
        }
    }
}
