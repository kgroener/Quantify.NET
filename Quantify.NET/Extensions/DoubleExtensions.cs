using System;
using System.Runtime.InteropServices;

namespace Quantify.NET.Helpers
{
    internal static class DoubleExtensions
    {
        public static bool IsEqualWithinTolerance(this double a, double b, double absoluteTolerance = double.Epsilon, uint ulpTolerance = 5)
        {
            //NaN values are never equal
            if (double.IsNaN(a) || double.IsNaN(b))
            {
                return false;
            }

            //Infinities are never equal
            if (double.IsInfinity(a) || double.IsInfinity(b))
            {
                return false;
            }

            //Check absolute tolerance first
            if (Math.Abs(a - b) <= absoluteTolerance)
            {
                return true;
            }

            if (Math.Sign(a) != Math.Sign(b))
            {
                // This check is specifically used to trap the case of 0 == -0
                // ReSharper disable once CompareOfFloatsByEqualityOperator
                return a == b;
            }

            //Check how many floating point values can exist in between the two numbers (Units in last place - ULP)
            var unionA = new DoubleLongUnion();
            var unionB = new DoubleLongUnion();

            unionA.DoubleValue = a;
            unionB.DoubleValue = b;

            return Math.Abs(unionA.LongValue - unionB.LongValue) <= ulpTolerance;
        }

        [StructLayout(LayoutKind.Explicit)]
        private struct DoubleLongUnion
        {
            [FieldOffset(0)]
            public double DoubleValue;

            [FieldOffset(0)]
            public long LongValue;
        }
    }
}