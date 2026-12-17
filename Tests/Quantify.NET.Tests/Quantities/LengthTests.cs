using System;
using NUnit.Framework;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using Length = Quantify.NET.Quantities.Length;

namespace Quantify.NET.Tests.Quantities
{
    public class LengthTests
    {
        [Test]
        public void Length_IsSI()
        {
            Assert.That(LengthUnit.Dimensions.IsSI(), Is.True);
        }

        [TestCase(1, "m", 1, "m")]
        [TestCase(1, "m", 1000, "mm")]
        [TestCase(1, "km", 1000, "m")]
        [TestCase(1, "cm", 10, "mm")]
        [TestCase(1, "dam", 10000, "mm")]
        [TestCase(1, "ly", 9460730472580800, "m")]
        [TestCase(1, "yd", 91.44, "cm")]
        public void Length_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Length(valueFrom, (LengthUnit)unitFrom);
            var convertedTo = from.ConvertTo((LengthUnit)unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);
            Assert.That(from == convertedTo, Is.True);
            Assert.That(convertedTo == from, Is.True);

            var convertedBack = convertedTo.ConvertTo((LengthUnit)unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

            var to = new Length(expectedValue, (LengthUnit)unitTo);
            var convertedFrom = to.ConvertTo((LengthUnit)unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
        }

        [TestCase(1, "m", 1000, "mm", 0.001, "km")]
        [TestCase(1, "km", 1000, "m", 0.001, "Mm")]
        [TestCase(1, "cm", 10, "mm", 0.1, "dm")]
        [TestCase(1, "dam", 10000, "mm", 1E+7, "µm")]
        [TestCase(1, "yd", 91.44, "cm", 3, "ft")]
        public void Length_Conversion_MultipleSteps_CorrectResult(
            double valueFrom,
            string unitFrom,
            double expectedValue1,
            string unitTo1,
            double expectedValue2,
            string unitTo2)
        {
            var from = new Length(valueFrom, (LengthUnit)unitFrom);
            var convertedTo1 = from.ConvertTo((LengthUnit)unitTo1);
            var convertedTo2 = from.ConvertTo((LengthUnit)unitTo2);

            Assert.That(
                convertedTo1.Value,
                Is.EqualTo(expectedValue1).Within(1).Ulps,
                () => $"Converted {valueFrom} {unitFrom} to {unitTo1} was not equal to expected value of {expectedValue1}");
            Assert.That(
                convertedTo2.Value,
                Is.EqualTo(expectedValue2).Within(1).Ulps,
                () => $"Converted {valueFrom} {unitFrom} to {unitTo2} was not equal to expected value of {expectedValue2}");

            var convertedTo1From2 = convertedTo2.ConvertTo((LengthUnit)unitTo1);
            var convertedTo2From1 = convertedTo1.ConvertTo((LengthUnit)unitTo2);

            Assert.That(
                convertedTo1From2.Value,
                Is.EqualTo(expectedValue1).Within(1).Ulps,
                () => $"Converted {convertedTo1.Value} {unitTo1} to {unitTo2} was not equal to expected value of {expectedValue1}");
            Assert.That(
                convertedTo2From1.Value,
                Is.EqualTo(expectedValue2).Within(1).Ulps,
                () => $"Converted {convertedTo2.Value} {unitTo2} to {unitTo1} was not equal to expected value of {expectedValue2}");

            var convertedBack1 = convertedTo1.ConvertTo((LengthUnit)unitFrom);
            var convertedBack2 = convertedTo2.ConvertTo((LengthUnit)unitFrom);
            var convertedBack3 = convertedTo1From2.ConvertTo((LengthUnit)unitFrom);
            var convertedBack4 = convertedTo2From1.ConvertTo((LengthUnit)unitFrom);

            Assert.That(
                convertedBack1.Value,
                Is.EqualTo(valueFrom).Within(1).Ulps,
                () => $"Converted {convertedTo1.Value} {convertedTo1.Unit} to {unitFrom} was not equal to expected value of {valueFrom}");
            Assert.That(
                convertedBack2.Value,
                Is.EqualTo(valueFrom).Within(1).Ulps,
                () => $"Converted {convertedTo2.Value} {convertedTo2.Unit} to {unitFrom} was not equal to expected value of {valueFrom}");
            Assert.That(
                convertedBack3.Value,
                Is.EqualTo(valueFrom).Within(1).Ulps,
                () => $"Converted {convertedTo1From2.Value} {convertedTo1From2.Unit} to {unitFrom} was not equal to expected value of {valueFrom}");
            Assert.That(
                convertedBack4.Value,
                Is.EqualTo(valueFrom).Within(1).Ulps,
                () => $"Converted {convertedTo2From1.Value} {convertedTo2From1.Unit} to {unitFrom} was not equal to expected value of {valueFrom}");
        }

        [TestCase(10, "m", "+", 15, "cm", 10.15, "m")]
        [TestCase(15, "cm", "+", 10, "m", 1015, "cm")]
        [TestCase(10, "m", "-", 15, "cm", 9.85, "m")]
        [TestCase(1, "yd", "-", 91.44, "cm", 0, "yd")]
        [TestCase(1, "m", "*", 1, "m", 1, "m²")]
        [TestCase(1, "m", "*", 1, "mm", 0.001, "m²")]
        public void Length_Math_CorrectResult(
            double valueA,
            string unitA,
            string @operator,
            double valueB,
            string unitB,
            double expectedResult,
            string expectedResultUnit)
        {
            var a = new Length(valueA, (LengthUnit)unitA);
            var b = new Length(valueB, (LengthUnit)unitB);

            IQuantity<double> result;
            switch (@operator)
            {
                case "+":
                    result = a + b;
                    break;

                case "-":
                    result = a - b;
                    break;

                case "*":
                    result = a * b;
                    break;

                default:
                    throw new ArgumentOutOfRangeException(nameof(@operator));
            }

            Assert.That(result.Value, Is.EqualTo(expectedResult).Within(1).Ulps);
            Assert.That(result.Unit, Is.EqualTo(expectedResultUnit));
        }

        [TestCase(1d, "cm", 2d, "cm", "cm/cm", 0.5d)]
        [TestCase(1d, "cm", 2d, "m", "cm/m", 0.005d)]
        [TestCase(1d, "m", 20d, "dam", "m/dam", 0.005d)]
        public void Division_CreatesCorrectRatio(double a, string unitA, double b, string unitB, string expectedUnit, double result)
        {
            var lengthA = new Length(a, LengthUnit.Parse(unitA));
            var lengthB = new Length(b, LengthUnit.Parse(unitB));

            Ratio<double> ratio = lengthA / lengthB;
            Assert.That(ratio.Value, Is.EqualTo(a / b));
            Assert.That(ratio.Unit.Abbreviation, Is.EqualTo(expectedUnit));
            Assert.That(ratio.ConvertTo(RatioUnit.PerUnit).Value, Is.EqualTo(result).Within(1).Ulps);
        }

        [Test]
        public void Division_ResultConvertsToNonGenericRatio()
        {
            var lengthA = new Length(1, LengthUnit.Centi.Meter);
            var lengthB = new Length(2, LengthUnit.Meter);

            Ratio ratio = lengthA / lengthB;
            Assert.That(ratio.ConvertTo(RatioUnit.Percent).Value, Is.EqualTo(0.5d).Within(1).Ulps);
        }
    }
}