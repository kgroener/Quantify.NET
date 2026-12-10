using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace Quantify.NET.Tests.Quantities
{
    /// <summary>
    /// Tests for the <see cref="Quantity"/> utility class, which parses quantities of any known quantity type.
    /// </summary>
    public class QuantityTryParseTests
    {
        [TestCase("2 kg", typeof(Mass<double>), 2d, "kg")]
        [TestCase("4 Hz", typeof(Frequency<double>), 4d, "Hz")]
        [TestCase("-7.25 km", typeof(Length<double>), -7.25d, "km")]
        [TestCase("1e3 W", typeof(Power<double>), 1000d, "W")]
        [TestCase("3 m/s", typeof(Velocity<double>), 3d, "m·s⁻¹")]
        [TestCase("0.5 m²", typeof(Area<double>), 0.5d, "m²")]
        public void TryParse_UniqueUnit_ReturnsQuantityOfOwningType(string input, Type expectedType, double expectedValue, string expectedUnit)
        {
            var parsed = Quantity.TryParse(input, CultureInfo.InvariantCulture, out var quantity);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That((object?)quantity, Is.TypeOf(expectedType));
                Assert.That(quantity?.Value, Is.EqualTo(expectedValue));
                Assert.That(quantity?.Unit, Is.EqualTo(expectedUnit));
            });
        }

        [Test]
        public void TryParseGeneric_Float_ReturnsQuantityWithFloatValue()
        {
            var parsed = Quantity.TryParse<float>("2.5 kg", CultureInfo.InvariantCulture, out var quantity);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That((object?)quantity, Is.TypeOf<Mass<float>>());
                Assert.That(quantity?.Value, Is.EqualTo(2.5f));
                Assert.That(quantity?.Unit, Is.EqualTo("kg"));
            });
        }

        [Test]
        public void TryParseGeneric_Half_ReturnsQuantityWithHalfValue()
        {
            var parsed = Quantity.TryParse<Half>("4 Hz", CultureInfo.InvariantCulture, out var quantity);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That((object?)quantity, Is.TypeOf<Frequency<Half>>());
                Assert.That(quantity?.Value, Is.EqualTo((Half)4));
            });
        }

        [Test]
        public void TryParse_NonGenericOverload_MatchesDoubleOverload()
        {
            var nonGenericParsed = Quantity.TryParse("12.5 lb", CultureInfo.InvariantCulture, out var nonGeneric);
            var genericParsed = Quantity.TryParse<double>("12.5 lb", CultureInfo.InvariantCulture, out var generic);

            Assert.Multiple(() =>
            {
                Assert.That(nonGenericParsed, Is.True);
                Assert.That(genericParsed, Is.True);
                Assert.That((object?)nonGeneric, Is.TypeOf<Mass<double>>());
                Assert.That((object?)nonGeneric, Is.EqualTo((object?)generic));
            });
        }

        [TestCase("nl-NL", "1,5 kg")]
        [TestCase("de-DE", "1,5 kg")]
        [TestCase("en-US", "1.5 kg")]
        public void TryParse_Provider_IsUsedForNumberFormat(string culture, string input)
        {
            var parsed = Quantity.TryParse(input, CultureInfo.GetCultureInfo(culture), out var quantity);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That((object?)quantity, Is.TypeOf<Mass<double>>());
                Assert.That(quantity?.Value, Is.EqualTo(1.5d));
            });
        }

        [Test]
        public void TryParse_NullProvider_ParsesQuantity()
        {
            using var _ = new CultureScope(CultureInfo.InvariantCulture);

            var parsed = Quantity.TryParse("2 kg", null, out var quantity);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That((object?)quantity, Is.TypeOf<Mass<double>>());
                Assert.That(quantity?.Value, Is.EqualTo(2d));
            });
        }

        [TestCase("")]
        [TestCase(" ")]
        [TestCase("5")]
        [TestCase("kg")]
        [TestCase("kg 5")]
        [TestCase("abc kg")]
        [TestCase("5 xyz")]
        public void TryParse_InvalidInput_ReturnsFalseAndNullQuantity(string input)
        {
            var parsed = Quantity.TryParse(input, CultureInfo.InvariantCulture, out var quantity);
            var parsedFloat = Quantity.TryParse<float>(input, CultureInfo.InvariantCulture, out var floatQuantity);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.False);
                Assert.That((object?)quantity, Is.Null);
                Assert.That(parsedFloat, Is.False);
                Assert.That((object?)floatQuantity, Is.Null);
            });
        }

        [TestCase("3 J", typeof(Energy<double>))]
        [TestCase("4 N", typeof(Force<double>))]
        [TestCase("100 °C", typeof(Temperature<double>))]
        [TestCase("1 s", typeof(Time<double>))]
        public void TryParse_UnitSharedByMultipleQuantities_ReturnsQuantityOfMostCommonUsedType(string input, Type expectedType)
        {
            var matches = new List<object>();
            foreach (var entry in QuantityList.GetQuantities())
            {
                if (entry.TryParse<double>(input, CultureInfo.InvariantCulture, out var match))
                {
                    matches.Add(match!);
                }
            }

            var parsed = Quantity.TryParse(input, CultureInfo.InvariantCulture, out var quantity);

            Assert.Multiple(() =>
            {
                Assert.That(matches, Has.Count.GreaterThan(1), "Test input is expected to be ambiguous between quantities.");
                Assert.That(parsed, Is.True);
                Assert.That((object?)quantity, Is.TypeOf(expectedType));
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
        public void TryParse_ValueWithFirstUnitOfAnyQuantity_ParsesValueAndUnit(QuantityList.Quantity entry)
        {
            var unit = entry.EnumerateUnits().First();

            var parsed = Quantity.TryParse($"1.5 {unit.Abbreviation}", CultureInfo.InvariantCulture, out var quantity);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That(quantity?.Value, Is.EqualTo(1.5d));
                Assert.That(quantity?.Unit, Is.EqualTo(unit.Abbreviation));
            });
        }

        [TestCaseSource(nameof(GetQuantities))]
        [Parallelizable]
        public void TryParse_OnQuantityListEntry_ReturnsQuantityOfThatType(QuantityList.Quantity entry)
        {
            var unit = entry.EnumerateUnits().First();
            var expected = entry.Create(1.5d, unit);

            var parsed = entry.TryParse<double>($"1.5 {unit.Abbreviation}", CultureInfo.InvariantCulture, out var quantity);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That((object?)quantity, Is.TypeOf(expected.GetType()));
                Assert.That((object?)quantity, Is.EqualTo((object?)expected));
            });
        }

        private sealed class CultureScope : IDisposable
        {
            private readonly CultureInfo _previous;

            public CultureScope(CultureInfo culture)
            {
                _previous = CultureInfo.CurrentCulture;
                CultureInfo.CurrentCulture = culture;
            }

            public void Dispose()
            {
                CultureInfo.CurrentCulture = _previous;
            }
        }
    }
}
