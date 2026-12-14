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
        public void Unit_TryParseSpan_ParsesCompositeFromSlice()
        {
            var expected = ForceUnit.CreateFrom(MassUnit.Gram, LengthUnit.Foot, TimeUnit.Hour);
            var input = $"ignored {expected.Abbreviation} trailing";
            var span = input.AsSpan(8, expected.Abbreviation.Length);

            var parsed = ForceUnit.TryParse(span, CultureInfo.InvariantCulture, out var result);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That(result, Is.SameAs(expected));
            });
        }

        [Test]
        public void Unit_TryParseSpan_ParsesTwoAndFourComponentComposites()
        {
            var energy = EnergyUnit.CreateFrom(ForceUnit.Newton, LengthUnit.Foot);
            var force = CentrifugalForceUnit.CreateFrom(MassUnit.Gram, LengthUnit.Foot, AngleUnit.Radian, TimeUnit.Hour);

            var energyParsed = EnergyUnit.TryParse(energy.Abbreviation.AsSpan(), CultureInfo.InvariantCulture, out var energyResult);
            var forceParsed = CentrifugalForceUnit.TryParse(force.Abbreviation.AsSpan(), CultureInfo.InvariantCulture, out var forceResult);

            Assert.Multiple(() =>
            {
                Assert.That(energyParsed, Is.True);
                Assert.That(energyResult, Is.SameAs(energy));
                Assert.That(forceParsed, Is.True);
                Assert.That(forceResult, Is.SameAs(force));
            });
        }

        [Test]
        public void Unit_Parse_ParsesFourComponentCompositeBeforeItIsCreated()
        {
            var parsed = MagneticReluctanceUnit.TryParse("ms²·mA²·mg⁻¹·km⁻²".AsSpan(), CultureInfo.InvariantCulture, out var result);
            var expected = MagneticReluctanceUnit.CreateFrom(MassUnit.Milli.Gram, LengthUnit.Kilo.Meter, TimeUnit.Milli.Second, ElectricCurrentUnit.Milli.Ampere);

            Assert.Multiple(() =>
            {
                Assert.That(expected.Abbreviation, Is.EqualTo("ms²·mA²·mg⁻¹·km⁻²"));
                Assert.That(parsed, Is.True);
                Assert.That(result, Is.SameAs(expected));
                Assert.That(ElectricalConductivityUnit.TryParse("s^3*A^2/g/m^3", CultureInfo.InvariantCulture, out var ascii), Is.True);
                Assert.That(ascii?.Abbreviation, Is.EqualTo("s³·A²·g⁻¹·m⁻³"));
            });
        }

        [Test]
        public void Unit_TryParseSpan_PreservesAsciiCompositeFallback()
        {
            var parsed = ForceUnit.TryParse("kg.mm/cs^2".AsSpan(), CultureInfo.InvariantCulture, out var result);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That(result?.Abbreviation, Is.EqualTo("kg·mm·cs⁻²"));
            });
        }

        [TestCase("g.ft.h⁻¹")]
        [TestCase("g·ft·h⁻¹")]
        [TestCase("g.ft.h²")]
        [TestCase("g/ft/h⁻²")]
        [TestCase("g.ft.h⁻².extra")]
        public void Unit_TryParseSpan_RejectsInvalidComposite(string input)
        {
            Assert.That(ForceUnit.TryParse(input.AsSpan(), CultureInfo.InvariantCulture, out _), Is.False);
        }

        [TestCase("g.ft.h⁻²")]
        [TestCase("g·ft·h⁻²")]
        [TestCase("kg.mm.cs⁻²")]
        [TestCase("kg·mm·cs⁻²")]
        public void Unit_TryParseSpan_CachedCompositeDoesNotAllocate(string input)
        {
            AssertCachedCompositeDoesNotAllocate<ForceUnit>(input);
        }

        [Test]
        public void Unit_TryParseSpan_CachedTwoAndFourComponentCompositesDoNotAllocate()
        {
            var energy = EnergyUnit.CreateFrom(ForceUnit.Newton, LengthUnit.Foot);
            var force = CentrifugalForceUnit.CreateFrom(MassUnit.Gram, LengthUnit.Foot, AngleUnit.Radian, TimeUnit.Hour);

            AssertCachedCompositeDoesNotAllocate<EnergyUnit>(energy.Abbreviation);
            AssertCachedCompositeDoesNotAllocate<CentrifugalForceUnit>(force.Abbreviation);
        }


        [TestCase("m·us⁻²")]
        public void TryParse_WithASCIIMicroPrefix_CanBeParsed(string input)
        {
            Assert.That(AccelerationUnit.TryParse(input.AsSpan(), CultureInfo.InvariantCulture, out _), Is.True);
        }

        private static void AssertCachedCompositeDoesNotAllocate<T>(string input) where T : class, ISpanParsable<T>
        {
            var expected = T.Parse(input.AsSpan(), CultureInfo.InvariantCulture);
            for (var i = 0; i < 100; i++)
            {
                T.TryParse(input.AsSpan(), CultureInfo.InvariantCulture, out _);
            }

            var before = GC.GetAllocatedBytesForCurrentThread();
            var parsed = T.TryParse(input.AsSpan(), CultureInfo.InvariantCulture, out var result);
            var allocated = GC.GetAllocatedBytesForCurrentThread() - before;

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That(result, Is.SameAs(expected));
                Assert.That(allocated, Is.Zero);
            });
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
        public void Unit_AbbreviationParsing_RecognizesRegisteredCustomUnitAndQuantity()
        {
            var abbreviation = $"custom{Guid.NewGuid():N}";
            var custom = LengthUnit.CreateCustomUnit(abbreviation, $"custom unit {Guid.NewGuid():N}", 2);

            var parsed = LengthUnit.TryParse(abbreviation.AsSpan(), CultureInfo.InvariantCulture, out var unit);
            var quantity = Length.Parse($"3 {abbreviation}", CultureInfo.InvariantCulture);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That(unit, Is.SameAs(custom));
                Assert.That(quantity.Unit, Is.SameAs(custom));
                Assert.That(quantity.Value, Is.EqualTo(3));
            });
        }

        [Test]
        public void Unit_AbbreviationParsing_RecognizesCompositeWithCustomComponent()
        {
            var custom = LengthUnit.CreateCustomUnit($"custom{Guid.NewGuid():N}", $"custom unit {Guid.NewGuid():N}", 2);
            var expected = VelocityUnit.CreateFrom(custom, TimeUnit.Second);

            var parsed = VelocityUnit.TryParse(expected.Abbreviation.AsSpan(), CultureInfo.InvariantCulture, out var result);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That(result, Is.SameAs(expected));
            });
        }

        [Test]
        public void Unit_AbbreviationParsing_PrefersCustomAbbreviationOverCustomName()
        {
            var id = Guid.NewGuid().ToString("N");
            var byAbbreviation = LengthUnit.CreateCustomUnit($"b{id}", $"first {id}", 2);
            LengthUnit.CreateCustomUnit($"a{id}", $"b{id}", 3);

            var result = LengthUnit.Parse($"b{id}", CultureInfo.InvariantCulture);

            Assert.That(result, Is.SameAs(byAbbreviation));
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
