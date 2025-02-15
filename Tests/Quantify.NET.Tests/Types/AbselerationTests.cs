//using Quantify.NET.Quantities;
//using NUnit.Framework;
//using Quantify.NET.Quantities.Units;

//namespace Quantify.NET.Tests.Types
//{
//    public class AbselerationTests
//    {
//        [TestCase(1, "m.s^3", 1, "m.s^3")]
//        [TestCase(20, "m.s^3", 4.2866941015089162E-13d, "km.h^3")]
//        [TestCase(1, "ft.s^3", 4.0593693996913586E-15d, "mi.h^3")]
//        public void Abseleration_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
//        {
//            var from = new Abseleration(valueFrom, (AbselerationUnit)unitFrom);
//            var convertedTo = from.AsUnit((AbselerationUnit)unitTo);

//            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);

//            var convertedBack = convertedTo.AsUnit((AbselerationUnit)unitFrom);

//            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

//            var to = new Abseleration(expectedValue, (AbselerationUnit)unitTo);
//            var convertedFrom = to.AsUnit((AbselerationUnit)unitFrom);

//            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
//        }

//        [TestCase(1, "m.s^3", null, "1 m.s^3")]
//        [TestCase(1, "m/s^-3", null, "1 m/s^-3")]
//        [TestCase(1, "m.s^3", "L", "1 meter second cubed")]
//        [TestCase(1, "km.s^3", "S", "1 km/s^-3")]
//        [TestCase(1, "km.s^3", "L", "1 kilometer second cubed")]
//        [TestCase(1, "m.min^3", "0.00:S", "1.00 m/min^-3")]
//        [TestCase(1, "ft.s^3", "0.00:L", "1.00 foot second cubed")]
//        [TestCase(1, "m.ms^3", "0.00:L", "1.00 meter millisecond cubed")]
//        public void Abseleration_ToString_CorrectFormatting(double value, string unit, string format, string expectedResult)
//        {
//            var quantity = new Abseleration(value, (AbselerationUnit)unit);
//            Assert.AreEqual(expectedResult, quantity.ToString(format));
//        }
//    }
//}