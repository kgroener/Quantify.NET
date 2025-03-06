using System;
using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Types
{
    public class AreaTests
    {
        [TestCase(1, "m^2", 1, "m²")]
        [TestCase(1, "m^2", 1, "m^2")]
        [TestCase(1, "m^2", 1000000, "mm^2")]
        [TestCase(1, "km^2", 1000000, "m^2")]
        [TestCase(1, "cm^2", 100, "mm^2")]
        [TestCase(1, "dam^2", 100000000, "mm^2")]
        [TestCase(1, "yd^2", 8361.2736, "cm^2")]
        [TestCase(1, "m^2", 10.76391041670972, "ft^2")]
        [TestCase(1, "ha", 10000, "m^2")]
        public void Area_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Area(valueFrom, (AreaUnit)unitFrom);
            var convertedTo = from.ConvertTo((AreaUnit)unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);

            var convertedBack = convertedTo.ConvertTo((AreaUnit)unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

            var to = new Area(expectedValue, (AreaUnit)unitTo);
            var convertedFrom = to.ConvertTo((AreaUnit)unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
        }

        [TestCase(10, "m^2", "+", 15, "cm^2", 10.0015, "m^2")]
        [TestCase(15, "cm^2", "+", 10, "m^2", 100015, "cm^2")]
        [TestCase(10, "m^2", "-", 15, "cm^2", 9.9985, "m^2")]
        [TestCase(1, "yd^2", "-", 8361.2736, "cm^2", 0, "yd^2")]
        public void Area_Math_CorrectResult(
            double valueA,
            string unitA,
            string @operator,
            double valueB,
            string unitB,
            double expectedResult,
            string expectedResultUnit)
        {
            var a = new Area(valueA, (AreaUnit)unitA);
            var b = new Area(valueB, (AreaUnit)unitB);

            Area result;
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

            Assert.That(result.Value, Is.EqualTo(expectedResult).Within(3E-16));
            Assert.That(result.Unit.ToString(), Is.EqualTo(expectedResultUnit));
        }
    }
}