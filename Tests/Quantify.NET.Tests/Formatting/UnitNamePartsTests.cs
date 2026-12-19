using NUnit.Framework;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;

namespace Quantify.NET.Tests.Formatting
{
    public class UnitNamePartsTests
    {
        private const int UnitsPerQuantity = 400;

        /// <summary>
        /// A localizer without overrides, rendering the English names from the name structure.
        /// </summary>
        private sealed class StructuralEnglishLocalizer : UnitNameLocalizer
        {
        }

        /// <summary>
        /// A small Dutch localizer, exercising all hooks of <see cref="UnitNameLocalizer"/>.
        /// </summary>
        private sealed class DutchLocalizer : UnitNameLocalizer
        {
            private static readonly Dictionary<string, string> Names = new()
            {
                ["LengthUnit.Meter"] = "meter",
                ["TimeUnit.Second"] = "seconde",
                ["TimeUnit.Hour"] = "uur",
                ["InformationUnit.Byte"] = "byte",
            };

            protected override bool TryGetDeclaredName(string key, [NotNullWhen(true)] out string name)
            {
                return Names.TryGetValue(key, out name);
            }

            protected override string GetPrefixName(string prefix)
            {
                return prefix == "micro" ? "micro-" : prefix;
            }

            protected override string PerWord => "per";

            protected override string GetPowerSuffix(uint power)
            {
                return power == 2 ? "kwadraat" : $"tot de macht {power}";
            }

            protected override string GetPowerPrefix(uint power)
            {
                return power == 3 ? "kubieke" : null;
            }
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
        public void NameParts_RenderedInEnglish_MatchName(QuantityList.Quantity quantity)
        {
            var localizer = new StructuralEnglishLocalizer();
            var mismatches = quantity.EnumerateUnits()
                .Take(UnitsPerQuantity)
                .Select(u => (Unit: u, Structural: localizer.GetName(u)))
                .Where(r => r.Structural != r.Unit.Name)
                .Select(r => $"{r.Unit.Abbreviation}: '{r.Unit.Name}' != '{r.Structural}'")
                .ToList();

            Assert.That(mismatches, Is.Empty);
        }

        [TestCaseSource(nameof(GetQuantities))]
        [Parallelizable]
        public void NameParts_OfCompositeUnits_AreConsistentWithUnit(QuantityList.Quantity quantity)
        {
            var errors = new List<string>();
            foreach (var unit in quantity.EnumerateUnits().Take(UnitsPerQuantity))
            {
                if (unit.NameParts is not CompositeUnitName composite)
                {
                    continue;
                }

                // The 'other' dimension is excluded, as it does not distinguish e.g. angles from solid angles
                var expected = Dimensions(unit.Metadata.Dimensions);
                var actual = new int[expected.Length];
                var factor = 1d;
                foreach (var term in composite.Terms)
                {
                    var termDimensions = Dimensions(term.Unit.Metadata.Dimensions);
                    for (var i = 0; i < actual.Length; i++)
                    {
                        actual[i] += termDimensions[i] * term.Power;
                    }

                    factor *= Math.Pow((double)term.Unit.FactorToBase, term.Power);
                }

                if (!expected.SequenceEqual(actual))
                {
                    errors.Add($"{unit.Abbreviation} ({unit.Name}): dimensions [{string.Join(", ", actual)}] != [{string.Join(", ", expected)}]");
                }

                var unitFactor = (double)unit.FactorToBase;
                if (unitFactor != 0 && double.IsFinite(factor) && Math.Abs(factor - unitFactor) > Math.Abs(unitFactor) * 1e-9)
                {
                    errors.Add($"{unit.Abbreviation} ({unit.Name}): factor {factor} != {unitFactor}");
                }
            }

            Assert.That(errors, Is.Empty);

            static int[] Dimensions(Dimensions d) => [d.Time, d.Length, d.Mass, d.ElectricCurrent, d.Temperature, d.AmountOfSubstance, d.LuminousIntensity];
        }

        [Test]
        public void NameParts_OfDeclaredUnits_HaveStableKeys()
        {
            Assert.Multiple(() =>
            {
                AssertKey(LengthUnit.Meter, "LengthUnit.Meter", "meter");
                AssertKey(VolumeUnit.Imperial.Gallon, "VolumeUnit.Imperial.Gallon", "gallon");
                AssertKey(VelocityUnit.MilesPerHour, "VelocityUnit.MilesPerHour", "miles per hour");
                AssertKey(LuminousFluxUnit.Lumen, "LuminousFluxUnit.Lumen", "lumen");

                // Named aliases have their own key, unnamed aliases share the parts of the aliased unit
                AssertKey(EnergyUnit.Parse("B", CultureInfo.InvariantCulture), "EnergyUnit.Foe@B", "bethe");
                Assert.That(AngleUnit.Parse("deg", CultureInfo.InvariantCulture).NameParts, Is.SameAs(AngleUnit.Degree.NameParts));
            });

            static void AssertKey(IUnit unit, string key, string name)
            {
                Assert.That(unit.NameParts, Is.TypeOf<SimpleUnitName>(), unit.Abbreviation);
                var parts = (SimpleUnitName)unit.NameParts;
                Assert.That(parts.Key, Is.EqualTo(key));
                Assert.That(parts.Name, Is.EqualTo(name));
            }
        }

        [Test]
        public void NameParts_OfCustomUnit_HasNoKey()
        {
            var unit = MassUnit.CreateCustomUnit($"loc-{Guid.NewGuid():N}", "localization test unit", 3);

            Assert.That(unit.NameParts, Is.TypeOf<SimpleUnitName>());
            Assert.Multiple(() =>
            {
                Assert.That(((SimpleUnitName)unit.NameParts).Key, Is.Null);
                Assert.That(((SimpleUnitName)unit.NameParts).Name, Is.EqualTo("localization test unit"));
            });
        }

        [Test]
        public void NameParts_OfPrefixedUnits_ReferToSourceUnit()
        {
            var kilometer = LengthUnit.Meter.GetPrefixedUnit(MetricUnitPrefix.Kilo);
            var kibibyte = InformationUnit.Kibi.Byte;

            Assert.That(kilometer.NameParts, Is.TypeOf<PrefixedUnitName>());
            Assert.That(kibibyte.NameParts, Is.TypeOf<PrefixedUnitName>());
            Assert.Multiple(() =>
            {
                Assert.That(((PrefixedUnitName)kilometer.NameParts).Prefix, Is.EqualTo("kilo"));
                Assert.That(((PrefixedUnitName)kilometer.NameParts).Unit, Is.SameAs(LengthUnit.Meter));
                Assert.That(((PrefixedUnitName)kibibyte.NameParts).Prefix, Is.EqualTo("kibi"));
                Assert.That(((PrefixedUnitName)kibibyte.NameParts).Unit, Is.SameAs(InformationUnit.Byte));
            });
        }

        [Test]
        public void NameParts_OfCompositeUnits_DescribeTerms()
        {
            var acceleration = (CompositeUnitName)AccelerationUnit.Meter.Per.Second.Squared.NameParts;
            var frequency = (CompositeUnitName)FrequencyUnit.CreateFrom(TimeUnit.Second).NameParts;
            var volume = (CompositeUnitName)VolumeUnit.CreateFrom(LengthUnit.Meter).NameParts;

            Assert.Multiple(() =>
            {
                Assert.That(acceleration.Terms.Select(t => (t.Unit, t.Power, t.StartsDenominatorGroup, t.PowerStyle)), Is.EqualTo(
                [
                    ((IUnit)LengthUnit.Meter, 1, false, UnitNamePowerStyle.Suffix),
                    (TimeUnit.Second, -2, true, UnitNamePowerStyle.Suffix),
                ]));
                Assert.That(frequency.Terms.Select(t => (t.Unit, t.Power, t.StartsDenominatorGroup)), Is.EqualTo([((IUnit)TimeUnit.Second, -1, true)]));
                Assert.That(volume.Terms.Select(t => (t.Unit, t.Power, t.PowerStyle)), Is.EqualTo([((IUnit)LengthUnit.Meter, 3, UnitNamePowerStyle.Prefix)]));
            });
        }

        [Test]
        public void NameParts_OfUnitsAtConditions_ReferToUnitWithoutConditions()
        {
            var normalLiter = VolumeUnit.Liter.Normal();
            var normalMilliliter = normalLiter.GetPrefixedUnit(MetricUnitPrefix.Milli);
            var standardCubicMeter = VolumeUnit<StandardConditions>.SIBaseUnit;

            Assert.That(normalLiter.NameParts, Is.TypeOf<ConditionsUnitName>());
            Assert.That(normalMilliliter.NameParts, Is.TypeOf<ConditionsUnitName>());
            Assert.That(standardCubicMeter.NameParts, Is.TypeOf<ConditionsUnitName>());
            Assert.Multiple(() =>
            {
                Assert.That(((ConditionsUnitName)normalLiter.NameParts).Conditions, Is.EqualTo("normal"));
                Assert.That(((ConditionsUnitName)normalLiter.NameParts).Unit, Is.SameAs(VolumeUnit.Liter));
                Assert.That(((ConditionsUnitName)normalMilliliter.NameParts).Unit, Is.SameAs(VolumeUnit.Liter.GetPrefixedUnit(MetricUnitPrefix.Milli)));
                Assert.That(normalMilliliter.Name, Is.EqualTo("normal milliliter"));
                Assert.That(((ConditionsUnitName)standardCubicMeter.NameParts).Conditions, Is.EqualTo("standard"));
                Assert.That(((ConditionsUnitName)standardCubicMeter.NameParts).Unit, Is.SameAs(VolumeUnit.SIBaseUnit));

                // The volume flow is named after the volume at conditions, regardless of how it was created
                Assert.That(VolumeFlowUnit<NormalConditions>.CreateFrom(VolumeUnit.Liter, TimeUnit.Minute).Name, Is.EqualTo("normal liter per minute"));

                AssertKey(NormalVolumeFlowUnits.SCCM, "NormalVolumeFlowUnits.SCCM", "standard cubic centimeter per minute");
                AssertKey(NormalVolumeFlowUnits.SLPM, "NormalVolumeFlowUnits.SLPM", "standard liter per minute");
                Assert.That(NormalVolumeFlowUnits.SLM.NameParts, Is.SameAs(NormalVolumeFlowUnits.SLPM.NameParts));
            });

            static void AssertKey(IUnit unit, string key, string name)
            {
                Assert.That(unit.NameParts, Is.TypeOf<SimpleUnitName>(), unit.Abbreviation);
                var parts = (SimpleUnitName)unit.NameParts;
                Assert.That(parts.Key, Is.EqualTo(key));
                Assert.That(parts.Name, Is.EqualTo(name));
            }
        }

        [Test]
        public void UnitNameLocalizer_LocalizesDeclaredPrefixedAndCompositeUnits()
        {
            var localizer = new DutchLocalizer();
            var provider = new UnitFormatInfo(CultureInfo.GetCultureInfo("nl-NL"), localizer);

            Assert.Multiple(() =>
            {
                Assert.That(TimeUnit.Hour.ToString("n", provider), Is.EqualTo("uur"));
                Assert.That(LengthUnit.Meter.GetPrefixedUnit(MetricUnitPrefix.Micro).ToString("n", provider), Is.EqualTo("micro-meter"));
                Assert.That(InformationUnit.Kibi.Byte.ToString("n", provider), Is.EqualTo("kibibyte"));
                Assert.That(AccelerationUnit.Meter.Per.Second.Squared.ToString("n", provider), Is.EqualTo("meter per seconde kwadraat"));
                Assert.That(VelocityUnit.CreateFrom(LengthUnit.Meter.GetPrefixedUnit(MetricUnitPrefix.Kilo), TimeUnit.Hour).ToString("n", provider), Is.EqualTo("kilometer per uur"));
                Assert.That(VolumeFlowUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Second).ToString("n", provider), Is.EqualTo("kubieke meter per seconde"));
                Assert.That(FrequencyUnit.CreateFrom(TimeUnit.Hour).ToString("n", provider), Is.EqualTo("per uur"));

                // Units without a translation fall back to their English name
                Assert.That(LengthUnit.Foot.ToString("n", provider), Is.EqualTo("foot"));
            });
        }
    }
}
