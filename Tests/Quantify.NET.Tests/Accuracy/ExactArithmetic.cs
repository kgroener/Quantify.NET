using System;
using System.Numerics;

namespace Quantify.NET.Tests.Accuracy
{
    /// <summary>
    /// Computes correctly rounded reference results for conversions using exact rational arithmetic.
    /// </summary>
    internal static class ExactArithmetic
    {
        /// <summary>
        /// Returns the correctly rounded double of <c>value * scaleNum / scaleDen + offsetNum / offsetDen</c>.
        /// </summary>
        public static double Affine(double value, long scaleNum, long scaleDen, long offsetNum = 0, long offsetDen = 1)
        {
            var (vn, vd) = ToRational(value);

            var num = (vn * scaleNum * offsetDen) + (offsetNum * vd * scaleDen);
            var den = vd * scaleDen * offsetDen;

            return RoundToDouble(num, den);
        }

        private static (BigInteger Num, BigInteger Den) ToRational(double value)
        {
            if (!double.IsFinite(value))
            {
                throw new ArgumentOutOfRangeException(nameof(value));
            }

            if (value == 0)
            {
                return (BigInteger.Zero, BigInteger.One);
            }

            var bits = BitConverter.DoubleToInt64Bits(value);
            var negative = bits < 0;
            var exponent = (int)((bits >> 52) & 0x7FF);
            var mantissa = bits & 0xFFFFFFFFFFFFFL;

            if (exponent == 0)
            {
                exponent = 1;
            }
            else
            {
                mantissa |= 1L << 52;
            }

            exponent -= 1075;

            BigInteger num = mantissa;
            var den = BigInteger.One;

            if (exponent > 0)
            {
                num <<= exponent;
            }
            else
            {
                den <<= -exponent;
            }

            return (negative ? -num : num, den);
        }

        private static double RoundToDouble(BigInteger num, BigInteger den)
        {
            if (num.IsZero)
            {
                return 0d;
            }

            var negative = (num.Sign < 0) ^ (den.Sign < 0);
            num = BigInteger.Abs(num);
            den = BigInteger.Abs(den);

            // Produce a quotient with at least 55 significant bits, then round to 53 bits (half-to-even) explicitly,
            // taking the division remainder into account as a sticky bit.
            var shift = 62 - (int)(num.GetBitLength() - den.GetBitLength());

            BigInteger q;
            BigInteger r;
            if (shift >= 0)
            {
                q = BigInteger.DivRem(num << shift, den, out r);
            }
            else
            {
                q = BigInteger.DivRem(num, den << -shift, out r);
            }

            var excess = (int)q.GetBitLength() - 53;
            var dropped = q & ((BigInteger.One << excess) - 1);
            var half = BigInteger.One << (excess - 1);
            var mantissa = q >> excess;

            if (dropped > half || (dropped == half && (!r.IsZero || !mantissa.IsEven)))
            {
                mantissa += 1;
            }

            var result = Math.ScaleB((double)mantissa, excess - shift);
            return negative ? -result : result;
        }
    }
}
