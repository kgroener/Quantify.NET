using System;
using System.Numerics;
using System.Runtime.InteropServices;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Extensions
{
    internal static class IFloatingPointExtensions
    {
        public static bool IsEqualWithinTolerance<T>(this T a, T b, T? absoluteTolerance = default, uint ulpTolerance = 5)
            where T : IFloatingPoint<T>
        {
            //NaN values are never equal
            if (T.IsNaN(a) || T.IsNaN(b))
            {
                return false;
            }

            //Infinities are never equal
            if (T.IsInfinity(a) || T.IsInfinity(b))
            {
                return false;
            }

            //Check absolute tolerance first
            if (absoluteTolerance is not null && T.Abs(a - b) <= absoluteTolerance)
            {
                return true;
            }

            if (T.Sign(a) != T.Sign(b))
            {
                // This check is specifically used to trap the case of 0 == -0
                // ReSharper disable once CompareOfFloatsByEqualityOperator
                return a == b;
            }

            // Explicit checks for double, float and half
            if (a is double ad && b is double bd)
            {
                return CompareDoubleULP(ulpTolerance, ad, bd);
            }

            if (a is float af && b is float bf)
            {
                return CompareFloatULP(ulpTolerance, af, bf);
            }

            if (a is Half ah && b is Half bh)
            {
                return CompareHalfULP(ulpTolerance, ah, bh);
            }

            if (a is IRationalValue ra  && b is IRationalValue rb)
            {
                return IsRationalEqualWithinTolerance<T>(ulpTolerance, ra, rb);
            }

            // Generic comparison
            var expLength = a.GetExponentByteCount();
            var sigLength = a.GetSignificandByteCount();

            var bytesa = new byte[expLength + sigLength].AsSpan();
            var bytesb = new byte[expLength + sigLength].AsSpan();

            if (a.TryWriteExponentLittleEndian(bytesa[sigLength..], out var _) 
                && a.TryWriteSignificandLittleEndian(bytesa, out var _) 
                && b.TryWriteExponentLittleEndian(bytesb[sigLength..], out var _) 
                && b.TryWriteSignificandLittleEndian(bytesb, out var _))
            {
                var ai = new BigInteger(bytesa);
                var bi = new BigInteger(bytesb);

                return BigInteger.Abs(ai - bi) <= ulpTolerance;
            }

            // last resort try to convert it to double and compare
            return CompareDoubleULP(ulpTolerance, double.CreateChecked(a), double.CreateChecked(b));
        }

        private static bool IsRationalEqualWithinTolerance<T>(uint ulpTolerance, IRationalValue ra, IRationalValue rb) where T : IFloatingPoint<T>
        {
            var exponentA = ra.Exponent;
            var exponentB = rb.Exponent;

            // Nonzero significands are in [1, 2) except at the maximum exponent, where they can only be larger.
            if (Math.Abs(exponentA - exponentB) > 1)
            {
                return false;
            }

            var na = BigInteger.Abs(ra.NumeratorValue);
            var da = ra.DenominatorValue;
            var nb = BigInteger.Abs(rb.NumeratorValue);
            var db = rb.DenominatorValue;

            var minExponent = Math.Min(exponentA, exponentB);
            var maxExponent = Math.Max(exponentA, exponentB);

            // |a - b| = difference / (da * db) * 2^minExponent
            var difference = BigInteger.Abs(((na * db) << (exponentA - minExponent)) - ((nb * da) << (exponentB - minExponent)));

            var maxComponent = ra.MaxComponent;
            var spacingDenominator = BigInteger.Min(
                GetRationalSpacingDenominator(na, da, maxComponent),
                GetRationalSpacingDenominator(nb, db, maxComponent));

            // One ULP is approximately 2^maxExponent / spacingDenominator.
            return difference * spacingDenominator <= ((ulpTolerance * da * db) << (maxExponent - minExponent));
        }

        private static BigInteger GetRationalSpacingDenominator(BigInteger numerator, BigInteger denominator, BigInteger maxComponent)
        {
            // For an extended significand n/d, a nearby fraction of similar size reaches the numerator limit
            // at a denominator of about floor(MaxComponent * d / n), rather than MaxComponent.
            var neighborDenominatorLimit = numerator >= (denominator << 1)
                ? maxComponent * denominator / numerator
                : maxComponent;
            return denominator * neighborDenominatorLimit;
        }

        private static bool CompareDoubleULP(uint ulpTolerance, double ad, double bd)
        {
            var unionA = new DoubleLongUnion();
            var unionB = new DoubleLongUnion();

            unionA.DoubleValue = ad;
            unionB.DoubleValue = bd;

            return Math.Abs(unionA.LongValue - unionB.LongValue) <= ulpTolerance;
        }

        private static bool CompareFloatULP(uint ulpTolerance, float af, float bf)
        {
            var unionA = new FloatIntUnion();
            var unionB = new FloatIntUnion();

            unionA.FloatValue = af;
            unionB.FloatValue = bf;

            return Math.Abs(unionA.IntValue - unionB.IntValue) <= ulpTolerance;
        }

        private static bool CompareHalfULP(uint ulpTolerance, Half ah, Half bh)
        {
            var unionA = new HalfShortUnion();
            var unionB = new HalfShortUnion();

            unionA.HalfValue = ah;
            unionB.HalfValue = bh;

            return Math.Abs(unionA.ShortValue - unionB.ShortValue) <= ulpTolerance;
        }

        [StructLayout(LayoutKind.Explicit)]
        private struct DoubleLongUnion
        {
            [FieldOffset(0)]
            public double DoubleValue;

            [FieldOffset(0)]
            public long LongValue;
        }

        [StructLayout(LayoutKind.Explicit)]
        private struct FloatIntUnion
        {
            [FieldOffset(0)]
            public float FloatValue;

            [FieldOffset(0)]
            public int IntValue;
        }

        [StructLayout(LayoutKind.Explicit)]
        private struct HalfShortUnion
        {
            [FieldOffset(0)]
            public Half HalfValue;

            [FieldOffset(0)]
            public short ShortValue;
        }
    }
}