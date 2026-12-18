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
    public class GermanUnitNameLocalizerTests
    {
        private static readonly CultureInfo German = CultureInfo.GetCultureInfo("de-DE");

        public static IEnumerable<TestCaseData> GetUnitNames()
        {
            yield return Case(LengthUnit.Meter, "Meter");
            yield return Case(LengthUnit.Foot, "Fuß");
            yield return Case(TimeUnit.Hour, "Stunde");
            yield return Case(VolumeUnit.Imperial.Gallon, "Gallone");
            yield return Case(TemperatureUnit.DegreesCelsius, "Grad Celsius");
            yield return Case(EnergyUnit.Parse("B", CultureInfo.InvariantCulture), "Bethe");
            yield return Case(EnergyUnit.WattHour, "Wattstunde");
            yield return Case(EnergyUnit.WattHour.GetPrefixedUnit(MetricUnitPrefix.Kilo), "Kilowattstunde");
            yield return Case(DynamicViscosityUnit.Poise, "Poise");
            yield return Case(PressureUnit.FootWater, "Fuß Wassersäule");
            yield return Case(PressureUnit.FootMercury, "Fuß Quecksilbersäule");
            yield return Case(VelocityUnit.Knot, "Knoten");

            // Prefixes form one word with the unit
            yield return Case(LengthUnit.Kilo.Meter, "Kilometer");
            yield return Case(MassUnit.Gram.GetPrefixedUnit(MetricUnitPrefix.Kilo), "Kilogramm");
            yield return Case(ElectricCurrentUnit.Ampere.GetPrefixedUnit(MetricUnitPrefix.Milli), "Milliampere");
            yield return Case(ElectricCurrentUnit.Ampere.GetPrefixedUnit(MetricUnitPrefix.Mega), "Megaampere");
            yield return Case(ElectricalResistanceUnit.Ohm.GetPrefixedUnit(MetricUnitPrefix.Kilo), "Kiloohm");
            yield return Case(LengthUnit.Meter.GetPrefixedUnit(MetricUnitPrefix.Micro), "Mikrometer");
            yield return Case(InformationUnit.Kibi.Byte, "Kibibyte");

            // Composite units
            yield return Case(VelocityUnit.CreateFrom(LengthUnit.Kilo.Meter, TimeUnit.Hour), "Kilometer pro Stunde");
            yield return Case(VelocityUnit.MilesPerHour, "Meilen pro Stunde");
            yield return Case(AccelerationUnit.Meter.Per.Second.Squared, "Meter pro Sekunde zum Quadrat");
            yield return Case(JerkUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Second), "Meter pro Sekunde hoch drei");
            yield return Case(FrequencyUnit.CreateFrom(TimeUnit.Hour), "pro Stunde");

            // Powers of lengths form one word with the unit
            yield return Case(AreaUnit.CreateFrom(LengthUnit.Meter), "Quadratmeter");
            yield return Case(AreaUnit.CreateFrom(LengthUnit.Kilo.Meter), "Quadratkilometer");
            yield return Case(AreaDensityUnit.CreateFrom(MassUnit.Gram, LengthUnit.Meter), "Gramm pro Quadratmeter");
            yield return Case(VolumeUnit.CreateFrom(LengthUnit.Foot), "Kubikfuß");
            yield return Case(VolumeFlowUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Second), "Kubikmeter pro Sekunde");

            // Units at reference conditions are compounded
            yield return Case(VolumeUnit.Liter.Normal(), "Normliter");
            yield return Case(VolumeUnit.Liter.Standard(), "Standardliter");
            yield return Case(VolumeUnit.Liter.Normal().GetPrefixedUnit(MetricUnitPrefix.Milli), "Normmilliliter");
            yield return Case(VolumeUnit<NormalConditions>.SIBaseUnit, "Normkubikmeter");
            yield return Case(VolumeFlowUnit<NormalConditions>.CreateFrom(VolumeUnit.Liter, TimeUnit.Minute), "Normliter pro Minute");
            yield return Case(VolumeFlowUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Hour).Standard(), "Standardkubikmeter pro Stunde");
            yield return Case(NormalVolumeFlowUnits.SCCM, "Standardkubikzentimeter pro Minute");
            yield return Case(NormalVolumeFlowUnits.SLPM, "Standardliter pro Minute");
            yield return Case(NormalVolumeFlowUnits.SLM, "Standardliter pro Minute");

            // Multiplied units are written as one word
            yield return Case(TorqueUnit.CreateFrom(ForceUnit.Newton, LengthUnit.Meter), "Newtonmeter");
            yield return Case(TorqueUnit.CreateFrom(ForceUnit.Newton.GetPrefixedUnit(MetricUnitPrefix.Kilo), LengthUnit.Meter), "Kilonewtonmeter");
            yield return Case(ElectricChargeUnit.CreateFrom(ElectricCurrentUnit.Ampere, TimeUnit.Hour), "Amperestunde");
            yield return Case(ElectricChargeUnit.CreateFrom(ElectricCurrentUnit.Ampere.GetPrefixedUnit(MetricUnitPrefix.Milli), TimeUnit.Hour), "Milliamperestunde");

            static TestCaseData Case(IUnit unit, string expected)
            {
                return new TestCaseData(unit, expected).SetName($"{{m}}({unit.Abbreviation})");
            }
        }

        [TestCaseSource(nameof(GetUnitNames))]
        public void Name_InGermanCulture_IsGerman(IUnit unit, string expected)
        {
            Assert.That(((IFormattable)unit).ToString("n", German), Is.EqualTo(expected));
        }

        [TestCase("de")]
        [TestCase("de-DE")]
        [TestCase("de-AT")]
        [TestCase("de-CH")]
        public void GermanCultures_UseGermanLocalizer(string cultureName)
        {
            var culture = CultureInfo.GetCultureInfo(cultureName);

            Assert.Multiple(() =>
            {
                Assert.That(LengthUnit.Kilo.Meter.ToString("n", culture), Is.EqualTo("Kilometer"));
                Assert.That(TimeUnit.Hour.ToString("n", culture), Is.EqualTo("Stunde"));
            });
        }

        [Test]
        public void Quantity_InGermanCulture_LocalizesValueAndName()
        {
            var length = Length.Of(1.5, LengthUnit.Kilo.Meter);
            var acceleration = Acceleration.Of(9.81, AccelerationUnit.Meter.Per.Second.Squared);

            Assert.Multiple(() =>
            {
                Assert.That(length.ToString("|n", German), Is.EqualTo("1,5 Kilometer"));
                Assert.That(acceleration.ToString("{V} {U:n}", German), Is.EqualTo("9,81 Meter pro Sekunde zum Quadrat"));

                // Abbreviations are not localized
                Assert.That(length.ToString(null, German), Is.EqualTo("1,5 km"));
            });
        }

        [Test]
        public void CustomUnit_InGermanCulture_UsesItsOwnName()
        {
            var unit = MassUnit.CreateCustomUnit($"de-{Guid.NewGuid():N}", "custom mass unit DE", 3);

            Assert.That(unit.ToString("n", German), Is.EqualTo("custom mass unit DE"));
        }
    }
}
