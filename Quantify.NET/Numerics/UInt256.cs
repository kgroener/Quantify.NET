using System;
using System.Numerics;

namespace Quantify.NET.Numerics
{
    /// <summary>
    ///     Minimal allocation free 256-bit unsigned integer used for intermediate results of rational arithmetic and formatting
    /// </summary>
    internal readonly struct UInt256 : IEquatable<UInt256>, IComparable<UInt256>
    {
        public readonly UInt128 Hi;
        public readonly UInt128 Lo;

        public UInt256(UInt128 hi, UInt128 lo)
        {
            Hi = hi;
            Lo = lo;
        }

        public static UInt256 Zero => default;

        public static UInt256 One => new(UInt128.Zero, UInt128.One);

        public bool IsZero => Hi == UInt128.Zero && Lo == UInt128.Zero;

        public bool IsOne => Hi == UInt128.Zero && Lo == UInt128.One;

        public int BitLength => Hi != UInt128.Zero ? 256 - (int)UInt128.LeadingZeroCount(Hi) : 128 - (int)UInt128.LeadingZeroCount(Lo);

        public int TrailingZeroCount => Lo != UInt128.Zero ? (int)UInt128.TrailingZeroCount(Lo) : Hi != UInt128.Zero ? 128 + (int)UInt128.TrailingZeroCount(Hi) : 256;

        public static implicit operator UInt256(UInt128 value) => new(UInt128.Zero, value);

        public static explicit operator BigInteger(UInt256 value) => ((BigInteger)value.Hi << 128) | (BigInteger)value.Lo;

        /// <summary>Full 128 x 128 -> 256 bit product</summary>
        public static UInt256 Multiply(UInt128 left, UInt128 right)
        {
            var a0 = (ulong)left;
            var a1 = (ulong)(left >> 64);
            var b0 = (ulong)right;
            var b1 = (ulong)(right >> 64);

            var p00 = (UInt128)a0 * b0;
            var p01 = (UInt128)a0 * b1;
            var p10 = (UInt128)a1 * b0;
            var p11 = (UInt128)a1 * b1;

            var mid = (p00 >> 64) + (ulong)p01 + (ulong)p10;
            var lo = (mid << 64) | (ulong)p00;
            var hi = p11 + (p01 >> 64) + (p10 >> 64) + (mid >> 64);
            return new(hi, lo);
        }

        /// <summary>Product truncated to 256 bits</summary>
        public static UInt256 operator *(UInt256 left, UInt256 right)
        {
            var low = Multiply(left.Lo, right.Lo);
            return new(low.Hi + (left.Hi * right.Lo) + (left.Lo * right.Hi), low.Lo);
        }

        public static UInt256 operator *(UInt256 left, ulong right)
        {
            var low = Multiply(left.Lo, right);
            return new(low.Hi + (left.Hi * right), low.Lo);
        }

        public static UInt256 operator +(UInt256 left, UInt256 right)
        {
            var lo = left.Lo + right.Lo;
            var carry = lo < left.Lo ? UInt128.One : UInt128.Zero;
            return new(left.Hi + right.Hi + carry, lo);
        }

        public static UInt256 operator -(UInt256 left, UInt256 right)
        {
            var borrow = left.Lo < right.Lo ? UInt128.One : UInt128.Zero;
            return new(left.Hi - right.Hi - borrow, left.Lo - right.Lo);
        }

        public static UInt256 operator <<(UInt256 value, int shift)
        {
            if (shift == 0)
            {
                return value;
            }

            if (shift >= 256)
            {
                return Zero;
            }

            if (shift >= 128)
            {
                return new(value.Lo << (shift - 128), UInt128.Zero);
            }

            return new((value.Hi << shift) | (value.Lo >> (128 - shift)), value.Lo << shift);
        }

        public static UInt256 operator >>(UInt256 value, int shift)
        {
            if (shift == 0)
            {
                return value;
            }

            if (shift >= 256)
            {
                return Zero;
            }

            if (shift >= 128)
            {
                return new(UInt128.Zero, value.Hi >> (shift - 128));
            }

            return new(value.Hi >> shift, (value.Lo >> shift) | (value.Hi << (128 - shift)));
        }

        public static bool operator ==(UInt256 left, UInt256 right) => left.Equals(right);

        public static bool operator !=(UInt256 left, UInt256 right) => !left.Equals(right);

        public static bool operator <(UInt256 left, UInt256 right) => left.CompareTo(right) < 0;

        public static bool operator >(UInt256 left, UInt256 right) => left.CompareTo(right) > 0;

        public static bool operator <=(UInt256 left, UInt256 right) => left.CompareTo(right) <= 0;

        public static bool operator >=(UInt256 left, UInt256 right) => left.CompareTo(right) >= 0;

        public int CompareTo(UInt256 other) => Hi != other.Hi ? Hi.CompareTo(other.Hi) : Lo.CompareTo(other.Lo);

        public bool Equals(UInt256 other) => Hi == other.Hi && Lo == other.Lo;

        public override bool Equals(object? obj) => obj is UInt256 other && Equals(other);

        public override int GetHashCode() => HashCode.Combine(Hi, Lo);

        /// <summary>
        ///     Quotient and remainder using binary long division (fast for small quotients, as in continued fractions)
        /// </summary>
        public static UInt256 DivRem(UInt256 dividend, UInt256 divisor, out UInt256 remainder)
        {
            if (dividend.Hi == UInt128.Zero && divisor.Hi == UInt128.Zero)
            {
                var (q, r) = UInt128.DivRem(dividend.Lo, divisor.Lo);
                remainder = r;
                return q;
            }

            if (dividend < divisor)
            {
                remainder = dividend;
                return Zero;
            }

            var shift = dividend.BitLength - divisor.BitLength;
            var d = divisor << shift;
            var quotient = Zero;
            for (var i = shift; i >= 0; i--)
            {
                quotient <<= 1;
                if (dividend >= d)
                {
                    dividend -= d;
                    quotient = new(quotient.Hi, quotient.Lo | UInt128.One);
                }

                d >>= 1;
            }

            remainder = dividend;
            return quotient;
        }

        /// <summary>Divides by a 64-bit value</summary>
        public static UInt256 DivRem(UInt256 dividend, ulong divisor, out ulong remainder)
        {
            UInt128 r = 0;
            Span<ulong> limbs = [(ulong)(dividend.Hi >> 64), (ulong)dividend.Hi, (ulong)(dividend.Lo >> 64), (ulong)dividend.Lo];
            for (var i = 0; i < 4; i++)
            {
                var current = (r << 64) | limbs[i];
                var q = current / divisor;
                r = current - (q * divisor);
                limbs[i] = (ulong)q;
            }

            remainder = (ulong)r;
            return new(((UInt128)limbs[0] << 64) | limbs[1], ((UInt128)limbs[2] << 64) | limbs[3]);
        }

        public static UInt256 GreatestCommonDivisor(UInt256 a, UInt256 b)
        {
            if (a.IsZero)
            {
                return b;
            }

            if (b.IsZero)
            {
                return a;
            }

            var shift = Math.Min(a.TrailingZeroCount, b.TrailingZeroCount);
            a >>= a.TrailingZeroCount;
            do
            {
                b >>= b.TrailingZeroCount;
                if (a > b)
                {
                    (a, b) = (b, a);
                }

                b -= a;
            }
            while (!b.IsZero);

            return a << shift;
        }

        /// <summary>Number of decimal digits</summary>
        public int DigitCount()
        {
            var value = this;
            var count = 0;
            while (value.Hi != UInt128.Zero)
            {
                value = DivRem(value, 10_000_000_000_000_000_000UL, out _);
                count += 19;
            }

            var lo = value.Lo;
            do
            {
                lo /= 10;
                count++;
            }
            while (lo != UInt128.Zero);

            return count;
        }

        /// <summary>Writes the decimal digits (as '0'-'9') into <paramref name="destination"/>, which must be exactly <see cref="DigitCount"/> long</summary>
        public void WriteDigits(Span<char> destination)
        {
            var value = this;
            var position = destination.Length;
            while (value.Hi != UInt128.Zero)
            {
                value = DivRem(value, 10_000_000_000_000_000_000UL, out var chunk);
                for (var i = 0; i < 19; i++)
                {
                    destination[--position] = (char)('0' + (chunk % 10));
                    chunk /= 10;
                }
            }

            var lo = value.Lo;
            do
            {
                var (q, r) = UInt128.DivRem(lo, 10);
                destination[--position] = (char)('0' + (int)r);
                lo = q;
            }
            while (lo != UInt128.Zero);
        }
    }
}
