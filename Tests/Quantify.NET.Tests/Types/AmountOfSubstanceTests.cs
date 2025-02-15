//using Quantify.NET.Quantities;
//using NUnit.Framework;
//using Quantify.NET.Quantities.Units;

//namespace Quantify.NET.Tests.Types
//{
//    public class AmountOfSubstanceTests
//    {
//        [TestCase(1, "mol", 1, "mol")]
//        //[TestCase(1, "mmol", 6.02214076e+20, "particles")]
//        [TestCase(1, "lb-mol", 453.59237, "mol")]
//        public void AmountOfSubstance_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
//        {
//            var from = new AmountOfSubstance(valueFrom, (AmountOfSubstanceUnit)unitFrom);
//            var convertedTo = from.AsUnit((AmountOfSubstanceUnit)unitTo);

//            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);

//            var convertedBack = convertedTo.AsUnit((AmountOfSubstanceUnit)unitFrom);

//            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

//            var to = new AmountOfSubstance(expectedValue, (AmountOfSubstanceUnit)unitTo);
//            var convertedFrom = to.AsUnit((AmountOfSubstanceUnit)unitFrom);

//            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
//        }
//    }
//}