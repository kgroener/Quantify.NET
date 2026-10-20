using System;
using NUnit.Framework;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    public class TemperatureTests
    {
        [Test]
        public void Temperature_IsSI()
        {
            Assert.That(TemperatureUnit.Dimensions.IsSI(), Is.True);
        }

        [TestCase(1, "K", 1, "K")]
        [TestCase(1, "°C", 274.15, "K")]
        [TestCase(32, "°F", 0, "°C")]
        [TestCase(0, "°R", 0, "K")]
        [TestCase(0, "K", -273.15, "°C")]
        [TestCase(40, "°C", 313.15, "K")]
        [TestCase(40, "°C", 104, "°F")]
        [TestCase(40, "°C", 563.67, "°R")]
        [TestCase(40, "°C", 563.67, "°Ra")]
        [TestCase(40, "°C", 28.5, "°Rø")]
        [TestCase(40, "°C", 13.2, "°N")]
        [TestCase(40, "°C", 90, "°D")]
        [TestCase(40, "°C", 32, "°Ré")]
        public void Temperature_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Temperature(valueFrom, (TemperatureUnit)unitFrom);
            var convertedTo = from.ConvertTo((TemperatureUnit)unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);
            Assert.That(from == convertedTo, Is.True);
            Assert.That(convertedTo == from, Is.True);

            var convertedBack = convertedTo.ConvertTo((TemperatureUnit)unitFrom);

            // Intermediate values such as 274.15 are not exactly representable in binary, so the round-trip error is bounded by their precision.
            double magnitude = Math.Max(Math.Abs(valueFrom), Math.Abs(expectedValue));
            double tolerance = Math.BitIncrement(magnitude) - magnitude;

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(tolerance));

            var to = new Temperature(expectedValue, (TemperatureUnit)unitTo);
            var convertedFrom = to.ConvertTo((TemperatureUnit)unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(tolerance));
        }

        [TestCase(10, "K", "+", 15, "K", 25, "K")]
        [TestCase(10, "°R", "+", 15, "°R", 25, "°R")]
        [TestCase(10, "K", "+", 15, "°C", 25, "K")]
        [TestCase(10, "°C", "+", 15, "°F", 18.333333333333336, "°C")]
        [TestCase(10, "°F", "+", 15, "°C", 37, "°F")]
        [TestCase(15, "K", "-", 10, "K", 5, "K")]
        [TestCase(15, "°R", "-", 10, "°R", 5, "°R")]
        [TestCase(15, "K", "-", 10, "°C", 5, "K")]
        [TestCase(10, "°C", "-", 15, "°F", 1.6666666666666661, "°C")]
        [TestCase(10, "°F", "-", 15, "°C", -17, "°F")]
        public void Temperature_Math_CorrectResult(
            double valueA,
            string unitA,
            string @operator,
            double valueB,
            string unitB,
            double expectedResult,
            string expectedResultUnit)
        {
            var a = new Temperature(valueA, (TemperatureUnit)unitA);
            var b = new TemperatureDifference(valueB, (TemperatureDifferenceUnit)unitB);

            Temperature result;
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
    }
}