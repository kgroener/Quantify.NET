using NUnit.Framework;
using Quantify.NET.Exceptions;
using Quantify.NET.Parsing;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using System.Globalization;

namespace Quantify.NET.Tests.Quantities
{
    // Normal conditions: 0 °C, 1 atm; standard conditions: 20 °C, 1 atm (DIN 1343 / ISO 2533 style reference conditions).
    // V = Q*t, Q = V/t, t = V/Q; ideal gas law at equal pressure: Vₛ/Vₙ = Tₛ/Tₙ = 293.15/273.15.
    public class NormalStandardVolumeTests
    {
        private const double StandardPerNormal = 293.15 / 273.15;

        // ParsingOptions.Strict does not accept the ASCII postfix, so cs would not be the standard cup
        private static readonly ParsingOptions StrictWithAsciiSubstitution = ParsingOptions.Default with { AmbiguousUnitResolver = AmbiguousUnitResolver.Strict };

        [Test]
        public void VolumeUnit_AtConditions_HasConditionPostFix()
        {
            Assert.Multiple(() =>
            {
                Assert.That(VolumeUnit<NormalConditions>.SIBaseUnit.Abbreviation, Is.EqualTo("m³ₙ"));
                Assert.That(VolumeUnit<StandardConditions>.SIBaseUnit.Abbreviation, Is.EqualTo("m³ₛ"));
                Assert.That(VolumeUnit.Liter.Normal().Abbreviation, Is.EqualTo("lₙ"));
                Assert.That(VolumeUnit.Liter.Normal().Name, Is.EqualTo("normal liter"));
                Assert.That(VolumeUnit.Liter.Standard().Abbreviation, Is.EqualTo("lₛ"));
                Assert.That(VolumeUnit.Liter.Standard().Name, Is.EqualTo("standard liter"));
                Assert.That(VolumeFlowUnit<NormalConditions>.SIBaseUnit.Abbreviation, Is.EqualTo("m³ₙ·s⁻¹"));
                Assert.That(VolumeFlowUnit<StandardConditions>.BaseUnit.Abbreviation, Is.EqualTo("lₛ·s⁻¹"));
            });
        }

        [Test]
        public void VolumeUnit_AtConditions_IsCached()
        {
            Assert.Multiple(() =>
            {
                Assert.That(VolumeUnit.Liter.Normal(), Is.SameAs(VolumeUnit.Liter.AtConditions<NormalConditions>()));
                Assert.That(VolumeUnit.SIBaseUnit.Normal(), Is.SameAs(VolumeUnit<NormalConditions>.SIBaseUnit));
                Assert.That(VolumeFlowUnit.SIBaseUnit.Standard(), Is.SameAs(VolumeFlowUnit<StandardConditions>.SIBaseUnit));
            });
        }

        [Test]
        public void PrefixedVolumeUnit_AtConditions_IsPrefixedUnitAtConditions()
        {
            var milliliter = VolumeUnit.Liter.GetPrefixedUnit(MetricUnitPrefix.Milli);

            var unit = milliliter.Normal();

            Assert.Multiple(() =>
            {
                Assert.That(unit, Is.SameAs(VolumeUnit.Liter.Normal().GetPrefixedUnit(MetricUnitPrefix.Milli)));
                Assert.That(unit.Abbreviation, Is.EqualTo("mlₙ"));
                Assert.That(unit.BaseForm, Is.SameAs(milliliter));
            });
        }

        [TestCase("m³ₙ", "m³ₙ")]
        [TestCase("m^3ₙ", "m³ₙ")]
        [TestCase("cm^3ₙ", "cm³ₙ")]
        [TestCase("lₙ", "lₙ")]
        [TestCase("mlₙ", "mlₙ")]
        [TestCase("m³n", "m³ₙ")]
        [TestCase("m^3n", "m³ₙ")]
        [TestCase("ln", "lₙ")]
        [TestCase("mln", "mlₙ")]
        public void NormalVolumeUnit_Parse_ReturnsUnit(string s, string expectedAbbreviation)
        {
            var unit = VolumeUnit<NormalConditions>.Parse(s, CultureInfo.InvariantCulture);

            Assert.That(unit.Abbreviation, Is.EqualTo(expectedAbbreviation));
        }

        [TestCase("m³ₛ", "m³ₛ")]
        [TestCase("m^3s", "m³ₛ")]
        [TestCase("ls", "lₛ")]
        [TestCase("cs", "cₛ")]
        public void StandardVolumeUnit_Parse_ReturnsUnit(string s, string expectedAbbreviation)
        {
            var unit = VolumeUnit<StandardConditions>.Parse(s, CultureInfo.InvariantCulture);

            Assert.That(unit.Abbreviation, Is.EqualTo(expectedAbbreviation));
        }

        [TestCase("m³")]
        [TestCase("l")]
        [TestCase("m³ₛ")]
        [TestCase("m³s")]
        [TestCase("liter")]
        [TestCase("l n")]
        public void NormalVolumeUnit_TryParseWithoutNormalPostFix_Fails(string s)
        {
            Assert.That(VolumeUnit<NormalConditions>.TryParse(s, CultureInfo.InvariantCulture, out _), Is.False);
        }

        // The ASCII postfix is only accepted after an abbreviation, so a plural name is not a unit at standard conditions
        [TestCase("liters")]
        [TestCase("cups")]
        public void StandardVolumeUnit_TryParsePluralName_Fails(string s)
        {
            Assert.That(VolumeUnit<StandardConditions>.TryParse(s, CultureInfo.InvariantCulture, out _), Is.False);
        }

        [TestCase("m³ₛ/h")]
        [TestCase("m^3s/h")]
        [TestCase("m³s·h⁻¹")]
        public void StandardVolumeFlowUnit_Parse_AcceptsSubscriptAndAsciiPostFix(string s)
        {
            var unit = VolumeFlowUnit<StandardConditions>.Parse(s, CultureInfo.InvariantCulture);

            Assert.That(unit, Is.SameAs(VolumeFlowUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Hour).Standard()));
        }

        [TestCase("a", "m^3n.h^-1")]
        [TestCase("f", "m³ₙ/h")]
        [TestCase("af", "m^3n/h")]
        [TestCase("u", "m³ₙ·h⁻¹")]
        public void NormalVolumeFlowUnit_ToString_FormatsPostFixAfterBaseForm(string format, string expected)
        {
            var unit = VolumeFlowUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Hour).Normal();

            var formatted = unit.ToString(format, CultureInfo.InvariantCulture);

            Assert.Multiple(() =>
            {
                Assert.That(formatted, Is.EqualTo(expected));
                Assert.That(VolumeFlowUnit<NormalConditions>.Parse(formatted, CultureInfo.InvariantCulture), Is.SameAs(unit));
            });
        }

        [Test]
        public void VolumeUnitAtConditions_ToStringAscii_UsesAsciiPostFix()
        {
            var microliter = VolumeUnit.Liter.GetPrefixedUnit(MetricUnitPrefix.Micro).Standard();

            Assert.Multiple(() =>
            {
                Assert.That(VolumeUnit<NormalConditions>.SIBaseUnit.ToString("a", CultureInfo.InvariantCulture), Is.EqualTo("m^3n"));
                Assert.That(microliter.ToString("a", CultureInfo.InvariantCulture), Is.EqualTo("uls"));
                Assert.That(VolumeUnit<StandardConditions>.Parse("uls", CultureInfo.InvariantCulture), Is.SameAs(microliter));
            });
        }

        [Test]
        public void Unit_TryParseAsciiPostFixClashingWithOtherUnit_ThrowsAmbiguousUnitException()
        {
            // cs: standard cup or centisecond
            Assert.Throws<AmbiguousUnitException>(() => Unit.TryParse("cs", CultureInfo.InvariantCulture, StrictWithAsciiSubstitution, out _));
        }

        // The postfix is only accepted after the volume part of a volume flow
        [TestCase("m^3/hn")]
        [TestCase("m^3.h^-1n")]
        [TestCase("m³/hₙ")]
        [TestCase("m³·h⁻¹ₙ")]
        public void NormalVolumeFlowUnit_TryParsePostFixAfterTimePart_Fails(string s)
        {
            Assert.That(VolumeFlowUnit<NormalConditions>.TryParse(s, CultureInfo.InvariantCulture, out _), Is.False);
        }

        [Test]
        public void Unit_TryParseVolumeFlowEndingWithAsciiPostFix_ReturnsUnitWithoutConditions()
        {
            // m^3/hs is the cubic meter per hectosecond, as the postfix is only accepted after the volume part
            var parsed = Unit.TryParse("m^3/hs", CultureInfo.InvariantCulture, out var unit);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That(unit, Is.SameAs(VolumeFlowUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Second.GetPrefixedUnit(MetricUnitPrefix.Hecto))));
            });
        }

        [Test]
        public void Quantity_TryParseAsciiPostFixClashingWithOtherUnit_ThrowsAmbiguousUnitException()
        {
            Assert.Throws<AmbiguousUnitException>(() => Quantity.TryParse("1 cs", CultureInfo.InvariantCulture, StrictWithAsciiSubstitution, out _));
        }

        [Test]
        public void SpecificTypes_ParseAsciiPostFixWithoutAsciiSubstitution_Fails()
        {
            var options = ParsingOptions.Default with { AllowAsciiSubstitution = false };

            Assert.Multiple(() =>
            {
                Assert.That(VolumeUnit<StandardConditions>.TryParse("cs", CultureInfo.InvariantCulture, options, out _), Is.False);
                Assert.That(VolumeUnit<NormalConditions>.TryParse("m^3n", CultureInfo.InvariantCulture, options, out _), Is.False);
                Assert.That(VolumeUnit<StandardConditions>.TryParse("cₛ", CultureInfo.InvariantCulture, options, out var cup), Is.True);
                Assert.That(cup, Is.SameAs(VolumeUnit.Cup.Standard()));
                Assert.That(VolumeFlowUnit<NormalConditions>.TryParse("m3n/h", CultureInfo.InvariantCulture, options, out _), Is.False);
                Assert.That(VolumeFlowUnit<NormalConditions>.TryParse("m³ₙ/h", CultureInfo.InvariantCulture, options, out _), Is.True);
            });
        }

        [Test]
        public void SpecificTypes_ParseAsciiPostFixClashingWithOtherUnit_AreUnambiguous()
        {
            Assert.Multiple(() =>
            {
                Assert.That(StandardVolume.Parse("1 cs", CultureInfo.InvariantCulture).Unit, Is.SameAs(VolumeUnit.Cup.Standard()));
                Assert.That(TimeUnit.Parse("cs", CultureInfo.InvariantCulture), Is.SameAs(TimeUnit.Second.GetPrefixedUnit(MetricUnitPrefix.Centi)));
                Assert.That(Unit.TryParse("cₛ", CultureInfo.InvariantCulture, out var unit), Is.True);
                Assert.That(unit, Is.SameAs(VolumeUnit.Cup.Standard()));
            });
        }

        [TestCase("m^3n", "m³ₙ")]
        [TestCase("ls", "lₛ")]
        [TestCase("m^3n/h", "m³ₙ·h⁻¹")]
        [TestCase("m³ₛ·h⁻¹", "m³ₛ·h⁻¹")]
        [TestCase("m³ₛ/h", "m³ₛ·h⁻¹")]
        public void Unit_TryParseUnambiguousPostFix_ReturnsUnitAtConditions(string s, string expectedAbbreviation)
        {
            var parsed = Unit.TryParse(s, CultureInfo.InvariantCulture, out var unit);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That(unit?.Abbreviation, Is.EqualTo(expectedAbbreviation));
            });
        }

        [Test]
        public void Unit_TryParseName_ReturnsUnitWithoutConditions()
        {
            var parsed = Unit.TryParse("liter", CultureInfo.InvariantCulture, out var unit);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That(unit, Is.SameAs(VolumeUnit.Liter));
            });
        }

        [Test]
        public void StandardVolumeFlow_ParseAsciiPostFix_FormatsAsAsciiFraction()
        {
            var flow = StandardVolumeFlow.Parse("120 m^3s/h", CultureInfo.InvariantCulture);

            Assert.Multiple(() =>
            {
                Assert.That(flow.Value, Is.EqualTo(120));
                Assert.That(flow.Unit.ToString("af", CultureInfo.InvariantCulture), Is.EqualTo("m^3s/h"));
            });
        }

        [Test]
        public void Quantity_TryParseAsciiPostFix_ReturnsQuantityAtConditions()
        {
            var parsed = Quantity.TryParse("2.5 m^3n/h", CultureInfo.InvariantCulture, out var quantity);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That((object)quantity, Is.TypeOf<NormalVolumeFlow<double>>());
                Assert.That(quantity?.Value, Is.EqualTo(2.5));
                Assert.That(quantity?.Unit, Is.EqualTo("m³ₙ·h⁻¹"));
            });
        }

        [Test]
        public void VolumeFlowUnit_ParseWithPostFix_ReturnsUnitAtConditions()
        {
            var unit = VolumeFlowUnit<StandardConditions>.Parse("m³ₛ/h", CultureInfo.InvariantCulture);

            Assert.Multiple(() =>
            {
                Assert.That(unit.Abbreviation, Is.EqualTo("m³ₛ·h⁻¹"));
                Assert.That(unit.BaseForm, Is.SameAs(VolumeFlowUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Hour)));
            });
        }

        [Test]
        public void NormalVolume_ParseAndFormat_RoundTrips()
        {
            var volume = NormalVolume.Parse("12.5 m³ₙ", CultureInfo.InvariantCulture);

            Assert.Multiple(() =>
            {
                Assert.That(volume.Value, Is.EqualTo(12.5));
                Assert.That(volume.Unit, Is.SameAs(VolumeUnit<NormalConditions>.SIBaseUnit));
                Assert.That(volume.ToString(null, CultureInfo.InvariantCulture), Is.EqualTo("12.5 m³ₙ"));
            });
        }

        [Test]
        public void NormalVolume_ConvertTo_ConvertsBetweenUnitsAtSameConditions()
        {
            var volume = new NormalVolume(1.5, VolumeUnit<NormalConditions>.SIBaseUnit);

            var converted = volume.ConvertTo(VolumeUnit.Liter.Normal());

            OperatorAssert.IsExpected(converted, 1500, "lₙ");
        }

        [Test]
        public void NormalVolume_DividedByTime_IsNormalVolumeFlow()
        {
            var left = new NormalVolume(10, VolumeUnit<NormalConditions>.SIBaseUnit);
            var right = new Time(2, TimeUnit.Hour);

            NormalVolumeFlow result = left / right;

            OperatorAssert.IsExpected(result, 5, "m³ₙ·h⁻¹");
        }

        [Test]
        public void NormalVolume_DividedByNormalVolumeFlow_IsTime()
        {
            var left = new NormalVolume(10, VolumeUnit<NormalConditions>.SIBaseUnit);
            var right = new NormalVolumeFlow(5, VolumeFlowUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Hour).Normal());

            Time result = left / right;

            OperatorAssert.IsExpected(result, 7200, TimeUnit.SIBaseUnit.ToString());
        }

        [Test]
        public void NormalVolumeFlow_MultipliedByTime_IsNormalVolume()
        {
            var left = new NormalVolumeFlow(5, VolumeFlowUnit.CreateFrom(VolumeUnit.Liter, TimeUnit.Minute).Normal());
            var right = new Time(2, TimeUnit.Hour);

            NormalVolume result = left * right;

            OperatorAssert.IsExpected(result, 600, "lₙ");
        }

        [Test]
        public void Time_MultipliedByNormalVolumeFlow_IsNormalVolume()
        {
            var left = new Time(30, TimeUnit.Second);
            var right = new NormalVolumeFlow(2, VolumeFlowUnit<NormalConditions>.SIBaseUnit);

            NormalVolume result = left * right;

            OperatorAssert.IsExpected(result, 60, "m³ₙ");
        }

        [Test]
        public void StandardVolume_DividedByTime_IsStandardVolumeFlow()
        {
            var left = new StandardVolume(6, VolumeUnit.Liter.Standard());
            var right = new Time(3, TimeUnit.Second);

            StandardVolumeFlow result = left / right;

            OperatorAssert.IsExpected(result, 2, "lₛ·s⁻¹");
        }

        [Test]
        public void StandardVolume_DividedByStandardVolumeFlow_IsTime()
        {
            var left = new StandardVolume(6, VolumeUnit.Liter.Standard());
            var right = new StandardVolumeFlow(2, VolumeFlowUnit<StandardConditions>.BaseUnit);

            Time result = left / right;

            OperatorAssert.IsExpected(result, 3, TimeUnit.SIBaseUnit.ToString());
        }

        [Test]
        public void StandardVolumeFlow_MultipliedByTime_IsStandardVolume()
        {
            var left = new StandardVolumeFlow(2, VolumeFlowUnit<StandardConditions>.SIBaseUnit);
            var right = new Time(1, TimeUnit.Minute);

            StandardVolume result = left * right;

            OperatorAssert.IsExpected(result, 120, "m³ₛ");
        }

        [Test]
        public void Time_MultipliedByStandardVolumeFlow_IsStandardVolume()
        {
            var left = new Time(1, TimeUnit.Hour);
            var right = new StandardVolumeFlow(3, VolumeFlowUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Hour).Standard());

            StandardVolume result = left * right;

            OperatorAssert.IsExpected(result, 3, "m³ₛ");
        }

        [Test]
        public void NormalVolume_CastToStandardVolume_AppliesIdealGasLaw()
        {
            var volume = new NormalVolume(1, VolumeUnit<NormalConditions>.SIBaseUnit);

            var result = (StandardVolume)volume;

            OperatorAssert.IsExpected(result, StandardPerNormal, "m³ₛ");
        }

        [Test]
        public void StandardVolume_CastToNormalVolume_AppliesIdealGasLaw()
        {
            var volume = new StandardVolume(StandardPerNormal, VolumeUnit.Liter.Standard());

            var result = (NormalVolume)volume;

            OperatorAssert.IsExpected(result, 1, "lₙ");
        }

        [Test]
        public void NormalVolumeFlow_CastToStandardVolumeFlow_AppliesIdealGasLaw()
        {
            var volumeFlow = new NormalVolumeFlow(100, VolumeFlowUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Hour).Normal());

            var result = (StandardVolumeFlow)volumeFlow;

            OperatorAssert.IsExpected(result, 100 * StandardPerNormal, "m³ₛ·h⁻¹");
        }

        [Test]
        public void StandardVolumeFlow_CastToNormalVolumeFlow_AppliesIdealGasLaw()
        {
            var volumeFlow = new StandardVolumeFlow(StandardPerNormal, VolumeFlowUnit<StandardConditions>.SIBaseUnit);

            var result = (NormalVolumeFlow)volumeFlow;

            OperatorAssert.IsExpected(result, 1, "m³ₙ·s⁻¹");
        }

        [Test]
        public void GenericNormalVolume_DividedByTime_IsNormalVolumeFlow()
        {
            var left = NormalVolume<double>.Of(10d, VolumeUnit<NormalConditions>.SIBaseUnit);
            var right = Time<double>.Of(2d, TimeUnit.Hour);

            NormalVolumeFlow<double> result = left / right;

            Assert.Multiple(() =>
            {
                Assert.That(result.Value, Is.EqualTo(5d).Within(1e-9).Percent);
                Assert.That(result.Unit.Abbreviation, Is.EqualTo("m³ₙ·h⁻¹"));
            });
        }

        [Test]
        public void GenericStandardVolumeFlow_MultipliedByTime_IsStandardVolume()
        {
            var left = StandardVolumeFlow<double>.Of(5d, VolumeFlowUnit.CreateFrom(VolumeUnit.Liter, TimeUnit.Minute).Standard());
            var right = Time<double>.Of(2d, TimeUnit.Hour);

            StandardVolume<double> result = left * right;
            NormalVolume<double> normal = (NormalVolume<double>)result;

            Assert.Multiple(() =>
            {
                Assert.That(result.Value, Is.EqualTo(600d).Within(1e-9).Percent);
                Assert.That(result.Unit.Abbreviation, Is.EqualTo("lₛ"));
                Assert.That(normal.Value, Is.EqualTo(600 / StandardPerNormal).Within(1e-9).Percent);
                Assert.That(normal.Unit.Abbreviation, Is.EqualTo("lₙ"));
            });
        }

        [TestCase("sccm")]
        [TestCase("slpm")]
        [TestCase("slm")]
        [TestCase("standard cubic centimeter per minute")]
        public void NormalVolumeFlowUnit_ParseNamedUnit_ReturnsDeclaredInstance(string s)
        {
            var expected = s switch
            {
                "slpm" => NormalVolumeFlowUnits.SLPM,
                "slm" => NormalVolumeFlowUnits.SLM,
                _ => NormalVolumeFlowUnits.SCCM,
            };

            Assert.That(VolumeFlowUnit<NormalConditions>.Parse(s, CultureInfo.InvariantCulture), Is.SameAs(expected));
        }

        [TestCase("sccm")]
        [TestCase("slpm")]
        [TestCase("slm")]
        public void Unit_TryParseNamedNormalVolumeFlowUnit_IsUnambiguous(string s)
        {
            var parsed = Unit.TryParse(s, CultureInfo.InvariantCulture, ParsingOptions.Strict, out var unit);

            Assert.Multiple(() =>
            {
                Assert.That(parsed, Is.True);
                Assert.That(unit, Is.InstanceOf<VolumeFlowUnit<NormalConditions>>());
                Assert.That(unit?.Abbreviation, Is.EqualTo(s));
            });
        }

        [TestCase("sccm")]
        [TestCase("slpm")]
        [TestCase("slm")]
        public void StandardVolumeFlowUnit_TryParseNamedNormalUnit_Fails(string s)
        {
            Assert.That(VolumeFlowUnit<StandardConditions>.TryParse(s, CultureInfo.InvariantCulture, out _), Is.False);
        }

        [Test]
        public void NormalVolumeFlowUnit_RegisteredUnits_ContainNamedUnits()
        {
            Assert.That(VolumeFlowUnit<NormalConditions>.RegisteredUnits, Does.Contain(NormalVolumeFlowUnits.SCCM).And.Contain(NormalVolumeFlowUnits.SLPM));
        }

        [Test]
        public void NormalVolumeFlowUnit_SLM_IsAliasOfSLPM()
        {
            Assert.Multiple(() =>
            {
                Assert.That(NormalVolumeFlowUnits.SLM.Abbreviation, Is.EqualTo("slm"));
                Assert.That(NormalVolumeFlowUnits.SLM.Name, Is.EqualTo(NormalVolumeFlowUnits.SLPM.Name));
                Assert.That(NormalVolumeFlowUnits.SLM.BaseForm, Is.SameAs(NormalVolumeFlowUnits.SLPM.BaseForm));
                Assert.That(new NormalVolumeFlow(1, NormalVolumeFlowUnits.SLM) == new NormalVolumeFlow(1, NormalVolumeFlowUnits.SLPM), Is.True);
            });
        }

        [Test]
        public void NormalVolumeFlow_ParseNamedUnit_RoundTrips()
        {
            var flow = NormalVolumeFlow.Parse("10 sccm", CultureInfo.InvariantCulture);

            Assert.Multiple(() =>
            {
                Assert.That(flow.Value, Is.EqualTo(10));
                Assert.That(flow.Unit, Is.SameAs(NormalVolumeFlowUnits.SCCM));
                Assert.That(flow.ToString(null, CultureInfo.InvariantCulture), Is.EqualTo("10 sccm"));
            });
        }

        [Test]
        public void NormalVolumeFlow_ConvertNamedUnits_ConvertsLikeComposedUnit()
        {
            var flow = new NormalVolumeFlow(60, NormalVolumeFlowUnits.SLPM);

            Assert.Multiple(() =>
            {
                OperatorAssert.IsExpected(flow.ConvertTo(NormalVolumeFlowUnits.SCCM), 60000, "sccm");
                OperatorAssert.IsExpected(flow.ConvertTo(VolumeFlowUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Hour).Normal()), 3.6, "m³ₙ·h⁻¹");
            });
        }

        [Test]
        public void NamedNormalVolumeFlow_MultipliedByTime_IsNormalVolume()
        {
            var left = new NormalVolumeFlow(10, NormalVolumeFlowUnits.SCCM);
            var right = new Time(2, TimeUnit.Hour);

            NormalVolume result = left * right;

            OperatorAssert.IsExpected(result, 1200, "ccₙ");
        }

        [Test]
        public void NamedNormalVolumeFlow_CastToStandardVolumeFlow_AppliesIdealGasLaw()
        {
            var volumeFlow = new NormalVolumeFlow(1, NormalVolumeFlowUnits.SLPM);

            var result = (StandardVolumeFlow)volumeFlow;

            Assert.Multiple(() =>
            {
                Assert.That(result.Value, Is.EqualTo(StandardPerNormal).Within(1e-9).Percent);
                Assert.That(result.Unit.BaseForm, Is.SameAs(NormalVolumeFlowUnits.SLPM.BaseForm));
            });
        }

        [Test]
        public void VolumeFlowUnit_AtConditions_SupportsEveryRegisteredVolumeUnit()
        {
            foreach (var volumeUnit in VolumeUnit.RegisteredUnits)
            {
                var baseFlow = VolumeFlowUnit.CreateFrom(volumeUnit, TimeUnit.Second);
                VolumeFlowUnit<NormalConditions> normal = null!;
                VolumeFlowUnit<StandardConditions> standard = null!;

                Assert.DoesNotThrow(() =>
                {
                    normal = baseFlow.Normal();
                    standard = baseFlow.Standard();
                }, volumeUnit.Abbreviation);

                Assert.Multiple(() =>
                {
                    Assert.That(normal.BaseForm, Is.EqualTo(baseFlow), volumeUnit.Abbreviation);
                    Assert.That(standard.BaseForm, Is.EqualTo(baseFlow), volumeUnit.Abbreviation);
                    Assert.That(normal.TryGetComponents(out _, out _), Is.True, volumeUnit.Abbreviation);
                    Assert.That(standard.TryGetComponents(out _, out _), Is.True, volumeUnit.Abbreviation);
                });
            }
        }

        [Test]
        public void ConditionConversions_SupportVolumeUnitsWithSpaces()
        {
            var volume = new NormalVolume(2, VolumeUnit.USCustomary.LiquidGallon.Normal());
            var flow = volume / new Time(2, TimeUnit.Hour);
            var expectedFlowUnit = VolumeFlowUnit.CreateFrom(VolumeUnit.USCustomary.LiquidGallon, TimeUnit.Hour).Normal();

            Assert.Multiple(() =>
            {
                Assert.That(flow.Value, Is.EqualTo(1));
                Assert.That(flow.Unit.BaseForm, Is.EqualTo(expectedFlowUnit.BaseForm));
            });

            var standard = (StandardVolumeFlow)flow;

            Assert.Multiple(() =>
            {
                Assert.That(standard.Value, Is.EqualTo(StandardPerNormal).Within(1e-9).Percent);
                Assert.That(standard.Unit.BaseForm, Is.EqualTo(expectedFlowUnit.BaseForm));
            });
        }

        [Test]
        public void GenericConditionConversions_PreserveRationalPrecision()
        {
            var expected = new Rational128(5863, 5463);
            var volume = NormalVolume<Rational128>.Of(Rational128.One, VolumeUnit<NormalConditions>.SIBaseUnit);
            var standardVolume = (StandardVolume<Rational128>)volume;
            var flow = VolumeFlow<Rational128, NormalConditions>.Of(Rational128.One, VolumeFlowUnit<NormalConditions>.SIBaseUnit);
            var standardFlow = (StandardVolumeFlow<Rational128>)flow;
            var roundTrip = (NormalVolume<Rational128>)standardVolume;

            Assert.Multiple(() =>
            {
                Assert.That(standardVolume.Value, Is.EqualTo(expected));
                Assert.That(standardFlow.Value, Is.EqualTo(expected));
                Assert.That(roundTrip.Value, Is.EqualTo(Rational128.One));
            });
        }
    }
}
