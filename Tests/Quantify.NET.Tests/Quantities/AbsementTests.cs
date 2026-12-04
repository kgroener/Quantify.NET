using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Tests.Quantities;

namespace Quantify.NET.Tests.Types
{
    public class AbsementTests
    {
        [TestCase(1, "m·s", 1, "m·s")]
        [TestCase(20, "m·s", 5.5555555555555558E-06d, "km·h")]
        [TestCase(1, "ft.s", 5.2609427609427611E-08d, "mi.h")]
        public void Absement_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Absement(valueFrom, (AbsementUnit)unitFrom);
            var convertedTo = from.ConvertTo((AbsementUnit)unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);

            var convertedBack = convertedTo.ConvertTo((AbsementUnit)unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

            var to = new Absement(expectedValue, (AbsementUnit)unitTo);
            var convertedFrom = to.ConvertTo((AbsementUnit)unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
        }

        // Absement is the time-integral of displacement: A = x·t (S. Mann et al., "Integral Kinematics", IEEE CCECE 2014).
        [TestCase(10, "m·s", 2, "s", 5, "m")]
        [TestCase(1, "km·h", 30, "min", 2, "km")]
        [TestCase(1, "m·s", 1, "min", 1d / 60, "m")]
        public void Absement_DividedByTime_IsLength(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Absement(a, (AbsementUnit)unitA) / new Time(b, (TimeUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        [TestCase(10, "m·s", 2, "m", 5, "s")]
        [TestCase(1, "km·h", 500, "m", 2, "h")]
        public void Absement_DividedByLength_IsTime(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Absement(a, (AbsementUnit)unitA) / new Length(b, (LengthUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        [TestCase(2, "m·s", 3, "s", 6, "m·s²")]
        [TestCase(1, "km·h", 30, "min", 0.5, "km·h²")]
        public void Absement_MultipliedByTime_IsAbsity(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Absement(a, (AbsementUnit)unitA) * new Time(b, (TimeUnit)unitB);
            OperatorAssert.IsExpected(result, expected, expectedUnit);
        }
    }
}