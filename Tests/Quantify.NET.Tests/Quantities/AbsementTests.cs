//using Quantify.NET.Quantities;
//using NUnit.Framework;
//using Quantify.NET.Quantities.Units;

//namespace Quantify.NET.Tests.Types
//{
//    public class AbsementTests
//    {
//        [TestCase(1, "m.s", 1, "m.s")]
//        [TestCase(20, "m.s", 5.5555555555555558E-06d, "km.h")]
//        [TestCase(1, "ft.s", 5.2609427420000008E-08d, "mi.h")]
//        public void Absement_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
//        {
//            var from = new Absement(valueFrom, (AbsementUnit)unitFrom);
//            var convertedTo = from.AsUnit((AbsementUnit)unitTo);

//            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);

//            var convertedBack = convertedTo.AsUnit((AbsementUnit)unitFrom);

//            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

//            var to = new Absement(expectedValue, (AbsementUnit)unitTo);
//            var convertedFrom = to.AsUnit((AbsementUnit)unitFrom);

//            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
//        }
//    }
//}