using System;
using System.Globalization;
using NUnit.Framework;
using Quantify.NET.Parsing;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using static Quantify.NET.Parsing.ParsingOptions;

namespace Quantify.NET.Tests.Parsing
{
    /// <summary>
    /// Tests for the <see cref="ParsingOptions.Mode"/>, <see cref="ParsingOptions.AllowAsciiSubstitution"/> and
    /// <see cref="ParsingOptions.Notations"/> used when parsing units.
    /// </summary>
    public class ParsingOptionsTests
    {
        private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

        private static readonly ParsingOptions NoAscii = Default with { AllowAsciiSubstitution = false };

        private static ParsingOptions Notations(AcceptedNotations notations) => Default with { Notations = notations };

        private static ThermalConductivityUnit WattPerMeterKelvin => ThermalConductivityUnit.SIBaseUnit;

        [TestCase(ParseMode.ByAbbreviation, "m", true)]
        [TestCase(ParseMode.ByAbbreviation, "meter", false)]
        [TestCase(ParseMode.ByName, "m", false)]
        [TestCase(ParseMode.ByName, "meter", true)]
        [TestCase(ParseMode.ByAbbreviationOrName, "m", true)]
        [TestCase(ParseMode.ByAbbreviationOrName, "meter", true)]
        public void Mode_SimpleUnit(ParseMode mode, string s, bool expected)
        {
            var parsed = LengthUnit.TryParse(s, Culture, Default with { Mode = mode }, out var unit);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.EqualTo(expected));
                if (expected)
                {
                    Assert.That(unit, Is.SameAs(LengthUnit.Meter));
                }
            });
        }

        [TestCase(ParseMode.ByAbbreviation, true)]
        [TestCase(ParseMode.ByName, false)]
        public void Mode_CompositeUnit_IsParsedByAbbreviation(ParseMode mode, bool expected)
        {
            var options = Default with { Mode = mode };

            Assert.Multiple(() =>
            {
                Assert.That(ThermalConductivityUnit.TryParse("W·m⁻¹·K⁻¹", Culture, options, out _), Is.EqualTo(expected));
                Assert.That(ThermalConductivityUnit.TryParse("W/(m·K)", Culture, options, out _), Is.EqualTo(expected));
                Assert.That(AccelerationUnit.TryParse("m/s^2", Culture, options, out _), Is.EqualTo(expected));
            });
        }

        [Test]
        public void Mode_AnyQuantity_IsApplied()
        {
            var byAbbreviation = Default with { Mode = ParseMode.ByAbbreviation };

            Assert.Multiple(() =>
            {
                Assert.That(Unit.TryParse("meter", Culture, byAbbreviation, out _), Is.False);
                Assert.That(Unit.TryParse("meter", Culture, Default, out var unit), Is.True);
                Assert.That(unit, Is.SameAs(LengthUnit.Meter));
                Assert.That(Quantity.TryParse("2 meter", Culture, byAbbreviation, out _), Is.False);
                Assert.That(((IQuantityWithUnit<double>)Quantity.Parse("2 m", Culture, byAbbreviation)).Unit.Abbreviation, Is.EqualTo("m"));
                Assert.Throws<ArgumentException>(() => Unit.Parse("m", Culture, Default with { Mode = ParseMode.ByName }));
            });
        }

        [TestCase("m/s^2")]
        [TestCase("m.s^-2")]
        [TestCase("m*s-2")]
        [TestCase("m/s2")]
        public void AllowAsciiSubstitution_Disabled_RejectsAsciiNotations(string s)
        {
            Assert.Multiple(() =>
            {
                Assert.That(AccelerationUnit.TryParse(s, Culture, Default, out var unit), Is.True);
                Assert.That(unit, Is.EqualTo(AccelerationUnit.SIBaseUnit));
                Assert.That(AccelerationUnit.TryParse(s, Culture, NoAscii, out _), Is.False);
            });
        }

        [TestCase("m·s⁻²")]
        [TestCase("m/s²")]
        public void AllowAsciiSubstitution_Disabled_AcceptsUnicodeNotations(string s)
        {
            Assert.Multiple(() =>
            {
                Assert.That(AccelerationUnit.TryParse(s, Culture, NoAscii, out var unit), Is.True);
                Assert.That(unit, Is.EqualTo(AccelerationUnit.SIBaseUnit));
            });
        }

        [Test]
        public void AllowAsciiSubstitution_Disabled_RejectsAsciiMicroAndSeparators()
        {
            var micrometer = LengthUnit.Meter.GetPrefixedUnit(MetricUnitPrefix.Micro);

            Assert.Multiple(() =>
            {
                Assert.That(LengthUnit.TryParse("um", Culture, NoAscii, out _), Is.False);
                Assert.That(LengthUnit.TryParse("µm", Culture, NoAscii, out var unit), Is.True);
                Assert.That(unit, Is.SameAs(micrometer));
                Assert.That(LengthUnit.TryParse("um", Culture, Default, out unit), Is.True);
                Assert.That(unit, Is.SameAs(micrometer));
                Assert.That(ThermalConductivityUnit.TryParse("W/m.K", Culture, NoAscii, out _), Is.False);
                Assert.That(ThermalConductivityUnit.TryParse("W/m·K", Culture, NoAscii, out _), Is.True);
            });
        }

        [TestCase(AcceptedNotations.Canonical, true)]
        [TestCase(AcceptedNotations.GroupedDenominator, false)]
        [TestCase(AcceptedNotations.Solidus, false)]
        [TestCase(AcceptedNotations.UngroupedDenominator, false)]
        [TestCase(AcceptedNotations.All, true)]
        public void Notations_Canonical(AcceptedNotations notations, bool expected)
        {
            AssertParses("W·m⁻¹·K⁻¹", notations, expected);
        }

        [TestCase(AcceptedNotations.Canonical, false)]
        [TestCase(AcceptedNotations.GroupedDenominator, true)]
        [TestCase(AcceptedNotations.Solidus, false)]
        [TestCase(AcceptedNotations.UngroupedDenominator, false)]
        [TestCase(AcceptedNotations.All, true)]
        public void Notations_GroupedDenominator(AcceptedNotations notations, bool expected)
        {
            AssertParses("W/(m·K)", notations, expected);
        }

        [TestCase(AcceptedNotations.Canonical, false)]
        [TestCase(AcceptedNotations.GroupedDenominator, false)]
        [TestCase(AcceptedNotations.Solidus, true)]
        [TestCase(AcceptedNotations.UngroupedDenominator, false)]
        [TestCase(AcceptedNotations.All, true)]
        public void Notations_Solidus(AcceptedNotations notations, bool expected)
        {
            AssertParses("W/m/K", notations, expected);
        }

        [TestCase(AcceptedNotations.Canonical, false)]
        [TestCase(AcceptedNotations.GroupedDenominator, false)]
        [TestCase(AcceptedNotations.Solidus, false)]
        [TestCase(AcceptedNotations.UngroupedDenominator, true)]
        [TestCase(AcceptedNotations.All, true)]
        public void Notations_UngroupedDenominator(AcceptedNotations notations, bool expected)
        {
            AssertParses("W/m·K", notations, expected);
        }

        [Test]
        public void Notations_Solidus_ReadsLeftToRight()
        {
            // W/K·m is W·m/K in the solidus notation, but W/(K·m) in the ungrouped denominator notation
            Assert.Multiple(() =>
            {
                Assert.That(ThermalConductivityUnit.TryParse("W/K·m", Culture, Notations(AcceptedNotations.Solidus), out _), Is.False);
                Assert.That(ThermalConductivityUnit.TryParse("W/K·m", Culture, Notations(AcceptedNotations.UngroupedDenominator), out var conductivity), Is.True);
                Assert.That(conductivity, Is.EqualTo(WattPerMeterKelvin));
            });
        }

        [TestCase(AcceptedNotations.GroupedDenominator)]
        [TestCase(AcceptedNotations.Solidus)]
        [TestCase(AcceptedNotations.UngroupedDenominator)]
        public void Notations_SingleTermDenominator_AcceptedBySolidusNotations(AcceptedNotations notations)
        {
            Assert.Multiple(() =>
            {
                Assert.That(AccelerationUnit.TryParse("m/s²", Culture, Notations(notations), out var unit), Is.True);
                Assert.That(unit, Is.EqualTo(AccelerationUnit.SIBaseUnit));
                Assert.That(AccelerationUnit.TryParse("m/s²", Culture, Notations(AcceptedNotations.Canonical), out _), Is.False);
            });
        }

        [TestCase(AcceptedNotations.Canonical)]
        [TestCase(AcceptedNotations.GroupedDenominator)]
        [TestCase(AcceptedNotations.Solidus)]
        [TestCase(AcceptedNotations.UngroupedDenominator)]
        public void Notations_NoDenominator_AlwaysAccepted(AcceptedNotations notations)
        {
            var kilowattHour = EnergyUnit.CreateFrom(PowerUnit.Watt.GetPrefixedUnit(MetricUnitPrefix.Kilo), TimeUnit.Hour);

            Assert.Multiple(() =>
            {
                Assert.That(EnergyUnit.TryParse("kW·h", Culture, Notations(notations), out var unit), Is.True);
                Assert.That(unit, Is.EqualTo(kilowattHour));
                Assert.That(LengthUnit.TryParse("m", Culture, Notations(notations), out _), Is.True);
            });
        }

        [Test]
        public void Notations_AnyQuantity_IsApplied()
        {
            var canonical = Notations(AcceptedNotations.Canonical);

            Assert.Multiple(() =>
            {
                Assert.That(Unit.TryParse("W/m/K", Culture, canonical, out _), Is.False);
                Assert.That(Unit.TryParse("W/m/K", Culture, Default, out var unit), Is.True);
                Assert.That(unit, Is.EqualTo(WattPerMeterKelvin));
                Assert.That(Quantity.TryParse("1 W/m/K", Culture, canonical, out _), Is.False);
                Assert.That(((IQuantityWithUnit<double>)Quantity.Parse("1 W·m⁻¹·K⁻¹", Culture, canonical)).Unit, Is.EqualTo(WattPerMeterKelvin));
            });
        }

        private static void AssertParses(string s, AcceptedNotations notations, bool expected)
        {
            var parsed = ThermalConductivityUnit.TryParse(s, Culture, Notations(notations), out var unit);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.EqualTo(expected), s);
                if (expected)
                {
                    Assert.That(unit, Is.EqualTo(WattPerMeterKelvin), s);
                }
            });
        }
    }
}
