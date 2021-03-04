using System;
using System.Runtime.InteropServices;

namespace Apocalibs.Units.Helpers
{
    internal static class DoubleComparisonHelper
    {
        public static bool AreAlmostEqual(this double a, double b, double absoluteTolerance = double.Epsilon, uint ulpTolerance = 5)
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