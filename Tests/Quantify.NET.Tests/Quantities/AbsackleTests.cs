using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Absackle is the sixth time-integral of displacement: x·t⁶ (S. Mann et al., "Integral Kinematics", IEEE CCECE 2014).
    public class AbsackleTests
    {
        [TestCase(6, "m·s⁶", 2, "s", 3, "m·s⁵")]
        [TestCase(1, "km·h⁶", 30, "min", 2, "km·h⁵")]
        public void Absackle_DividedByTime_IsAbsnap(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Absackle(a, (AbsackleUnit)unitA) / new Time(b, (TimeUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        [TestCase(6, "m·s⁶", 2, "m·s⁵", 3, "s")]
        public void Absackle_DividedByAbsnap_IsTime(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Absackle(a, (AbsackleUnit)unitA) / new Absnap(b, (AbsnapUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        [TestCase(3, "m·s⁶", 2, "s", 6, "m·s⁷")]
        [TestCase(1, "km·h⁶", 30, "min", 0.5, "km·h⁷")]
        public void Absackle_MultipliedByTime_IsAbsop(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Absackle(a, (AbsackleUnit)unitA) * new Time(b, (TimeUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }
    }
}
