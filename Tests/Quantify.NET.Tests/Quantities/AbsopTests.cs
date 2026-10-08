using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Absop is the seventh time-integral of displacement: x·t⁷ (S. Mann et al., "Integral Kinematics", IEEE CCECE 2014).
    public class AbsopTests
    {
        [TestCase(6, "m.s⁷", 2, "s", 3, "m.s⁶")]
        [TestCase(1, "km.h⁷", 30, "min", 2, "km.h⁶")]
        public void Absop_DividedByTime_IsAbsackle(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Absop(a, (AbsopUnit)unitA) / new Time(b, (TimeUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        [TestCase(6, "m.s⁷", 2, "m.s⁶", 3, "s")]
        public void Absop_DividedByAbsackle_IsTime(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Absop(a, (AbsopUnit)unitA) / new Absackle(b, (AbsackleUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }
    }
}
