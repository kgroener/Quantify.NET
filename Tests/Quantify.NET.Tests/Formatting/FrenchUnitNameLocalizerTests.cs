using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace Quantify.NET.Tests.Formatting
{
    public class FrenchUnitNameLocalizerTests
    {
        private static readonly CultureInfo French = CultureInfo.GetCultureInfo("fr-FR");

        public static IEnumerable<TestCaseData> GetUnitNames()
        {
            yield return Case(LengthUnit.Meter, "mètre");
            yield return Case(LengthUnit.Foot, "pied");
            yield return Case(TimeUnit.Hour, "heure");
            yield return Case(VolumeUnit.Imperial.Gallon, "gallon");
            yield return Case(TemperatureUnit.DegreesCelsius, "degré Celsius");
            yield return Case(EnergyUnit.Parse("B", CultureInfo.InvariantCulture), "bethe");
            yield return Case(EnergyUnit.WattHour, "wattheure");
            yield return Case(EnergyUnit.WattHour.GetPrefixedUnit(MetricUnitPrefix.Kilo), "kilowattheure");
            yield return Case(DynamicViscosityUnit.Poise, "poise");
            yield return Case(PressureUnit.FootWater, "pied d'eau");
            yield return Case(PressureUnit.FootMercury, "pied de mercure");
            yield return Case(VelocityUnit.Knot, "nœud");

            // Prefixes
            yield return Case(LengthUnit.Kilo.Meter, "kilomètre");
            yield return Case(MassUnit.Gram.GetPrefixedUnit(MetricUnitPrefix.Kilo), "kilogramme");
            yield return Case(ElectricCurrentUnit.Ampere.GetPrefixedUnit(MetricUnitPrefix.Milli), "milliampère");
            yield return Case(ElectricCurrentUnit.Ampere.GetPrefixedUnit(MetricUnitPrefix.Mega), "mégaampère");
            yield return Case(ElectricalResistanceUnit.Ohm.GetPrefixedUnit(MetricUnitPrefix.Kilo), "kiloohm");
            yield return Case(InformationUnit.Kibi.Byte, "kibibyte");

            // Composite units
            yield return Case(VelocityUnit.CreateFrom(LengthUnit.Kilo.Meter, TimeUnit.Hour), "kilomètre par heure");
            yield return Case(VelocityUnit.MilesPerHour, "mille par heure");
            yield return Case(AccelerationUnit.Meter.Per.Second.Squared, "mètre par seconde au carré");
            yield return Case(JerkUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Second), "mètre par seconde au cube");
            yield return Case(FrequencyUnit.CreateFrom(TimeUnit.Hour), "par heure");

            // Powers of lengths are written after the unit
            yield return Case(AreaUnit.CreateFrom(LengthUnit.Meter), "mètre carré");
            yield return Case(AreaUnit.CreateFrom(LengthUnit.Kilo.Meter), "kilomètre carré");
            yield return Case(AreaDensityUnit.CreateFrom(MassUnit.Gram, LengthUnit.Meter), "gramme par mètre carré");
            yield return Case(VolumeUnit.CreateFrom(LengthUnit.Foot), "pied cube");
            yield return Case(VolumeFlowUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Second), "mètre cube par seconde");

            // Units at reference conditions
            yield return Case(VolumeUnit.Liter.Normal(), "litre normal");
            yield return Case(VolumeUnit.Liter.Standard(), "litre standard");
            yield return Case(VolumeUnit.Liter.Normal().GetPrefixedUnit(MetricUnitPrefix.Milli), "millilitre normal");
            yield return Case(VolumeUnit<NormalConditions>.SIBaseUnit, "mètre cube normal");
            yield return Case(VolumeFlowUnit<NormalConditions>.CreateFrom(VolumeUnit.Liter, TimeUnit.Minute), "litre normal par minute");
            yield return Case(VolumeFlowUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Hour).Standard(), "mètre cube standard par heure");
            yield return Case(NormalVolumeFlowUnits.SCCM, "centimètre cube standard par minute");
            yield return Case(NormalVolumeFlowUnits.SLPM, "litre standard par minute");
            yield return Case(NormalVolumeFlowUnits.SLM, "litre standard par minute");

            // Multiplied units are joined with a hyphen
            yield return Case(TorqueUnit.CreateFrom(ForceUnit.Newton, LengthUnit.Meter), "newton-mètre");
            yield return Case(TorqueUnit.CreateFrom(ForceUnit.Newton.GetPrefixedUnit(MetricUnitPrefix.Kilo), LengthUnit.Meter), "kilonewton-mètre");
            yield return Case(ElectricChargeUnit.CreateFrom(ElectricCurrentUnit.Ampere, TimeUnit.Hour), "ampère-heure");
            yield return Case(ElectricChargeUnit.CreateFrom(ElectricCurrentUnit.Ampere.GetPrefixedUnit(MetricUnitPrefix.Milli), TimeUnit.Hour), "milliampère-heure");

            static TestCaseData Case(IUnit unit, string expected)
            {
                return new TestCaseData(unit, expected).SetName($"{{m}}({unit.Abbreviation})");
            }
        }

        [TestCaseSource(nameof(GetUnitNames))]
        public void Name_InFrenchCulture_IsFrench(IUnit unit, string expected)
        {
            Assert.That(((IFormattable)unit).ToString("n", French), Is.EqualTo(expected));
        }

        [TestCase("fr")]
        [TestCase("fr-FR")]
        [TestCase("fr-BE")]
        [TestCase("fr-CA")]
        public void FrenchCultures_UseFrenchLocalizer(string cultureName)
        {
            var culture = CultureInfo.GetCultureInfo(cultureName);

            Assert.Multiple(() =>
            {
                Assert.That(LengthUnit.Kilo.Meter.ToString("n", culture), Is.EqualTo("kilomètre"));
                Assert.That(TimeUnit.Hour.ToString("n", culture), Is.EqualTo("heure"));
            });
        }

        [Test]
        public void Quantity_InFrenchCulture_LocalizesValueAndName()
        {
            var length = Length.Of(1.5, LengthUnit.Kilo.Meter);
            var acceleration = Acceleration.Of(9.81, AccelerationUnit.Meter.Per.Second.Squared);

            Assert.Multiple(() =>
            {
                Assert.That(length.ToString("|n", French), Is.EqualTo("1,5 kilomètre"));
                Assert.That(acceleration.ToString("{V} {U:n}", French), Is.EqualTo("9,81 mètre par seconde au carré"));

                // Abbreviations are not localized
                Assert.That(length.ToString(null, French), Is.EqualTo("1,5 km"));
            });
        }

        [Test]
        public void CustomUnit_InFrenchCulture_UsesItsOwnName()
        {
            string name = $"custom mass unit FR";
            var unit = MassUnit.CreateCustomUnit($"fr-{Guid.NewGuid():N}", name, 3);

            Assert.That(unit.ToString("n", French), Is.EqualTo(name));
        }
    }
}
