using System;
using System.Numerics;
using System.Runtime.InteropServices;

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

            // Generic comparison
            var expLength = a.GetExponentByteCount();
            var sigLength = a.GetSignificandByteCount();

            var bytesa = new byte[expLength + sigLength].AsSpan();
            var bytesb = new byte[expLength + sigLength].AsSpan();

            if (a.TryWriteExponentLittleEndian(bytesa.Slice(sigLength), out var _) && a.TryWriteSignificandLittleEndian(bytesa, out var _)
                && b.TryWriteExponentLittleEndian(bytesb.Slice(sigLength), out var _) && b.TryWriteSignificandLittleEndian(bytesb, out var _))
            {
                var ai = new BigInteger(bytesa);
                var bi = new BigInteger(bytesb);

                return BigInteger.Abs(ai - bi) <= ulpTolerance;
            }

            // last resort try to convert it to double and compare
            return CompareDoubleULP(ulpTolerance, double.CreateChecked(a), double.CreateChecked(b));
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