using System;
using Apocalibs.Units.Quantities.SI;
using NUnit.Framework;

namespace Apocalibs.Units.Tests.Types
{
    public class TimeTests
    {
        [TestCase(1, "s", 1, "s")]
        [TestCase(1, "ks", 1000, "s")]
        [TestCase(1, "s", 1000, "ms")]
        [TestCase(1, "wk", 7, "d")]
        [TestCase(1, "mo", 30.416666666666667, "d")]
        [TestCase(1, "yr", 365, "d")]
        public void Time_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Time(valueFrom, unitFrom);
            var convertedTo = from.AsUnit(unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);

            var convertedBack = convertedTo.AsUnit(unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

            var to = new Time(expectedValue, unitTo);
            var convertedFrom = to.AsUnit(unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
        }

        [TestCase(10, "s", "+", 15, "m", 910, "s")]
        [TestCase(15, "m", "+", 10, "s", 15.166666666666666, "m")]
        [TestCase(1, "h", "-", 15, "m", 0.75, "h")]
        [TestCase(1, "yr", "-", 12, "mo", 0, "yr")]
        public void Time_Math_CorrectResult(double valueA, string unitA, string @operator, double valueB, string unitB, double expectedResult, string expectedResultUnit)
        {
            var a = new Time(valueA, unitA);
            var b = new Time(valueB, unitB);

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
            Assert.That(result.Unit, Is.EqualTo(expectedResultUnit));
        }
    }
}