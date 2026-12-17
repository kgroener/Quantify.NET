using System;
using System.Globalization;
using System.Linq;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using NUnit.Framework;
using Quantify.NET.Numerics;

namespace Quantify.NET.Tests.Units
{
    public class EnergyUnitTests
    {
        [Test]
        public void CreateEnergyUnitFromMassLengthTime()
        {
            // Arrange
            var mass = MassUnit.Kilo.Gram;
            var length = LengthUnit.Meter;
            var time = TimeUnit.Second;

            // Act
            var energyUnit = EnergyUnit.CreateFrom(mass, length, time);

            // Assert
            Assert.That(energyUnit.Abbreviation, Is.EqualTo("kg·m²·s⁻²"));
            Assert.That(energyUnit.Name, Is.EqualTo("kilogram meter squared per second squared"));
            Assert.That(energyUnit.FactorToBase, Is.EqualTo(Rational128.One));
        }

        [Test]
        public void CreateEnergyUnitFromForceLength()
        {
            // Arrange
            var force = ForceUnit.Newton;
            var length = LengthUnit.Meter;

            // Act
            var energyUnit = EnergyUnit.CreateFrom(force, length);

            // Assert
            Assert.That(energyUnit.Abbreviation, Is.EqualTo("N·m"));
            Assert.That(energyUnit.Name, Is.EqualTo("newton meter"));
            Assert.That(energyUnit.FactorToBase, Is.EqualTo(Rational128.One));
        }
       
        [Test]
        public void SIBaseUnitProperties()
        {
            // Arrange & Act
            var siBaseUnit = EnergyUnit.SIBaseUnit;

            // Assert
            Assert.That(siBaseUnit.Abbreviation, Is.EqualTo("kg·m²·s⁻²"));
            Assert.That(siBaseUnit.Name, Is.EqualTo("kilogram meter squared per second squared"));
            Assert.That(siBaseUnit.FactorToBase, Is.EqualTo(Rational128.One));
        }

        [Test]
        public void CompositionBuilder_BuildBaseUnit_Correct()
        {
            // Arrange & Act
            var unit = EnergyUnit.Kilo.Joule;

            // Assert
            Assert.That(unit.Abbreviation, Is.EqualTo("kJ"));
            Assert.That(unit.Name, Is.EqualTo("kilojoule"));
            Assert.That(unit.FactorToBase, Is.EqualTo(new Rational128(1000)));
        }

        [Test]
        public void CompositionBuilder_BuildFromSIUnits_Correct()
        {
            // Arrange & Act
            var unit = EnergyUnit.Kilo.Gram.Milli.Meter.Squared.Per.Centi.Second.Squared;

            // Assert
            Assert.That(unit.Abbreviation, Is.EqualTo("kg·mm²·cs⁻²"));
            Assert.That(unit.Name, Is.EqualTo("kilogram millimeter squared per centisecond squared"));
        }

        [Test]
        public void CompositionBuilder_BuildFromPrefixedForceUnits_Correct()
        {
            // Arrange & Act
            var unit = EnergyUnit.Pico.Sthène.Meter;

            // Assert
            Assert.That(unit.Abbreviation, Is.EqualTo("psn·m"));
            Assert.That(unit.Name, Is.EqualTo("picosthène meter"));
        }

        [Test]
        public void CompositionBuilder_BuildFromForceUnits_Correct()
        {
            // Arrange & Act
            var unit = EnergyUnit.TonForce.AstronomicalUnit;

            // Assert
            Assert.That(unit.Abbreviation, Is.EqualTo("tf·AU"));
            Assert.That(unit.Name, Is.EqualTo("ton-force astronomical unit"));
        }

        [Test]
        public void CreateEnergyUnitFromPowerTime()
        {
            // Act
            var energyUnit = EnergyUnit.CreateFrom(PowerUnit.Kilo.Watt, TimeUnit.Hour);

            // Assert
            Assert.That(energyUnit.Abbreviation, Is.EqualTo("kW·h"));
            Assert.That(energyUnit.Name, Is.EqualTo("kilowatt hour"));
            Assert.That(energyUnit.FactorToBase, Is.EqualTo(new Rational128(3600000)));
        }

        [Test]
        public void CreateEnergyUnitFromPowerTime_SameComponents_ReturnsSameInstance()
        {
            var first = EnergyUnit.CreateFrom(PowerUnit.Watt, TimeUnit.Hour);
            var second = EnergyUnit.CreateFrom(PowerUnit.Watt, TimeUnit.Hour);

            Assert.That(second, Is.SameAs(first));
        }

        // Exact by definition: 1 W·s = 1 J, 1 h = 3600 s, 1 hp = 23303121/31250 W (NIST SP 811: 1 hp·h ≈ 2.684520 MJ),
        // 1 hpₘ = 735.49875 W, 1 hpₑ = 746 W.
        [TestCase("W·s", "1")]
        [TestCase("W·h", "3600")]
        [TestCase("kW·h", "3600000")]
        [TestCase("MW·h", "3600000000")]
        [TestCase("GW·h", "3600000000000")]
        [TestCase("TW·h", "3600000000000000")]
        [TestCase("mW·h", "3.6")]
        [TestCase("W·ms", "0.001")]
        [TestCase("kW·s", "1000")]
        [TestCase("kW·d", "86400000")]
        [TestCase("W·yr", "31536000")]
        [TestCase("hp·h", "2684519.5392")]
        [TestCase("hp·m", "44741.99232")]
        [TestCase("hpₘ·h", "2647795.5")]
        [TestCase("hpₑ·h", "2685600")]
        public void ParsePowerTime_HasExactFactorToJoule(string unit, string expectedJoule)
        {
            var parsed = EnergyUnit.Parse(unit, CultureInfo.InvariantCulture);

            Assert.That(parsed.Abbreviation, Is.EqualTo(unit));
            Assert.That(parsed.FactorToBase, Is.EqualTo(Rational128.Parse(expectedJoule, CultureInfo.InvariantCulture)));
        }

        [TestCase("kW·h")]
        [TestCase("kW*h")]
        [TestCase("kW.h")]
        [TestCase("kW×h")]
        [TestCase(" kW · h ")]
        public void ParseKilowattHour_NotationVariants_AreEquivalent(string unit)
        {
            var parsed = EnergyUnit.Parse(unit, CultureInfo.InvariantCulture);

            Assert.That(parsed, Is.EqualTo(EnergyUnit.CreateFrom(PowerUnit.Kilo.Watt, TimeUnit.Hour)));
        }

        [Test]
        public void CreateFromAllPowerAndTimeUnits_RoundTripsThroughParse()
        {
            // dBm is logarithmic and cannot be part of a composite unit.
            // Aliases containing '.' (e.g. 'к.с.') are excluded: the composite parser treats '.' as a separator for any composite unit.
            var powerUnits = PowerUnit.RegisteredUnits
                .Where(p => p != PowerUnit.DecibelMilliwatt && !p.Abbreviation.Contains('.'))
                .ToArray();

            Assert.That(powerUnits, Is.Not.Empty);
            Assert.Multiple(() =>
            {
                foreach (var power in powerUnits)
                {
                    foreach (var time in TimeUnit.RegisteredUnits)
                    {
                        var unit = EnergyUnit.CreateFrom(power, time);

                        Assert.That(EnergyUnit.TryParse(unit.ToString(), CultureInfo.InvariantCulture, out var parsed), Is.True, unit.ToString());
                        Assert.That(parsed, Is.EqualTo(unit), unit.ToString());
                    }
                }
            });
        }

        [TestCase("kW·h", "kW", "h")]
        [TestCase("W·s", "W", "s")]
        [TestCase("hp·h", "hp", "h")]
        [TestCase("MW·d", "MW", "d")]
        public void ParsedPowerTime_TryGetComponents_ReturnsPowerAndTime(string unit, string expectedPower, string expectedTime)
        {
            var parsed = EnergyUnit.Parse(unit, CultureInfo.InvariantCulture);

            Assert.That(parsed.TryGetComponents(out PowerUnit power, out TimeUnit time), Is.True);
            Assert.That(power.Abbreviation, Is.EqualTo(expectedPower));
            Assert.That(time.Abbreviation, Is.EqualTo(expectedTime));
            Assert.That(parsed.TryGetComponents(out ForceUnit _, out LengthUnit _), Is.False);
        }

        [Test]
        public void ForceLength_IsNotMistakenForPowerTime()
        {
            // 'm' is both the meter (length) and the minute (time) abbreviation
            var newtonMeter = EnergyUnit.Parse("N·m", CultureInfo.InvariantCulture);
            var wattMinute = EnergyUnit.Parse("W·m", CultureInfo.InvariantCulture);

            Assert.That(newtonMeter, Is.EqualTo(EnergyUnit.CreateFrom(ForceUnit.Newton, LengthUnit.Meter)));
            Assert.That(newtonMeter.TryGetComponents(out PowerUnit _, out TimeUnit _), Is.False);
            Assert.That(wattMinute, Is.EqualTo(EnergyUnit.CreateFrom(PowerUnit.Watt, TimeUnit.Minute)));
            Assert.That(wattMinute.FactorToBase, Is.EqualTo(new Rational128(60)));
        }

        [Test]
        public void CreateFromComposedPowerAndTime_Correct()
        {
            var unit = EnergyUnit.CreateFrom(PowerUnit.CreateFrom(MassUnit.Kilo.Gram, LengthUnit.Meter, TimeUnit.Second), TimeUnit.Hour);

            Assert.That(unit.Abbreviation, Is.EqualTo("kg·m²·s⁻³·h"));
            Assert.That(unit.FactorToBase, Is.EqualTo(new Rational128(3600)));
        }

        [TestCase("hp·h", "h")]
        [TestCase("hp·m", "m")]
        public void HorsepowerTime_IsPreferredOverHectopondLength(string unit, string expectedTime)
        {
            // 'hp' is also the hectopond (force) and 'h'/'m' are also the hand/meter (length) abbreviations
            var parsed = EnergyUnit.Parse(unit, CultureInfo.InvariantCulture);

            Assert.That(parsed.TryGetComponents(out PowerUnit power, out TimeUnit time), Is.True);
            Assert.That(power, Is.EqualTo(PowerUnit.Horsepower));
            Assert.That(time.Abbreviation, Is.EqualTo(expectedTime));
            Assert.That(parsed, Is.EqualTo(EnergyUnit.CreateFrom(PowerUnit.Horsepower, time)));
        }

        [Test]
        public void MassLengthTime_IsNotMistakenForPowerTime()
        {
            var parsed = EnergyUnit.Parse("kg·m²·s⁻²", CultureInfo.InvariantCulture);

            Assert.That(parsed, Is.EqualTo(EnergyUnit.SIBaseUnit));
            Assert.That(parsed.TryGetComponents(out MassUnit mass, out LengthUnit length, out TimeUnit time), Is.True);
            Assert.That(parsed.TryGetComponents(out PowerUnit power, out TimeUnit time2), Is.False);
        }

        [Test]
        public void CompositionBuilder_BuildFromPowerUnits_Correct()
        {
            // Arrange & Act
            var unit = EnergyUnit.Watt.Hour;

            // Assert
            Assert.That(unit.Abbreviation, Is.EqualTo("W·h"));
            Assert.That(unit.Name, Is.EqualTo("watt hour"));
            Assert.That(unit.FactorToBase, Is.EqualTo(new Rational128(3600)));
        }

        [Test]
        public void CompositionBuilder_BuildFromPrefixedPowerUnits_Correct()
        {
            // Arrange & Act
            var unit = EnergyUnit.Kilo.Watt.Hour;

            // Assert
            Assert.That(unit.Abbreviation, Is.EqualTo("kW·h"));
            Assert.That(unit.Name, Is.EqualTo("kilowatt hour"));
            Assert.That(unit, Is.EqualTo(EnergyUnit.CreateFrom(PowerUnit.Kilo.Watt, TimeUnit.Hour)));
        }

        [Test]
        public void CompositionBuilder_BuildFromPowerAndPrefixedTimeUnits_Correct()
        {
            var unit = EnergyUnit.Mega.Watt.Milli.Second;

            Assert.That(unit.Abbreviation, Is.EqualTo("MW·ms"));
            Assert.That(unit.FactorToBase, Is.EqualTo(new Rational128(1000)));
        }

        [Test]
        public void CompositionBuilder_BuildFromHorsepowerUnits_Correct()
        {
            Assert.That(EnergyUnit.Horsepower.Hour.Abbreviation, Is.EqualTo("hp·h"));
            Assert.That(EnergyUnit.MetricHorsepower.Hour.Abbreviation, Is.EqualTo("hpₘ·h"));
            Assert.That(EnergyUnit.ElectricHorsepower.Hour.Abbreviation, Is.EqualTo("hpₑ·h"));
            Assert.That(EnergyUnit.ElectricHorsepower.Hour.FactorToBase, Is.EqualTo(new Rational128(2685600)));
        }

        [Test]
        public void Energy_ParseQuantity_KilowattHour()
        {
            var energy = Energy.Parse("1.5 kW·h", CultureInfo.InvariantCulture);

            Assert.That(energy.Value, Is.EqualTo(1.5));
            Assert.That(energy.Unit, Is.EqualTo(EnergyUnit.Kilo.Watt.Hour));
            Assert.That(energy.ConvertTo(EnergyUnit.Joule).Value, Is.EqualTo(5400000).Within(1e-9).Percent);
            Assert.That(energy.ConvertTo(EnergyUnit.Kilo.Calorie).Value, Is.EqualTo(5400000 / 4184d).Within(1e-9).Percent);
        }

        [Test]
        public void Energy_KilowattHour_ConvertsToWattSecond()
        {
            var energy = new Energy(2, EnergyUnit.Kilo.Watt.Hour);

            Assert.That(energy.ConvertTo(EnergyUnit.Watt.Second).Value, Is.EqualTo(7200000).Within(1e-9).Percent);
            Assert.That(energy.ConvertTo(EnergyUnit.Mega.Joule).Value, Is.EqualTo(7.2).Within(1e-9).Percent);
        }

        [Test]
        public void WattHour_Properties()
        {
            Assert.That(EnergyUnit.WattHour.Abbreviation, Is.EqualTo("Wh"));
            Assert.That(EnergyUnit.WattHour.Name, Is.EqualTo("watt-hour"));
            Assert.That(EnergyUnit.WattHour.FactorToBase, Is.EqualTo(new Rational128(3600)));
        }

        [Test]
        public void PrefixedWattHour_Properties()
        {
            Assert.That(EnergyUnit.Kilo.WattHour.Abbreviation, Is.EqualTo("kWh"));
            Assert.That(EnergyUnit.Kilo.WattHour.Name, Is.EqualTo("kilowatt-hour"));
            Assert.That(EnergyUnit.Mega.WattHour.Abbreviation, Is.EqualTo("MWh"));
            Assert.That(EnergyUnit.Mega.WattHour.Name, Is.EqualTo("megawatt-hour"));
            Assert.That(EnergyUnit.Milli.WattHour.Abbreviation, Is.EqualTo("mWh"));
            Assert.That(EnergyUnit.Milli.WattHour.Name, Is.EqualTo("milliwatt-hour"));
        }

        [TestCase("Wh", "3600")]
        [TestCase("kWh", "3600000")]
        [TestCase("MWh", "3600000000")]
        [TestCase("GWh", "3600000000000")]
        [TestCase("TWh", "3600000000000000")]
        [TestCase("PWh", "3600000000000000000")]
        [TestCase("hWh", "360000")]
        [TestCase("daWh", "36000")]
        [TestCase("mWh", "3.6")]
        [TestCase("µWh", "0.0036")]
        [TestCase("nWh", "0.0000036")]
        public void ParsePrefixedWattHour_HasExactFactorToJoule(string unit, string expectedJoule)
        {
            var parsed = EnergyUnit.Parse(unit, CultureInfo.InvariantCulture);

            Assert.That(parsed.Abbreviation, Is.EqualTo(unit));
            Assert.That(parsed.FactorToBase, Is.EqualTo(Rational128.Parse(expectedJoule, CultureInfo.InvariantCulture)));
        }

        [Test]
        public void ParseWattHour_ReturnsDeclaredInstances()
        {
            Assert.That(EnergyUnit.Parse("Wh", CultureInfo.InvariantCulture), Is.SameAs(EnergyUnit.WattHour));
            Assert.That(EnergyUnit.Parse("kWh", CultureInfo.InvariantCulture), Is.SameAs(EnergyUnit.Kilo.WattHour));
            Assert.That(EnergyUnit.Parse("MWh", CultureInfo.InvariantCulture), Is.SameAs(EnergyUnit.Mega.WattHour));
        }

        [Test]
        public void WattHour_IsDistinctFromButEquivalentToComposedWattHour()
        {
            var declared = EnergyUnit.Kilo.WattHour;
            var composed = EnergyUnit.Kilo.Watt.Hour;

            Assert.That(declared, Is.Not.EqualTo(composed));
            Assert.That(declared.Abbreviation, Is.EqualTo("kWh"));
            Assert.That(composed.Abbreviation, Is.EqualTo("kW·h"));
            Assert.That(declared.FactorToBase, Is.EqualTo(composed.FactorToBase));
            Assert.That(new Energy(1, declared).ConvertTo(composed).Value, Is.EqualTo(1));
            Assert.That(new Energy(1, composed).ConvertTo(declared).Value, Is.EqualTo(1));
        }

        [TestCase(1, "kWh", 1000, "Wh")]
        [TestCase(1, "MWh", 1000, "kWh")]
        [TestCase(1, "kWh", 3.6, "MJ")]
        [TestCase(1, "Wh", 3600, "J")]
        [TestCase(1, "mWh", 3.6, "J")]
        [TestCase(1, "kWh", 1, "kW·h")]
        [TestCase(1, "Wh", 60, "W·m")]
        [TestCase(1000, "kcal", 1.1622222222222223, "kWh")]
        public void WattHour_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Energy(valueFrom, (EnergyUnit)unitFrom);
            var convertedTo = from.ConvertTo((EnergyUnit)unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);
            Assert.That(convertedTo.ConvertTo((EnergyUnit)unitFrom).Value, Is.EqualTo(valueFrom).Within(1).Ulps);
        }

        [Test]
        public void Energy_ParseQuantity_DeclaredKilowattHour()
        {
            var energy = Energy.Parse("2.5 kWh", CultureInfo.InvariantCulture);

            Assert.That(energy.Value, Is.EqualTo(2.5));
            Assert.That(energy.Unit, Is.SameAs(EnergyUnit.Kilo.WattHour));
            Assert.That(energy.ConvertTo(EnergyUnit.Mega.Joule).Value, Is.EqualTo(9).Within(1).Ulps);
        }

        [Test]
        public void WattHour_InComposedUnits_HasExactFactor()
        {
            Assert.Multiple(() =>
            {
                Assert.That(PowerUnit.WattHour.Per.Hour.FactorToBase, Is.EqualTo(new Rational128(1)));
                Assert.That(PowerUnit.Kilo.WattHour.Per.Hour.FactorToBase, Is.EqualTo(new Rational128(1000)));
                Assert.That(PowerUnit.Parse("kWh/h", CultureInfo.InvariantCulture).FactorToBase, Is.EqualTo(new Rational128(1000)));
                Assert.That(PowerUnit.Parse("Wh/s", CultureInfo.InvariantCulture).FactorToBase, Is.EqualTo(new Rational128(3600)));
                Assert.That(AbsorbedDoseUnit.Parse("Wh/kg", CultureInfo.InvariantCulture).FactorToBase, Is.EqualTo(new Rational128(3600)));
                Assert.That(EnergyDensityUnit.Parse("kWh/m³", CultureInfo.InvariantCulture).FactorToBase, Is.EqualTo(new Rational128(3600000)));
                Assert.That(MolarEnergyUnit.Parse("kWh/mol", CultureInfo.InvariantCulture).FactorToBase, Is.EqualTo(new Rational128(3600000)));
            });
        }
    }
}
