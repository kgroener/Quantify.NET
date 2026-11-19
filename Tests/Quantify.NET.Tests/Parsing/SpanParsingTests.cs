using System;
using System.Globalization;
using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Parsing
{
    public class SpanParsingTests
    {
        [Test]
        public void Quantity_ParseSpan_ParsesWithoutStringConversion()
        {
            ReadOnlySpan<char> input = " 1,5 m ";

            var result = Length.Parse(input, CultureInfo.GetCultureInfo("nl-NL"));

            Assert.Multiple(() =>
            {
                Assert.That(result.Value, Is.EqualTo(1.5));
                Assert.That(result.Unit, Is.SameAs(LengthUnit.Meter));
            });
        }

        [Test]
        public void Quantity_TryParseSpan_ReturnsFalseForInvalidInput()
        {
            var parsed = Length.TryParse("12.5 not-a-unit".AsSpan(), CultureInfo.InvariantCulture, out var result);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.False);
                Assert.That(result, Is.EqualTo(default(Length)));
            });
        }

        [TestCase("m", "m")]
        [TestCase("meter", "m")]
        [TestCase("km", "km")]
        public void Unit_ParseSpan_ParsesDeclaredNamesAndPrefixedUnits(string input, string expectedAbbreviation)
        {
            var result = LengthUnit.Parse(input.AsSpan(), CultureInfo.InvariantCulture);

            Assert.That(result.Abbreviation, Is.EqualTo(expectedAbbreviation));
        }

        [Test]
        public void Unit_ParseSpan_ParsesGeneratedAlias()
        {
            var result = AngleUnit.Parse("deg".AsSpan(), CultureInfo.InvariantCulture);

            Assert.Multiple(() =>
            {
                Assert.That(result.Abbreviation, Is.EqualTo("deg"));
                Assert.That(result.Convert(180d, AngleUnit.Radian), Is.EqualTo(Math.PI).Within(1).Ulps);
            });
        }

        [Test]
        public void Unit_ParseSpan_PreservesCompositeFallback()
        {
            var result = AreaUnit.Parse("m²".AsSpan(), CultureInfo.InvariantCulture);

            Assert.That(result.Abbreviation, Is.EqualTo("m²"));
        }

        [Test]
        public void Quantity_ImplementsGenericSpanParsing()
        {
            var result = Parse<Length>("42 ft".AsSpan());

            Assert.Multiple(() =>
            {
                Assert.That(result.Value, Is.EqualTo(42));
                Assert.That(result.Unit, Is.SameAs(LengthUnit.Foot));
            });
        }

        private static T Parse<T>(ReadOnlySpan<char> value)
            where T : ISpanParsable<T>
        {
            return T.Parse(value, CultureInfo.InvariantCulture);
        }
    }
}
