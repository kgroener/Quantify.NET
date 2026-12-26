using NUnit.Framework;
using Quantify.NET.Exceptions;
using Quantify.NET.Parsing;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Collections.Generic;
using System.Globalization;
using static Quantify.NET.Parsing.ParsingOptions;

namespace Quantify.NET.Tests.Parsing
{
    /// <summary>
    /// Tests for the <see cref="ParsingOptions.Mode"/>, <see cref="ParsingOptions.AllowAsciiSubstitution"/> and
    /// <see cref="ParsingOptions.AcceptedDenominators"/> used when parsing units.
    /// </summary>
    public class ParsingOptionsTests
    {
        private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

        private static readonly ParsingOptions NoAscii = Default with { AllowAsciiSubstitution = false };

        private static ParsingOptions Notations(DenominatorNotations notations) => Default with { AcceptedDenominators = notations };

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

        [TestCase(DenominatorNotations.Canonical, true)]
        [TestCase(DenominatorNotations.GroupedDenominator, false)]
        [TestCase(DenominatorNotations.Solidus, false)]
        [TestCase(DenominatorNotations.UngroupedDenominator, false)]
        [TestCase(DenominatorNotations.All, true)]
        public void Notations_Canonical(DenominatorNotations notations, bool expected)
        {
            AssertParses("W·m⁻¹·K⁻¹", notations, expected);
        }

        [TestCase(DenominatorNotations.Canonical, false)]
        [TestCase(DenominatorNotations.GroupedDenominator, true)]
        [TestCase(DenominatorNotations.Solidus, false)]
        [TestCase(DenominatorNotations.UngroupedDenominator, false)]
        [TestCase(DenominatorNotations.All, true)]
        public void Notations_GroupedDenominator(DenominatorNotations notations, bool expected)
        {
            AssertParses("W/(m·K)", notations, expected);
        }

        [TestCase(DenominatorNotations.Canonical, false)]
        [TestCase(DenominatorNotations.GroupedDenominator, false)]
        [TestCase(DenominatorNotations.Solidus, true)]
        [TestCase(DenominatorNotations.UngroupedDenominator, false)]
        [TestCase(DenominatorNotations.All, true)]
        public void Notations_Solidus(DenominatorNotations notations, bool expected)
        {
            AssertParses("W/m/K", notations, expected);
        }

        [TestCase(DenominatorNotations.Canonical, false)]
        [TestCase(DenominatorNotations.GroupedDenominator, false)]
        [TestCase(DenominatorNotations.Solidus, false)]
        [TestCase(DenominatorNotations.UngroupedDenominator, true)]
        [TestCase(DenominatorNotations.All, true)]
        public void Notations_UngroupedDenominator(DenominatorNotations notations, bool expected)
        {
            AssertParses("W/m·K", notations, expected);
        }

        [Test]
        public void Notations_Solidus_ReadsLeftToRight()
        {
            // W/K·m is W·m/K in the solidus notation, but W/(K·m) in the ungrouped denominator notation
            Assert.Multiple(() =>
            {
                Assert.That(ThermalConductivityUnit.TryParse("W/K·m", Culture, Notations(DenominatorNotations.Solidus), out _), Is.False);
                Assert.That(ThermalConductivityUnit.TryParse("W/K·m", Culture, Notations(DenominatorNotations.UngroupedDenominator), out var conductivity), Is.True);
                Assert.That(conductivity, Is.EqualTo(WattPerMeterKelvin));
            });
        }

        [TestCase(DenominatorNotations.GroupedDenominator)]
        [TestCase(DenominatorNotations.Solidus)]
        [TestCase(DenominatorNotations.UngroupedDenominator)]
        public void Notations_SingleTermDenominator_AcceptedBySolidusNotations(DenominatorNotations notations)
        {
            Assert.Multiple(() =>
            {
                Assert.That(AccelerationUnit.TryParse("m/s²", Culture, Notations(notations), out var unit), Is.True);
                Assert.That(unit, Is.EqualTo(AccelerationUnit.SIBaseUnit));
                Assert.That(AccelerationUnit.TryParse("m/s²", Culture, Notations(DenominatorNotations.Canonical), out _), Is.False);
            });
        }

        [TestCase(DenominatorNotations.Canonical)]
        [TestCase(DenominatorNotations.GroupedDenominator)]
        [TestCase(DenominatorNotations.Solidus)]
        [TestCase(DenominatorNotations.UngroupedDenominator)]
        public void Notations_NoDenominator_AlwaysAccepted(DenominatorNotations notations)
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
            var canonical = Notations(DenominatorNotations.Canonical);

            Assert.Multiple(() =>
            {
                Assert.That(Unit.TryParse("W/m/K", Culture, canonical, out _), Is.False);
                Assert.That(Unit.TryParse("W/m/K", Culture, Default, out var unit), Is.True);
                Assert.That(unit, Is.EqualTo(WattPerMeterKelvin));
                Assert.That(Quantity.TryParse("1 W/m/K", Culture, canonical, out _), Is.False);
                Assert.That(((IQuantityWithUnit<double>)Quantity.Parse("1 W·m⁻¹·K⁻¹", Culture, canonical)).Unit, Is.EqualTo(WattPerMeterKelvin));
            });
        }

        // Each case uses a unit text that is not parsed elsewhere, so the first parse is not served from a cache
        [TestCase("kW/cm/K", DenominatorNotations.GroupedDenominator)]
        [TestCase("kW/dm/K", DenominatorNotations.UngroupedDenominator)]
        [TestCase("kW/km/K", DenominatorNotations.Canonical | DenominatorNotations.GroupedDenominator)]
        [TestCase("kW·dm⁻¹·K⁻¹", DenominatorNotations.Solidus | DenominatorNotations.GroupedDenominator | DenominatorNotations.UngroupedDenominator)]
        [TestCase("kW/(cm·K)", DenominatorNotations.Solidus | DenominatorNotations.UngroupedDenominator)]
        [TestCase("kW/cm·K", DenominatorNotations.Solidus | DenominatorNotations.GroupedDenominator)]
        public void Notations_NotAccepted_IsRejectedBeforeAndAfterAcceptedParse(string s, DenominatorNotations notations)
        {
            Assert.Multiple(() =>
            {
                Assert.That(ThermalConductivityUnit.TryParse(s, Culture, Notations(notations), out _), Is.False, "before");
                Assert.That(ThermalConductivityUnit.TryParse(s, Culture, Default, out _), Is.True, "accepted");
                Assert.That(ThermalConductivityUnit.TryParse(s, Culture, Notations(notations), out _), Is.False, "after");
            });
        }

        [TestCase("dm/ms^2")]
        [TestCase("dm.ms^-2")]
        [TestCase("cm/us²")]
        public void AllowAsciiSubstitution_Disabled_IsRejectedBeforeAndAfterAcceptedParse(string s)
        {
            Assert.Multiple(() =>
            {
                Assert.That(AccelerationUnit.TryParse(s, Culture, NoAscii, out _), Is.False, "before");
                Assert.That(AccelerationUnit.TryParse(s, Culture, Default, out _), Is.True, "accepted");
                Assert.That(AccelerationUnit.TryParse(s, Culture, NoAscii, out _), Is.False, "after");
            });
        }

        [Test]
        public void AmbiguousCanonicalUnit_IsResolvedBeforeAndAfterDefaultParse()
        {
            // Mcal·h⁻¹·m⁻¹·°C⁻¹ reads as megacalorie per hour per meter per degree Celsius and as megacalorie per minute per hand per degree Celsius
            const string s = "Mcal·h⁻¹·m⁻¹·°C⁻¹";
            var preferMinute = Default with { AmbiguousUnitResolver = new PreferNameResolver("minute") };

            Assert.Multiple(() =>
            {
                Assert.That(() => ThermalConductivityUnit.Parse(s, Culture, ParsingOptions.Strict), Throws.TypeOf<AmbiguousUnitException>(), "before");
                Assert.That(ThermalConductivityUnit.Parse(s, Culture, Default).Name, Does.Contain("hour").And.Contain("meter"));
                Assert.That(() => ThermalConductivityUnit.Parse(s, Culture, ParsingOptions.Strict), Throws.TypeOf<AmbiguousUnitException>(), "after");
                Assert.That(ThermalConductivityUnit.Parse(s, Culture, preferMinute).Name, Does.Contain("minute").And.Contain("hand"));
            });
        }

        private sealed class PreferNameResolver(string name) : AmbiguousUnitResolver
        {
            public override Preference GetPreferredUnit(string s, IUnit a, IUnit b) =>
                b.Name.Contains(name, StringComparison.Ordinal) ? Preference.StopWith(b) : Preference.For(a ?? b);
        }

        private static void AssertParses(string s, DenominatorNotations notations, bool expected)
        {
            var parsed = ThermalConductivityUnit.TryParse(s, Culture, Notations(notations), out var unit);
            var cachedParse = ThermalConductivityUnit.TryParse(s, Culture, Notations(notations), out var unit2);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.EqualTo(expected), s);
                Assert.That(cachedParse, Is.EqualTo(expected), s);
                if (expected)
                {
                    Assert.That(unit, Is.EqualTo(WattPerMeterKelvin), s);
                    Assert.That(unit2, Is.EqualTo(WattPerMeterKelvin), s);
                }
            });
        }

        private static ParsingOptions SolidusOnly => ParsingOptions.Default with
        {
            AcceptedDenominators = ParsingOptions.DenominatorNotations.Solidus
        };

        private static ParsingOptions GroupedOnly => ParsingOptions.Default with
        {
            AcceptedDenominators = ParsingOptions.DenominatorNotations.GroupedDenominator
        };

        [TestCase("1/s·m")]
        [TestCase("1/s.m")]
        public void LeadingOneSolidusProduct_PreservesVelocityReading(string text)
        {
            Assert.That(VelocityUnit.TryParse(text, Culture, SolidusOnly, out var unit), Is.True);
            Assert.That(unit, Is.EqualTo(VelocityUnit.SIBaseUnit));
        }

        [Test]
        public void LeadingOneSolidusProduct_PreservesMassFlowReading()
        {
            var expected = MassFlowUnit.CreateFrom(MassUnit.SIBaseUnit, TimeUnit.Second);

            Assert.That(MassFlowUnit.TryParse("1/s·kg", Culture, SolidusOnly, out var unit), Is.True);
            Assert.That(unit, Is.EqualTo(expected));
        }

        [Test]
        public void GeneratedCompositeCollision_StrictResolverThrows()
        {
            Assert.Throws<AmbiguousUnitException>(() => EnergyUnit.Parse("hp·h", Culture, ParsingOptions.Strict));
        }

        [Test]
        public void GeneratedCompositeCollision_CustomResolverIsInvoked()
        {
            var resolver = new RecordingResolver();
            var options = ParsingOptions.Default with { AmbiguousUnitResolver = resolver };

            _ = EnergyUnit.Parse("hp·h", Culture, options);

            Assert.That(resolver.Inputs, Is.Not.Empty);
        }

        [Test]
        public void LegacyTryParseFalse_UsesFirstMatch()
        {
            _ = Unit.TryParse("ft", Culture, false, out var legacyUnit);
            _ = Unit.TryParse("ft", Culture, ParsingOptions.FirstMatch, out var firstUnit);
            _ = Quantity.TryParse("1 ft", Culture, false, out var legacyQuantity);
            _ = Quantity.TryParse("1 ft", Culture, ParsingOptions.FirstMatch, out var firstQuantity);

            Assert.Multiple(() =>
            {
                Assert.That(firstUnit, Is.SameAs(LengthUnit.Foot));
                Assert.That(legacyUnit, Is.SameAs(firstUnit));
                Assert.That(((IQuantityWithUnit<double>)firstQuantity).Unit, Is.SameAs(LengthUnit.Foot));
                Assert.That(((IQuantityWithUnit<double>)legacyQuantity).Unit,
                    Is.SameAs(((IQuantityWithUnit<double>)firstQuantity).Unit));
            });
        }

        [Test]
        public void GroupedDenominator_DoesNotEnableUngroupedSolidusNotation()
        {
            Assert.That(ThermalConductivityUnit.TryParse("(W)/m/K", Culture, GroupedOnly, out _), Is.False);
        }

        [Test]
        public void UnambiguousTextCache_DoesNotBypassResolverOnSubsequentCalls()
        {
            var id = Guid.NewGuid().ToString("N");
            var custom = LengthUnit.CreateCustomUnit($"reg{id}", $"regression {id}", 2);
            var text = $"{custom.Abbreviation}·h⁻¹";
            var options = ParsingOptions.Default with { AmbiguousUnitResolver = new RejectingResolver() };

            Assert.Throws<AmbiguousUnitException>(() => VelocityUnit.TryParse(text, Culture, options, out _));
            Assert.Throws<AmbiguousUnitException>(() => VelocityUnit.TryParse(text, Culture, options, out _));
        }

        [Test]
        public void StrictResolver_ExceptionIncludesAllCandidates()
        {
            var options = ParsingOptions.Default with { AmbiguousUnitResolver = AmbiguousUnitResolver.Strict };
            var exception = Assert.Throws<AmbiguousUnitException>(() => Unit.TryParse("cs", Culture, options, out _));

            Assert.Multiple(() =>
            {
                Assert.That(exception!.Candidates, Does.Contain(TimeUnit.Centi.Second));
                Assert.That(exception.Candidates, Does.Contain(HalfLifeUnit.Centi.Second));
                Assert.That(exception.Candidates, Does.Contain(VolumeUnit.Cup.Standard()));
            });
        }

        [Test]
        public void RejectingFirstCandidate_UnitExceptionIncludesCandidate()
        {
            var options = ParsingOptions.Default with { AmbiguousUnitResolver = new RejectingResolver() };

            var exception = Assert.Throws<AmbiguousUnitException>(() => Unit.TryParse("kg", Culture, options, out _));

            Assert.That(exception!.Candidates, Does.Contain(MassUnit.SIBaseUnit));
        }

        [Test]
        public void RejectingFirstCandidate_QuantityThrowsAmbiguousUnitException()
        {
            var options = ParsingOptions.Default with { AmbiguousUnitResolver = new RejectingResolver() };

            Assert.Multiple(() =>
            {
                Assert.Throws<AmbiguousUnitException>(() => Quantity.TryParse("1 kg", Culture, options, out _));
                Assert.Throws<AmbiguousUnitException>(() => Quantity.Parse("1 kg", Culture, options));
            });
        }

        [Test]
        public void QuantityResolver_ReceivesUnitText()
        {
            var resolver = new RecordingResolver();
            var options = ParsingOptions.Default with { AmbiguousUnitResolver = resolver };

            _ = Quantity.Parse("1 cs", Culture, options);

            Assert.That(resolver.Inputs, Is.Not.Empty);
            foreach (var input in resolver.Inputs)
            {
                Assert.That(input, Is.EqualTo("cs"));
            }
        }

        [TestCase("J")]
        [TestCase("s")]
        [TestCase("kg·m·s⁻²")]
        public void PreferMetricEquallyMetric_MatchesFirstMatch(string text)
        {
            var expected = Unit.Parse(text, Culture, ParsingOptions.FirstMatch);
            var actual = Unit.Parse(text, Culture, ParsingOptions.PreferMetric);

            Assert.That(actual, Is.SameAs(expected));
        }

        private sealed class RejectingResolver : AmbiguousUnitResolver
        {
            public override Preference GetPreferredUnit(string s, IUnit? a, IUnit b) => Preference.None;
        }

        private sealed class RecordingResolver : AmbiguousUnitResolver
        {
            public List<string> Inputs { get; } = [];

            public override Preference GetPreferredUnit(string s, IUnit? a, IUnit b)
            {
                Inputs.Add(s);
                return Preference.For(a ?? b);
            }
        }
    }
}
