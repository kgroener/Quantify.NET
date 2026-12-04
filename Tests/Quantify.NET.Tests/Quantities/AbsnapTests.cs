using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Absnap is the fifth time-integral of displacement: x·t⁵ (S. Mann et al., "Integral Kinematics", IEEE CCECE 2014).
    public class AbsnapTests
    {
        [TestCase(6, "m·s⁵", 2, "s", 3, "m·s⁴")]
        [TestCase(1, "km·h⁵", 30, "min", 2, "km·h⁴")]
        public void Absnap_DividedByTime_IsAbserk(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Absnap(a, (AbsnapUnit)unitA) / new Time(b, (TimeUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        [TestCase(6, "m·s⁵", 2, "m·s⁴", 3, "s")]
        public void Absnap_DividedByAbserk_IsTime(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Absnap(a, (AbsnapUnit)unitA) / new Abserk(b, (AbserkUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        [TestCase(3, "m·s⁵", 2, "s", 6, "m·s⁶")]
        [TestCase(1, "km·h⁵", 30, "min", 0.5, "km·h⁶")]
        public void Absnap_MultipliedByTime_IsAbsackle(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Absnap(a, (AbsnapUnit)unitA) * new Time(b, (TimeUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }
    }
}
