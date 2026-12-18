using NUnit.Framework;
using Quantify.NET.Exceptions;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Quantify.NET.Tests.Units
{
    /// <summary>
    /// Tests for the <see cref="Unit"/> utility class, which parses units of any known quantity.
    /// </summary>
    public class UnitTryParseTests
    {
        private const int UnitsPerQuantity = 25;

        private static IEnumerable<TestCaseData> DeclaredUnits()
        {
            yield return new TestCaseData("Hz", FrequencyUnit.Hertz).SetArgDisplayNames("Hz");
            yield return new TestCaseData("W", PowerUnit.Watt).SetArgDisplayNames("W");
            yield return new TestCaseData("lb", MassUnit.Pound).SetArgDisplayNames("lb");
            yield return new TestCaseData("g", MassUnit.Gram).SetArgDisplayNames("g");
        }

        [TestCaseSource(nameof(DeclaredUnits))]
        public void TryParse_UniqueDeclaredAbbreviation_ReturnsDeclaredUnit(string input, IUnit expected)
        {
            var parsed = Unit.TryParse(input, CultureInfo.InvariantCulture, out var unit);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That(unit, Is.SameAs(expected));
            });
        }

        [TestCase("km", typeof(LengthUnit), "km")]
        [TestCase("kg", typeof(MassUnit), "kg")]
        [TestCase("kilometer", typeof(LengthUnit), "km")]
        [TestCase("meter", typeof(LengthUnit), "m")]
        public void TryParse_PrefixedUnitOrUnitName_ReturnsUnitOfOwningQuantity(string input, System.Type expectedType, string expectedAbbreviation)
        {
            var parsed = Unit.TryParse(input, CultureInfo.InvariantCulture, out var unit);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That(unit, Is.TypeOf(expectedType));
                Assert.That(unit?.Abbreviation, Is.EqualTo(expectedAbbreviation));
            });
        }

        [Test]
        public void TryParse_UnitName_ReturnsSameInstanceAsQuantitySpecificParse()
        {
            var parsed = Unit.TryParse("meter", CultureInfo.InvariantCulture, out var unit);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That(unit, Is.SameAs(LengthUnit.Meter));
            });
        }

        [TestCase("m²", typeof(AreaUnit), "m²")]
        [TestCase("m/s", typeof(VelocityUnit), "m·s⁻¹")]
        [TestCase("m·s⁻¹", typeof(VelocityUnit), "m·s⁻¹")]
        public void TryParse_CompositeUnit_ReturnsCompositeUnitOfOwningQuantity(string input, System.Type expectedType, string expectedAbbreviation)
        {
            var parsed = Unit.TryParse(input, CultureInfo.InvariantCulture, out var unit);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That(unit, Is.TypeOf(expectedType));
                Assert.That(unit?.Abbreviation, Is.EqualTo(expectedAbbreviation));
            });
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase("xyz")]
        [TestCase("12.5 kg")]
        [TestCase("kg kg")]
        public void TryParse_InvalidInput_ReturnsFalseAndNullUnit(string input)
        {
            var parsed = Unit.TryParse(input, CultureInfo.InvariantCulture, out var unit);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.False);
                Assert.That(unit, Is.Null);
            });
        }

        [Test]
        public void TryParse_NullProvider_ParsesUnit()
        {
            var parsed = Unit.TryParse("Hz", null, out var unit);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That(unit, Is.SameAs(FrequencyUnit.Hertz));
            });
        }

        [TestCase("J")]
        [TestCase("N")]
        [TestCase("K")]
        [TestCase("°C")]
        [TestCase("s")]
        [TestCase("kg·m·s⁻²")]
        public void TryParse_AbbreviationSharedByMultipleQuantities_ReturnsUnitOfFirstMatchingQuantity(string input)
        {
            var matches = new List<IUnit>();
            foreach (var quantity in QuantityList.GetQuantities().OrderBy(q => q.GetDimensions()).ThenByDescending(q => q.ParsePriority))
            {
                if (quantity.TryParseUnit(input, CultureInfo.InvariantCulture, out var match))
                {
                    matches.Add(match!);
                }
            }

            var parsed = Unit.TryParse(input, CultureInfo.InvariantCulture, out var unit);

            Assert.Multiple(() =>
            {
                Assert.That(matches, Has.Count.GreaterThan(1), "Test input is expected to be ambiguous between quantities.");
                Assert.That(parsed, Is.True);
                Assert.That(unit, Is.SameAs(matches[0]));
            });
        }

        // Composite parsing of earlier quantities (e.g. AngularFrequency) must not skip the '℧' symbol and match 'h·m⁻¹'
        [TestCase("h℧·m⁻¹")]
        [TestCase("r℧·m⁻¹")]
        public void TryParse_PrefixedMhoPerMeter_ReturnsElectricalConductivityUnit(string input)
        {
            var parsed = Unit.TryParse(input, CultureInfo.InvariantCulture, out var unit);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That(unit, Is.TypeOf<ElectricalConductivityUnit>());
                Assert.That(unit?.Abbreviation, Is.EqualTo(input));
            });
        }

        [Test]
        public void TryParse_CustomUnitAbbreviation_ReturnsCustomUnit()
        {
            var abbreviation = $"custom{System.Guid.NewGuid():N}";
            var custom = MassUnit.CreateCustomUnit(abbreviation, $"custom unit {System.Guid.NewGuid():N}", 2);

            var parsed = Unit.TryParse(abbreviation, CultureInfo.InvariantCulture, out var unit);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That(unit, Is.SameAs(custom));
            });
        }

        public static IEnumerable<TestCaseData> GetQuantities()
        {
            foreach (var quantity in QuantityList.GetQuantities())
            {
                yield return new TestCaseData(quantity).SetName($"{{m}} {quantity.Name}");
            }
        }

        [TestCaseSource(nameof(GetQuantities))]
        [Parallelizable]
        public void TryParse_AbbreviationOfAnyKnownUnit_RoundTrips(QuantityList.Quantity quantity)
        {
            // EnumerateUnits is effectively unbounded (composites of composites), so limit it before filtering
            var failures = quantity.EnumerateUnits()
                .Take(UnitsPerQuantity)
                .Where(u => !string.IsNullOrWhiteSpace(u.Abbreviation) && !RoundTrips(quantity, u))
                .Select(u => u.Abbreviation)
                .ToList();

            Assert.That(failures, Is.Empty);
        }

        private static bool RoundTrips(QuantityList.Quantity quantity, IUnit unit)
        {
            try
            {
                return Unit.TryParse(unit.Abbreviation, CultureInfo.InvariantCulture, out var parsed) && parsed!.Abbreviation == unit.Abbreviation;
            }
            catch (AmbiguousUnitException)
            {
                // E.g. cs, which is both the centisecond and the standard cup (cₛ written with an ASCII postfix), still parses as a unit of its own quantity
                return quantity.TryParseUnit(unit.Abbreviation, CultureInfo.InvariantCulture, out var parsed) && parsed!.Abbreviation == unit.Abbreviation;
            }
        }

        [TestCaseSource(nameof(GetQuantities))]
        [Parallelizable]
        public void TryParseUnit_OnQuantityListEntry_ReturnsUnitOfThatQuantity(QuantityList.Quantity quantity)
        {
            var expected = quantity.EnumerateUnits().First();

            var parsed = quantity.TryParseUnit(expected.Abbreviation, CultureInfo.InvariantCulture, out var unit);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That(unit, Is.SameAs(expected));
            });
        }
    }
}
