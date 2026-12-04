using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Absity is the second time-integral of displacement: x·t² (S. Mann et al., "Integral Kinematics", IEEE CCECE 2014).
    public class AbsityTests
    {
        [TestCase(6, "m·s²", 2, "s", 3, "m·s")]
        [TestCase(1, "km·h²", 30, "min", 2, "km·h")]
        public void Absity_DividedByTime_IsAbsement(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Absity(a, (AbsityUnit)unitA) / new Time(b, (TimeUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        [TestCase(6, "m·s²", 2, "m·s", 3, "s")]
        [TestCase(1, "km·h²", 2, "km·h", 0.5, "h")]
        [TestCase(1, "m·s²", 1, "km·h", 1d / 3600000, "s")]
        public void Absity_DividedByAbsement_IsTime(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Absity(a, (AbsityUnit)unitA) / new Absement(b, (AbsementUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        [TestCase(3, "m·s²", 2, "s", 6, "m·s³")]
        [TestCase(1, "km·h²", 30, "min", 0.5, "km·h³")]
        public void Absity_MultipliedByTime_IsAbseleration(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Absity(a, (AbsityUnit)unitA) * new Time(b, (TimeUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }
    }
}
