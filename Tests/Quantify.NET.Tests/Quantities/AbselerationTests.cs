using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Types
{
    public class AbselerationTests
    {
        [TestCase(1, "m.s^3", 1, "m.s^3")]
        [TestCase(20, "m.s^3", 4.2866941015089162E-13d, "km.h^3")]
        [TestCase(1, "ft.s^3", 4.0593694143076858E-15d, "mi.h^3")]
        public void Abseleration_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Abseleration(valueFrom, (AbselerationUnit)unitFrom);
            var convertedTo = from.ConvertTo((AbselerationUnit)unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);

            var convertedBack = convertedTo.ConvertTo((AbselerationUnit)unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

            var to = new Abseleration(expectedValue, (AbselerationUnit)unitTo);
            var convertedFrom = to.ConvertTo((AbselerationUnit)unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
        }

        // Abseleration is the third time-integral of displacement: x·t³ (S. Mann et al., "Integral Kinematics", IEEE CCECE 2014).
        [TestCase(6, "m·s³", 2, "s", 3, "m·s²")]
        [TestCase(1, "km·h³", 30, "min", 2, "km·h²")]
        public void Abseleration_DividedByTime_IsAbsity(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Abseleration(a, (AbselerationUnit)unitA) / new Time(b, (TimeUnit)unitB);
            Quantities.OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        [TestCase(6, "m·s³", 2, "m·s²", 3, "s")]
        [TestCase(1, "m·s³", 1, "km·h²", 1d / 3600 / 3600 / 1000, "s")]
        public void Abseleration_DividedByAbsity_IsTime(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Abseleration(a, (AbselerationUnit)unitA) / new Absity(b, (AbsityUnit)unitB);
            Quantities.OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        [TestCase(3, "m·s³", 2, "s", 6, "m·s⁴")]
        [TestCase(1, "km·h³", 30, "min", 0.5, "km·h⁴")]
        public void Abseleration_MultipliedByTime_IsAbserk(double a, string unitA, double b, string unitB, double expected, string expectedUnit)
        {
            var result = new Abseleration(a, (AbselerationUnit)unitA) * new Time(b, (TimeUnit)unitB);
            Quantities.OperatorAssert.IsExpected(result, expected, expectedUnit);
        }

        //[TestCase(1, "m.s^3", null, "1 m.s^3")]
        //[TestCase(1, "m/s^-3", null, "1 m/s^-3")]
        //[TestCase(1, "m.s^3", "L", "1 meter second cubed")]
        //[TestCase(1, "km.s^3", "S", "1 km/s^-3")]
        //[TestCase(1, "km.s^3", "L", "1 kilometer second cubed")]
        //[TestCase(1, "m.min^3", "0.00:S", "1.00 m/min^-3")]
        //[TestCase(1, "ft.s^3", "0.00:L", "1.00 foot second cubed")]
        //[TestCase(1, "m.ms^3", "0.00:L", "1.00 meter millisecond cubed")]
        //public void Abseleration_ToString_CorrectFormatting(double value, string unit, string format, string expectedResult)
        //{
        //    var quantity = new Abseleration(value, (AbselerationUnit)unit);
        //    Assert.AreEqual(expectedResult, quantity.ToString(format));
        //}
    }
}