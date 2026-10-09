using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Abserk is the fourth time-integral of displacement: x·t⁴ (S. Mann et al., "Integral Kinematics", IEEE CCECE 2014).
    public class AbserkTests
    {
        [TestCase(6, "m.s⁴", 2, "s", 3, "m.s³")]
        [TestCase(1, "km.h⁴", 30, "min", 2, "km.h³")]
        public void Abserk_DividedByTime_IsAbseleration(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Abserk(a, (AbserkUnit)unitA) / new Time(b, (TimeUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        [TestCase(6, "m.s⁴", 2, "m.s³", 3, "s")]
        [TestCase(1, "km.h⁴", 4, "km.h³", 0.25, "h")]
        public void Abserk_DividedByAbseleration_IsTime(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Abserk(a, (AbserkUnit)unitA) / new Abseleration(b, (AbselerationUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        [TestCase(3, "m.s⁴", 2, "s", 6, "m.s⁵")]
        [TestCase(1, "km.h⁴", 30, "min", 0.5, "km.h⁵")]
        public void Abserk_MultipliedByTime_IsAbsnap(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Abserk(a, (AbserkUnit)unitA) * new Time(b, (TimeUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }
    }
}
