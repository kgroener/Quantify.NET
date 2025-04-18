using System;
using NUnit.Framework;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    public class TimeTests
    {
        [Test]
        public void Time_IsSI()
        {
            Assert.That(TimeUnit.Dimensions.IsSI(), Is.True);
        }

        [TestCase(1, "s", 1, "s")]
        [TestCase(1, "ks", 1000, "s")]
        [TestCase(1, "s", 1000, "ms")]
        [TestCase(1, "wk", 7, "d")]
        [TestCase(1, "mo", 30.416666666666667, "d")]
        [TestCase(1, "yr", 365, "d")]
        public void Time_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Time(valueFrom, (TimeUnit)unitFrom);
            var convertedTo = from.ConvertTo((TimeUnit)unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);
            Assert.That(from == convertedTo, Is.True);
            Assert.That(convertedTo == from, Is.True);

            var convertedBack = convertedTo.ConvertTo((TimeUnit)unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

            var to = new Time(expectedValue, (TimeUnit)unitTo);
            var convertedFrom = to.ConvertTo((TimeUnit)unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
        }

        [TestCase(10, "s", "+", 15, "m", 910, "s")]
        [TestCase(15, "m", "+", 10, "s", 15.166666666666666, "m")]
        [TestCase(1, "h", "-", 15, "m", 0.75, "h")]
        [TestCase(1, "yr", "-", 12, "mo", 0, "yr")]
        public void Time_Math_CorrectResult(
            double valueA,
            string unitA,
            string @operator,
            double valueB,
            string unitB,
            double expectedResult,
            string expectedResultUnit)
        {
            var a = new Time(valueA, (TimeUnit)unitA);
            var b = new Time(valueB, (TimeUnit)unitB);

            Time result;
            switch (@operator)
            {
                case "+":
                    result = a + b;
                    break;

                case "-":
                    result = a - b;
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(@operator));
            }

            Assert.That(result.Value, Is.EqualTo(expectedResult).Within(1).Ulps);
            Assert.That(result.Unit.ToString(), Is.EqualTo(expectedResultUnit));
        }

        //[TestCase(1, "s", null, "1 s")]
        //[TestCase(1, "ms", null, "1 ms")]
        //[TestCase(1, "ms", "L", "1 millisecond")]
        //[TestCase(1, "s", "S", "1 s")]
        //[TestCase(1, "s", "L", "1 second")]
        //[TestCase(1, "s", "0.00:S", "1.00 s")]
        //[TestCase(1, "s", "0.00:L", "1.00 second")]
        //[TestCase(1, "ms", "0.00:L", "1.00 millisecond")]
        //public void Time_ToString_CorrectFormatting(double value, string unit, string format, string expectedResult)
        //{
        //    var quantity = new Time(value, (TimeUnit)unit);
        //    Assert.AreEqual(expectedResult, quantity.ToString(format));
        //}

        //[Test]
        //public void Time_ToString_InlineFormatting()
        //{
        //    var quantity = new Time(1.123456789, (TimeUnit)"s");
        //    Assert.AreEqual("1.123 s", $"{quantity:G4:S}");
        //    Assert.AreEqual("1.123 second", $"{quantity:G4:L}");
        //    Assert.AreEqual("1.123456789 s", $"{quantity:S}");
        //    Assert.AreEqual("01.12 second", $"{quantity:#00.00:L}");
        //}
    }
}