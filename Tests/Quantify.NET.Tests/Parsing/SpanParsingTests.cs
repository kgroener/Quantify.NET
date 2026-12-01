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
        [TestCase("kilometer", "km")]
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
        public void Unit_NameParsing_DoesNotDependOnCachedCompositeUnits()
        {
            const string name = "foot squared";
            var before = AreaUnit.TryParse(name.AsSpan(), CultureInfo.InvariantCulture, out _);
            var composite = AreaUnit.CreateFrom(LengthUnit.Foot);
            var after = AreaUnit.TryParse(name.AsSpan(), CultureInfo.InvariantCulture, out _);

            Assert.Multiple(() =>
            {
                Assert.That(composite.Name, Is.EqualTo(name));
                Assert.That(before, Is.False);
                Assert.That(after, Is.False);
                Assert.That(AreaUnit.Parse(composite.Abbreviation, CultureInfo.InvariantCulture), Is.EqualTo(composite));
            });
        }

        [Test]
        public void Unit_NameParsing_DoesNotDependOnCachedBinaryPrefixes()
        {
            const string name = "qubioctet";
            var before = InformationUnit.Parse(name.AsSpan(), CultureInfo.InvariantCulture);
            var prefixed = InformationUnit.Qubi.Octet;
            var after = InformationUnit.Parse(name.AsSpan(), CultureInfo.InvariantCulture);

            Assert.Multiple(() =>
            {
                Assert.That(prefixed.Name, Is.EqualTo(name));
                Assert.That(before, Is.SameAs(prefixed));
                Assert.That(after, Is.SameAs(prefixed));
                Assert.That(InformationUnit.Parse(prefixed.Abbreviation, CultureInfo.InvariantCulture), Is.SameAs(prefixed));
            });
        }

        [Test]
        public void Unit_NameParsing_DoesNotDependOnCachedAliases()
        {
            var name = $"aliasname{Guid.NewGuid():N}";
            var abbreviation = $"alias{Guid.NewGuid():N}";
            var before = LengthUnit.TryParse(name.AsSpan(), CultureInfo.InvariantCulture, out _);
            var alias = LengthUnit.Meter.GetAlias(abbreviation, name);
            var after = LengthUnit.TryParse(name.AsSpan(), CultureInfo.InvariantCulture, out _);

            Assert.Multiple(() =>
            {
                Assert.That(before, Is.False);
                Assert.That(after, Is.False);
                Assert.That(LengthUnit.Parse(abbreviation, CultureInfo.InvariantCulture), Is.SameAs(alias));
            });
        }

        [Test]
        public void Unit_NameParsing_RecognizesRegisteredCustomUnitAndQuantity()
        {
            var name = $"custom unit {Guid.NewGuid():N}";
            var custom = LengthUnit.CreateCustomUnit($"custom{Guid.NewGuid():N}", name, 2);

            var unit = LengthUnit.Parse(name.AsSpan(), CultureInfo.InvariantCulture);
            var quantity = Length.Parse($"3 {name}", CultureInfo.InvariantCulture);

            Assert.Multiple(() =>
            {
                Assert.That(unit, Is.SameAs(custom));
                Assert.That(quantity.Unit, Is.SameAs(custom));
                Assert.That(quantity.Value, Is.EqualTo(3));
            });
        }

        [Test]
        public void Unit_NameParsing_UsesOrdinalAbbreviationOrderForCustomNameCollisions()
        {
            var id = Guid.NewGuid().ToString("N");
            var name = $"duplicate unit {id}";
            LengthUnit.CreateCustomUnit($"z{id}", name, 2);
            var first = LengthUnit.CreateCustomUnit($"a{id}", name, 3);

            var result = LengthUnit.Parse(name, CultureInfo.InvariantCulture);

            Assert.That(result, Is.SameAs(first));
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
