using System.Globalization;
using NUnit.Framework;
using Quantify.NET.Exceptions;
using Quantify.NET.Parsing;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Tests.Quantities
{
    public class ThermalConductivityTests
    {
        [Test]
        public void ThermalConductivity_Default_UsesSIBaseUnit()
        {
            var value = new ThermalConductivity();

            Assert.That(value.Value, Is.Zero);
            Assert.That(value.Unit, Is.EqualTo(ThermalConductivityUnit.SIBaseUnit));
            Assert.That(ThermalConductivityUnit.SIBaseUnit.Abbreviation, Is.EqualTo("W·m⁻¹·K⁻¹"));
        }

        [Test]
        public void ThermalConductivity_UnitParse_RoundTrips()
        {
            var unit = ThermalConductivityUnit.CreateFrom(PowerUnit.Watt, LengthUnit.Parse("cm"), TemperatureDifferenceUnit.Kelvin);

            Assert.That(ThermalConductivityUnit.Parse(unit.Abbreviation), Is.SameAs(unit));
        }

        [TestCase("W·m⁻¹·K⁻¹")]
        [TestCase("W.m^-1.K^-1")]
        [TestCase("W/m/K")]
        [TestCase("W/m.K")]
        [TestCase("W/m·K")]
        [TestCase("W/m*K")]
        [TestCase("W / m.K")]
        [TestCase("W/(m.K)")]
        [TestCase("W/(m·K)")]
        [TestCase("W/(m*K)")]
        public void ThermalConductivity_UnitParse_AcceptsCommonNotations(string input)
        {
            Assert.That(ThermalConductivityUnit.Parse(input, CultureInfo.InvariantCulture), Is.EqualTo(ThermalConductivityUnit.SIBaseUnit));
        }

        [TestCase("kW/m.K", "kW", "m", "K")]
        [TestCase("W/cm.K", "W", "cm", "K")]
        [TestCase("W/(ft·°F)", "W", "ft", "°F")]
        [TestCase("mW/mm/K", "mW", "mm", "K")]
        [TestCase("kcal/(m.h.°C)", "kcal/h", "m", "°C")]
        [TestCase("kcal/(h.m.°C)", "kcal/h", "m", "°C")]
        [TestCase("kcal/m.h.°C", "kcal/h", "m", "°C")]
        [TestCase("kcal/h/m/°C", "kcal/h", "m", "°C")]
        [TestCase("kcal/m/h/°C", "kcal/h", "m", "°C")]
        [TestCase("kcal·h⁻¹·m⁻¹·°C⁻¹", "kcal/h", "m", "°C")]
        [TestCase("BTU/(h.ft.°F)", "BTU/h", "ft", "°F")]
        public void ThermalConductivity_UnitParse_GroupedDenominator_CorrectUnit(string input, string power, string length, string temperature)
        {
            var expected = ThermalConductivityUnit.CreateFrom(PowerUnit.Parse(power), LengthUnit.Parse(length), TemperatureDifferenceUnit.Parse(temperature));

            Assert.That(ThermalConductivityUnit.Parse(input, CultureInfo.InvariantCulture), Is.SameAs(expected));
        }

        [TestCase("K/W·m")]
        [TestCase("K·m/W")]
        [TestCase("W.K/m")]
        [TestCase("W/(m.K")]
        [TestCase("W/m.K)")]
        [TestCase("W/(m.K)^2")]
        [TestCase("W/()")]
        [TestCase("W/((m.K))")]
        public void ThermalConductivity_UnitTryParse_InvalidNotation_ReturnsFalse(string input)
        {
            Assert.That(ThermalConductivityUnit.TryParse(input, CultureInfo.InvariantCulture, out var unit), Is.False);
            Assert.That(unit, Is.Null);
        }

        [TestCase("401 W/m.K")]
        [TestCase("401 W/(m·K)")]
        [TestCase("401 W/m/K")]
        public void ThermalConductivity_Parse_AcceptsCommonNotations(string input)
        {
            var conductivity = ThermalConductivity.Parse(input, CultureInfo.InvariantCulture);

            Assert.That(conductivity.Value, Is.EqualTo(401));
            Assert.That(conductivity.Unit, Is.EqualTo(ThermalConductivityUnit.SIBaseUnit));
        }

        // m is both meter and minute and h is both hour and hand, the conventional reading is kilocalorie per hour per meter per degree Celsius.
        // Source: 1 cal = 4.184 J, so 1 kcal/(m·h·°C) = 4184 / 3600 W/(m·K)
        [TestCase("1 kcal/(m.h.°C)")]
        [TestCase("1 kcal/(m·h·°C)")]
        [TestCase("1 kcal/m/h/°C")]
        public void ThermalConductivity_Parse_AmbiguousSymbols_PrefersMetricReading(string input)
        {
            var conductivity = ThermalConductivity.Parse(input, CultureInfo.InvariantCulture);

            Assert.That(conductivity.Unit.Name, Is.EqualTo("kilocalorie per hour meter degree Celsius"));
            Assert.That(conductivity.ConvertTo(ThermalConductivityUnit.SIBaseUnit).Value, Is.EqualTo(4184d / 3600).Within(1E-9).Percent);
        }

        private static ThermalConductivityUnit KilocaloriePerHourMeterDegreeCelsius =>
            ThermalConductivityUnit.CreateFrom(PowerUnit.Parse("kcal/h", CultureInfo.InvariantCulture), LengthUnit.Meter, TemperatureDifferenceUnit.Parse("°C", CultureInfo.InvariantCulture));

        // "kcal/m" can only be read as kilocalorie per minute for power
        private static ThermalConductivityUnit KilocaloriePerMinuteHandDegreeCelsius =>
            ThermalConductivityUnit.CreateFrom(PowerUnit.Parse("kcal/m", CultureInfo.InvariantCulture), LengthUnit.Parse("h", CultureInfo.InvariantCulture), TemperatureDifferenceUnit.Parse("°C", CultureInfo.InvariantCulture));

        private static readonly ParsingOptions StrictResolver = ParsingOptions.Default with { AmbiguousUnitResolver = AmbiguousUnitResolver.Strict };

        [Test]
        public void ThermalConductivity_KilocaloriePerMinuteHandDegreeCelsius_UsesMinuteAndHand()
        {
            var expected = ThermalConductivityUnit.CreateFrom(PowerUnit.Parse("kcal/min", CultureInfo.InvariantCulture), LengthUnit.Parse("h", CultureInfo.InvariantCulture), TemperatureDifferenceUnit.Parse("°C", CultureInfo.InvariantCulture));
            var conductivity = ThermalConductivity<double>.Of(1d, KilocaloriePerMinuteHandDegreeCelsius);

            Assert.That(conductivity.ConvertTo(expected).Value, Is.EqualTo(1d).Within(1E-9).Percent);
            // 1 kcal/(min·hand·°C) = 4184 J / (60 s · 0.1016 m · K)
            Assert.That(conductivity.ConvertTo(ThermalConductivityUnit.SIBaseUnit).Value, Is.EqualTo(4184d / (60 * 0.1016)).Within(1E-9).Percent);
        }

        [TestCase("kcal/(m.h.°C)")]
        [TestCase("kcal/(m·h·°C)")]
        [TestCase("kcal/(h·m·°C)")]
        [TestCase("kcal/m·h·°C")]
        [TestCase("kcal/m/h/°C")]
        public void ThermalConductivity_UnitParse_AmbiguousSymbols_StrictResolverThrowsWithReadings(string input)
        {
            // The (cached) default reading must not hide the ambiguity
            Assert.That(ThermalConductivityUnit.Parse(input, CultureInfo.InvariantCulture), Is.SameAs(KilocaloriePerHourMeterDegreeCelsius));

            var exception = Assert.Throws<AmbiguousUnitException>(() => ThermalConductivityUnit.Parse(input, CultureInfo.InvariantCulture, StrictResolver));

            Assert.That(exception!.Candidates, Is.EquivalentTo(new[] { KilocaloriePerHourMeterDegreeCelsius, KilocaloriePerMinuteHandDegreeCelsius }));
        }

        [TestCase("kcal/(m.h.°C)")]
        [TestCase("kcal/m/h/°C")]
        public void ThermalConductivity_UnitParse_AmbiguousSymbols_MetricResolversSelectMetricReading(string input)
        {
            Assert.Multiple(() =>
            {
                Assert.That(ThermalConductivityUnit.Parse(input, CultureInfo.InvariantCulture, ParsingOptions.PreferMetric), Is.SameAs(KilocaloriePerHourMeterDegreeCelsius));
                Assert.That(ThermalConductivityUnit.Parse(input, CultureInfo.InvariantCulture, ParsingOptions.Default), Is.SameAs(KilocaloriePerHourMeterDegreeCelsius));
            });
        }

        [TestCase("kcal/(m.h.°C)")]
        [TestCase("kcal/(m·h·°C)")]
        [TestCase("kcal/m/h/°C")]
        public void ThermalConductivity_UnitParse_AmbiguousSymbols_CustomResolverSelectsReading(string input)
        {
            var options = ParsingOptions.Default with { AmbiguousUnitResolver = new LastCandidateResolver() };

            Assert.That(ThermalConductivityUnit.Parse(input, CultureInfo.InvariantCulture, options), Is.SameAs(KilocaloriePerHourMeterDegreeCelsius));
        }

        [TestCase("W/(m·K)")]
        [TestCase("W/m/K")]
        [TestCase("W·m⁻¹·K⁻¹")]
        [TestCase("BTU/(h·ft·°F)")]
        public void ThermalConductivity_UnitParse_Unambiguous_StrictResolverParses(string input)
        {
            Assert.That(ThermalConductivityUnit.TryParse(input, CultureInfo.InvariantCulture, ParsingOptions.Strict, out var unit), Is.True);
            Assert.That(unit, Is.SameAs(ThermalConductivityUnit.Parse(input, CultureInfo.InvariantCulture)));
        }

        [TestCase("kcal·h⁻¹·m⁻¹·°C⁻¹")]
        public void ThermalConductivity_UnitParse_Ambiguous_StrictResolverThrows(string input)
        {
            Assert.That(() => ThermalConductivityUnit.TryParse(input, CultureInfo.InvariantCulture, ParsingOptions.Strict, out var unit), Throws.Exception.TypeOf<AmbiguousUnitException>());
        }

        [Test]
        public void ThermalConductivity_ParseAnyQuantity_AmbiguousSymbols_AppliesResolver()
        {
            Assert.Multiple(() =>
            {
                Assert.Throws<AmbiguousUnitException>(() => Unit.Parse("kcal/(m·h·°C)", CultureInfo.InvariantCulture, ParsingOptions.Strict));
                Assert.Throws<AmbiguousUnitException>(() => Quantity.Parse("1 kcal/(m·h·°C)", CultureInfo.InvariantCulture, ParsingOptions.Strict));
                Assert.That(Unit.Parse("kcal/(m·h·°C)", CultureInfo.InvariantCulture, ParsingOptions.FirstMatch), Is.SameAs(KilocaloriePerMinuteHandDegreeCelsius));
                Assert.That(((IQuantityWithUnit<double>)Quantity.Parse("1 kcal/(m·h·°C)", CultureInfo.InvariantCulture, ParsingOptions.Default with { AmbiguousUnitResolver = new LastCandidateResolver() })).Unit,
                    Is.SameAs(KilocaloriePerHourMeterDegreeCelsius));
            });
        }

        private sealed class LastCandidateResolver : AmbiguousUnitResolver
        {
            public override Preference GetPreferredUnit(string s, IUnit? a, IUnit b) => new(b, true);
        }

        [TestCase("f", "W/(m·K)")]
        [TestCase("af", "W/(m.K)")]
        [TestCase("af*", "W/(m*K)")]
        [TestCase("a", "W.m^-1.K^-1")]
        public void ThermalConductivity_UnitToString_ParsesBack(string format, string expected)
        {
            var formatted = ThermalConductivityUnit.SIBaseUnit.ToString(format, CultureInfo.InvariantCulture);

            Assert.That(formatted, Is.EqualTo(expected));
            Assert.That(ThermalConductivityUnit.Parse(formatted, CultureInfo.InvariantCulture), Is.EqualTo(ThermalConductivityUnit.SIBaseUnit));
        }

        [Test]
        public void ThermalConductivity_UnitName_UsesSingleDenominatorGroup()
        {
            var joulePerSecond = PowerUnit.Parse("J·s⁻¹", CultureInfo.InvariantCulture);

            Assert.Multiple(() =>
            {
                Assert.That(ThermalConductivityUnit.SIBaseUnit.Name, Is.EqualTo("watt per meter Kelvin"));
                Assert.That(ThermalConductivityUnit.Kilo.Watt.Per.Centi.Meter.Kelvin.Name, Is.EqualTo("kilowatt per centimeter Kelvin"));
                Assert.That(ThermalConductivityUnit.CreateFrom(joulePerSecond, LengthUnit.Meter, TemperatureDifferenceUnit.Kelvin).Name, Is.EqualTo("joule per second meter Kelvin"));
            });
        }

        // Sources: NIST SP 811 (1 ft = 0.3048 m, °F interval = 5/9 K), 1 W/(cm·K) = 100 W/(m·K)
        [TestCase(1, "W", "m", "K", 1, "W", "m", "K")]
        [TestCase(1, "W", "cm", "K", 100, "W", "m", "K")]
        [TestCase(1, "kW", "m", "K", 1000, "W", "m", "K")]
        [TestCase(1, "mW", "mm", "K", 1, "W", "m", "K")]
        [TestCase(1, "W", "m", "°C", 1, "W", "m", "K")]
        [TestCase(1, "W", "ft", "°F", 5.905511811023622, "W", "m", "K")]
        public void ThermalConductivity_Conversion_CorrectResult(double valueFrom, string powerFrom, string lengthFrom, string tempFrom, double expectedValue, string powerTo, string lengthTo, string tempTo)
        {
            var from = new ThermalConductivity(valueFrom, ThermalConductivityUnit.CreateFrom(PowerUnit.Parse(powerFrom), LengthUnit.Parse(lengthFrom), TemperatureDifferenceUnit.Parse(tempFrom)));
            var converted = from.ConvertTo(ThermalConductivityUnit.CreateFrom(PowerUnit.Parse(powerTo), LengthUnit.Parse(lengthTo), TemperatureDifferenceUnit.Parse(tempTo)));

            Assert.That(converted.Value, Is.EqualTo(expectedValue).Within(1E-7).Percent);
            Assert.That(from == converted, Is.True);
            Assert.That(converted.ConvertTo(from.Unit).Value, Is.EqualTo(valueFrom).Within(1E-7).Percent);
        }

        [Test]
        public void ThermalConductivity_Arithmetic_CorrectResult()
        {
            var a = ThermalConductivity.Of(10, ThermalConductivityUnit.SIBaseUnit);

            Assert.That((a * 3).Value, Is.EqualTo(30));
            Assert.That((a / 5).Value, Is.EqualTo(2));
            Assert.That((a + ThermalConductivity.Of(5, ThermalConductivityUnit.SIBaseUnit)).Value, Is.EqualTo(15));
        }

        [Test]
        public void ThermalConductivity_Comparison_RespectsUnits()
        {
            var a = ThermalConductivity.Of(1, ThermalConductivityUnit.CreateFrom(PowerUnit.Watt, LengthUnit.Parse("cm"), TemperatureDifferenceUnit.Kelvin));
            var b = ThermalConductivity.Of(1, ThermalConductivityUnit.SIBaseUnit);

            Assert.That(a > b, Is.True);
        }
    }
}
