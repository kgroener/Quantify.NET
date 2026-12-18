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
    public class DutchUnitNameLocalizerTests
    {
        private static readonly CultureInfo Dutch = CultureInfo.GetCultureInfo("nl-NL");

        public static IEnumerable<TestCaseData> GetUnitNames()
        {
            yield return Case(LengthUnit.Meter, "meter");
            yield return Case(LengthUnit.Foot, "voet");
            yield return Case(TimeUnit.Hour, "uur");
            yield return Case(VolumeUnit.Imperial.Gallon, "gallon");
            yield return Case(TemperatureUnit.DegreesCelsius, "graad Celsius");
            yield return Case(EnergyUnit.Parse("B", CultureInfo.InvariantCulture), "bethe");
            yield return Case(EnergyUnit.WattHour, "wattuur");
            yield return Case(EnergyUnit.WattHour.GetPrefixedUnit(MetricUnitPrefix.Kilo), "kilowattuur");
            yield return Case(DynamicViscosityUnit.Poise, "poise");
            yield return Case(PressureUnit.FootWater, "voet waterkolom");
            yield return Case(PressureUnit.FootMercury, "voet kwik");
            yield return Case(VelocityUnit.Knot, "knoop");

            // Prefixes, with a hyphen when vowels clash
            yield return Case(LengthUnit.Kilo.Meter, "kilometer");
            yield return Case(ElectricCurrentUnit.Ampere.GetPrefixedUnit(MetricUnitPrefix.Milli), "milliampère");
            yield return Case(ElectricCurrentUnit.Ampere.GetPrefixedUnit(MetricUnitPrefix.Mega), "mega-ampère");
            yield return Case(ElectricalResistanceUnit.Ohm.GetPrefixedUnit(MetricUnitPrefix.Kilo), "kilo-ohm");
            yield return Case(InformationUnit.Kibi.Byte, "kibibyte");

            // Composite units
            yield return Case(VelocityUnit.CreateFrom(LengthUnit.Kilo.Meter, TimeUnit.Hour), "kilometer per uur");
            yield return Case(VelocityUnit.MilesPerHour, "mijl per uur");
            yield return Case(AccelerationUnit.Meter.Per.Second.Squared, "meter per seconde kwadraat");
            yield return Case(JerkUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Second), "meter per seconde tot de derde macht");
            yield return Case(FrequencyUnit.CreateFrom(TimeUnit.Hour), "per uur");
            yield return Case(AreaUnit.CreateFrom(LengthUnit.Meter), "vierkante meter");
            yield return Case(AreaDensityUnit.CreateFrom(MassUnit.Gram, LengthUnit.Meter), "gram per vierkante meter");
            yield return Case(VolumeUnit.CreateFrom(LengthUnit.Foot), "kubieke voet");
            yield return Case(VolumeFlowUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Second), "kubieke meter per seconde");

            // Units at reference conditions
            yield return Case(VolumeUnit.Liter.Normal(), "normaal liter");
            yield return Case(VolumeUnit.Liter.Standard(), "standaard liter");
            yield return Case(VolumeUnit.Liter.Normal().GetPrefixedUnit(MetricUnitPrefix.Milli), "normaal milliliter");
            yield return Case(VolumeUnit<NormalConditions>.SIBaseUnit, "normaal kubieke meter");
            yield return Case(VolumeFlowUnit<NormalConditions>.CreateFrom(VolumeUnit.Liter, TimeUnit.Minute), "normaal liter per minuut");
            yield return Case(VolumeFlowUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Hour).Standard(), "standaard kubieke meter per uur");
            yield return Case(NormalVolumeFlowUnits.SCCM, "standaard kubieke centimeter per minuut");
            yield return Case(NormalVolumeFlowUnits.SLPM, "standaard liter per minuut");
            yield return Case(NormalVolumeFlowUnits.SLM, "standaard liter per minuut");

            // Multiplied units are written as one word
            yield return Case(TorqueUnit.CreateFrom(ForceUnit.Newton, LengthUnit.Meter), "newtonmeter");
            yield return Case(TorqueUnit.CreateFrom(ForceUnit.Newton.GetPrefixedUnit(MetricUnitPrefix.Kilo), LengthUnit.Meter), "kilonewtonmeter");
            yield return Case(ElectricChargeUnit.CreateFrom(ElectricCurrentUnit.Ampere, TimeUnit.Hour), "ampère-uur");
            yield return Case(ElectricChargeUnit.CreateFrom(ElectricCurrentUnit.Ampere.GetPrefixedUnit(MetricUnitPrefix.Milli), TimeUnit.Hour), "milliampère-uur");

            static TestCaseData Case(IUnit unit, string expected)
            {
                return new TestCaseData(unit, expected).SetName($"{{m}}({unit.Abbreviation})");
            }
        }

        public static IEnumerable<TestCaseData> GetQuantities()
        {
            foreach (var quantity in QuantityList.GetQuantities())
            {
                yield return new TestCaseData(quantity).SetName($"{{m}} {quantity.Name}");
            }
        }

        [TestCaseSource(nameof(GetUnitNames))]
        public void Name_InDutchCulture_IsDutch(IUnit unit, string expected)
        {
            Assert.That(((IFormattable)unit).ToString("n", Dutch), Is.EqualTo(expected));
        }

        [TestCase("nl")]
        [TestCase("nl-NL")]
        [TestCase("nl-BE")]
        public void DutchCultures_UseDutchLocalizer(string cultureName)
        {
            var culture = CultureInfo.GetCultureInfo(cultureName);

            Assert.Multiple(() =>
            {
                Assert.That(LengthUnit.Kilo.Meter.ToString("n", culture), Is.EqualTo("kilometer"));
                Assert.That(TimeUnit.Hour.ToString("n", culture), Is.EqualTo("uur"));
            });
        }

        [Test]
        public void OtherCultures_UseDefaultNames()
        {
            Assert.Multiple(() =>
            {
                Assert.That(TimeUnit.Hour.ToString("n", CultureInfo.GetCultureInfo("en-US")), Is.EqualTo("hour"));
                Assert.That(TimeUnit.Hour.ToString("n", CultureInfo.GetCultureInfo("fy-NL")), Is.EqualTo("hour"));
                Assert.That(TimeUnit.Hour.ToString("n", CultureInfo.InvariantCulture), Is.EqualTo("hour"));
            });
        }

        [Test]
        public void Quantity_InDutchCulture_LocalizesValueAndName()
        {
            var length = Length.Of(1.5, LengthUnit.Kilo.Meter);
            var acceleration = Acceleration.Of(9.81, AccelerationUnit.Meter.Per.Second.Squared);

            Assert.Multiple(() =>
            {
                Assert.That(length.ToString("|n", Dutch), Is.EqualTo("1,5 kilometer"));
                Assert.That(acceleration.ToString("{V} {U:n}", Dutch), Is.EqualTo("9,81 meter per seconde kwadraat"));

                // Abbreviations are not localized
                Assert.That(length.ToString(null, Dutch), Is.EqualTo("1,5 km"));
            });
        }

        [Test]
        public void CustomUnit_InDutchCulture_UsesItsOwnName()
        {
            var unit = MassUnit.CreateCustomUnit($"nl-{Guid.NewGuid():N}", "custom mass unit", 3);

            Assert.That(unit.ToString("n", Dutch), Is.EqualTo("custom mass unit"));
        }
    }
}
