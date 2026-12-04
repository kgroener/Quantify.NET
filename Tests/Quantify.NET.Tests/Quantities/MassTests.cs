using System;
using System.Globalization;
using NUnit.Framework;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    public class MassTests
    {
        [Test]
        public void Mass_IsSI()
        {
            Assert.That(MassUnit.Dimensions.IsSI(), Is.True);
        }

        [TestCase(1, "g", 1, "g")]
        [TestCase(1, "kg", 1000, "g")]
        [TestCase(1, "g", 1000, "mg")]
        [TestCase(1, "oz", 0.028349523125, "kg")]
        [TestCase(1, "lb", 0.45359237, "kg")]
        [TestCase(5, "oz", 14174.7615625, "cg")]
        public void Mass_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Mass(valueFrom, (MassUnit)unitFrom);
            var convertedTo = from.ConvertTo((MassUnit)unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);
            Assert.That(from == convertedTo, Is.True);
            Assert.That(convertedTo == from, Is.True);

            var convertedBack = convertedTo.ConvertTo((MassUnit)unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

            var to = new Mass(expectedValue, (MassUnit)unitTo);
            var convertedFrom = to.ConvertTo((MassUnit)unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
        }

        [TestCase(10, "kg", "+", 15, "g", 10.015, "kg")]
        [TestCase(15, "g", "+", 10, "g", 25, "g")]
        [TestCase(10, "kg", "-", 15, "g", 9.985, "kg")]
        [TestCase(1, "Mg", "-", 1, "t", 0, "Mg")]
        public void Mass_Math_CorrectResult(
            double valueA,
            string unitA,
            string @operator,
            double valueB,
            string unitB,
            double expectedResult,
            string expectedResultUnit)
        {
            var a = new Mass(valueA, (MassUnit)unitA);
            var b = new Mass(valueB, (MassUnit)unitB);

            Mass result;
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

        [TestCase("1 kg", 1d, "kg")]
        [TestCase("0.1 g", 0.1d, "g")]
        [TestCase("  9   mg", 9d, "mg")]
        [TestCase("10.03 t", 10.03, "t")]
        [TestCase("1000   lb", 1000, "lb")]
        [TestCase("1.337 oz", 1.337, "oz")]
        public void Mass_Parse_CorrectResult(string str, double expectedValue, string expectedUnit)
        {
            var mass = Mass.Parse(str, CultureInfo.InvariantCulture);
            Assert.That(mass.Value, Is.EqualTo(expectedValue).Within(1).Ulps);
            Assert.That(mass.Unit.ToString(), Is.EqualTo(expectedUnit));
        }

       
    }
}