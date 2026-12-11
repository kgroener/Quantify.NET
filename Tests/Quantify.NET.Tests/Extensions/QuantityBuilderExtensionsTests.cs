using NUnit.Framework;
using Quantify.NET.Extensions.Builders;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base.Composition;

namespace Quantify.NET.Tests.Extensions
{
    public class QuantityBuilderExtensionsTests
    {
        [Test]
        public void DirectUnit_CreatesGenericAndDefaultQuantities()
        {
            Length<double> genericLength = 100d.Meter;
            Length defaultLength = 100d.Meter;

            Assert.That(genericLength, Is.EqualTo(Length<double>.Of(100d, LengthUnit.Meter)));
            Assert.That(defaultLength, Is.EqualTo(Length.Of(100d, LengthUnit.Meter)));
        }

        [Test]
        public void MetricPrefix_CreatesPrefixedQuantity()
        {
            Length length = 100d.Centi.Meter;

            Assert.That(length, Is.EqualTo(Length.Of(100d, LengthUnit.Meter.GetPrefixedUnit(MetricUnitPrefix.Centi))));
        }

        [Test]
        public void SquaredUnit_CreatesArea()
        {
            Area<double> area = 100d.Meter.Squared;
            Area<double> area2 = 100d.Foot.Squared;

            Assert.That(area, Is.EqualTo(Area<double>.Of(100d, AreaUnit.Meter.Squared)));
            Assert.That(area2, Is.EqualTo(Area<double>.Of(100d, AreaUnit.Foot.Squared)));
        }

        [Test]
        public void PerUnit_CreatesVelocityAndAcceleration()
        {
            Velocity<double> velocity = 100d.Meter.Per.Second;
            Acceleration<double> acceleration = 100d.Meter.Per.Second.Squared;

            Assert.That(velocity, Is.EqualTo(Velocity<double>.Of(100d, VelocityUnit.Meter.Per.Second)));
            Assert.That(acceleration, Is.EqualTo(Acceleration<double>.Of(100d, AccelerationUnit.Meter.Per.Second.Squared)));
        }

        [Test]
        public void PrefixedCompositeUnit_CreatesPrefixedVelocityAndAcceleration()
        {
            Velocity<double> velocity = 100d.Kilo.Meter.Per.Second;
            Acceleration<double> acceleration = 100d.Kilo.Meter.Per.Milli.Second.Squared;

            Assert.That(velocity, Is.EqualTo(Velocity<double>.Of(100d, VelocityUnit.Kilo.Meter.Per.Second)));
            Assert.That(acceleration, Is.EqualTo(Acceleration<double>.Of(100d, AccelerationUnit.Kilo.Meter.Per.Milli.Second.Squared)));
        }

        [Test]
        public void PrefixedDenominator_WithHigherPowers_CreatesPrefixedQuantities()
        {
            Jerk<double> jerk = 100d.Meter.Per.Milli.Second.Cubed;
            Snap<double> snap = 100d.Kilo.Meter.Per.Micro.Second.ToTheFourthPower;
            Pop<double> pop = 100d.Meter.Per.Nano.Second.ToTheSixthPower;
            HeatFlux<double> heatFlux = 100d.Kilo.Gram.Per.Milli.Second.Cubed;

            Assert.That(jerk, Is.EqualTo(Jerk<double>.Of(100d, JerkUnit.Meter.Per.Milli.Second.Cubed)));
            Assert.That(snap, Is.EqualTo(Snap<double>.Of(100d, SnapUnit.Kilo.Meter.Per.Micro.Second.ToTheFourthPower)));
            Assert.That(pop, Is.EqualTo(Pop<double>.Of(100d, PopUnit.Meter.Per.Nano.Second.ToTheSixthPower)));
            Assert.That(heatFlux, Is.EqualTo(HeatFlux<double>.Of(100d, HeatFluxUnit.Kilo.Gram.Per.Milli.Second.Cubed)));
        }

        [Test]
        public void PrefixedDenominator_WithCompoundDenominator_CreatesPrefixedDynamicViscosity()
        {
            DynamicViscosity<double> viscosity = 100d.Kilo.Gram.Per.Centi.Meter.Second;

            Assert.That(viscosity, Is.EqualTo(DynamicViscosity<double>.Of(100d, DynamicViscosityUnit.Kilo.Gram.Per.Centi.Meter.Second)));
        }

        [Test]
        public void DeclaredWattHour_AndComposedWattHour_CreateDistinctEnergyUnits()
        {
            Energy declared = 100d.Kilo.WattHour;
            Energy composed = 100d.Kilo.Watt.Hour;
            Energy<double> genericDeclared = 100d.WattHour;
            Energy<double> genericComposed = 100d.Watt.Hour;

            Assert.That(declared.Unit, Is.SameAs(EnergyUnit.Kilo.WattHour));
            Assert.That(composed.Unit, Is.EqualTo(EnergyUnit.Kilo.Watt.Hour));
            Assert.That(genericDeclared.Unit, Is.SameAs(EnergyUnit.WattHour));
            Assert.That(genericComposed.Unit, Is.EqualTo(EnergyUnit.Watt.Hour));
            Assert.That(declared.Value, Is.EqualTo(100d));
            Assert.That(composed.ConvertTo(declared.Unit).Value, Is.EqualTo(100d));
        }

        [Test]
        public void PrefixedGramRoot_CreatesPrefixedQuantities()
        {
            Force<double> force = 100d.Kilo.Gram.Meter.Per.Second.Squared;
            Energy<double> energy = 100d.Milli.Gram.Meter.Squared.Per.Second.Squared;
            Power<double> power = 100d.Kilo.Gram.Meter.Squared.Per.Second.Cubed;
            Pressure<double> pressure = 100d.Kilo.Gram.Per.Meter.Second.Squared;
            Density<double> density = 100d.Kilo.Gram.Per.Meter.Cubed;

            Assert.That(force, Is.EqualTo(Force<double>.Of(100d, ForceUnit.Kilo.Gram.Meter.Per.Second.Squared)));
            Assert.That(energy, Is.EqualTo(Energy<double>.Of(100d, EnergyUnit.Milli.Gram.Meter.Squared.Per.Second.Squared)));
            Assert.That(power, Is.EqualTo(Power<double>.Of(100d, PowerUnit.Kilo.Gram.Meter.Squared.Per.Second.Cubed)));
            Assert.That(pressure, Is.EqualTo(Pressure<double>.Of(100d, PressureUnit.Kilo.Gram.Per.Meter.Second.Squared)));
            Assert.That(density, Is.EqualTo(Density<double>.Of(100d, DensityUnit.Kilo.Gram.Per.Meter.Cubed)));
        }

        [Test]
        public void PerRoot_CreatesReciprocalQuantities()
        {
            Frequency<double> frequency = 100d.Per.Second;
            Curvature<double> curvature = 100d.Per.Meter;
            OpticalPower<double> opticalPower = 100d.Per.Meter;

            Assert.That(frequency, Is.EqualTo(Frequency<double>.Of(100d, FrequencyUnit.Per.Second)));
            Assert.That(curvature, Is.EqualTo(Curvature<double>.Of(100d, CurvatureUnit.Per.Meter)));
            Assert.That(opticalPower, Is.EqualTo(OpticalPower<double>.Of(100d, OpticalPowerUnit.Per.Meter)));
        }

        [Test]
        public void ComposedThermalAndRadiometricUnits_CreateQuantities()
        {
            ThermalConductivity<double> conductivity = 100d.Watt.Per.Milli.Meter.Kelvin;
            SpecificHeatCapacity<double> heatCapacity = 100d.Kilo.Joule.Per.Kelvin.Kilo.Gram;
            ThermalInsulance<double> insulance = 100d.Meter.Squared.Kelvin.Per.Watt;
            Radiance<double> radiance = 100d.Watt.Per.Steradian.Per.Meter.Squared;
            ReactionRate<double> reactionRate = 100d.Mole.Per.Meter.Cubed.Per.Second;

            Assert.That(conductivity, Is.EqualTo(ThermalConductivity<double>.Of(100d, ThermalConductivityUnit.Watt.Per.Milli.Meter.Kelvin)));
            Assert.That(heatCapacity, Is.EqualTo(SpecificHeatCapacity<double>.Of(100d, SpecificHeatCapacityUnit.Kilo.Joule.Per.Kelvin.Kilo.Gram)));
            Assert.That(insulance, Is.EqualTo(ThermalInsulance<double>.Of(100d, ThermalInsulanceUnit.SIBaseUnit)));
            Assert.That(radiance, Is.EqualTo(Radiance<double>.Of(100d, RadianceUnit.SIBaseUnit)));
            Assert.That(reactionRate, Is.EqualTo(ReactionRate<double>.Of(100d, ReactionRateUnit.SIBaseUnit)));
        }

        [Test]
        public void PrefixedElectricAndConcentrationUnits_CreatePrefixedQuantities()
        {
            Capacitance<double> capacitance = 100d.Micro.Farad;
            ElectricCharge<double> charge = 100d.Milli.Coulomb;
            ElectricCharge<double> chargeFromCurrent = 100d.Milli.Ampere.Second;
            Voltage<double> voltage = 100d.Kilo.Volt;
            ElectricPotential<double> potential = 100d.Kilo.Volt;
            ElectricPotentialDifference<double> potentialDifference = 100d.Milli.Volt;
            VolumeConcentration<double> concentration = 100d.Centi.Meter.Cubed.Per.Meter.Cubed;

            Assert.That(capacitance, Is.EqualTo(Capacitance<double>.Of(100d, CapacitanceUnit.Micro.Farad)));
            Assert.That(charge, Is.EqualTo(ElectricCharge<double>.Of(100d, ElectricChargeUnit.Milli.Coulomb)));
            Assert.That(chargeFromCurrent, Is.EqualTo(ElectricCharge<double>.Of(100d, ElectricChargeUnit.Milli.Ampere.Second)));
            Assert.That(voltage, Is.EqualTo(Voltage<double>.Of(100d, VoltageUnit.Kilo.Volt)));
            Assert.That(potential, Is.EqualTo(ElectricPotential<double>.Of(100d, ElectricPotentialUnit.Kilo.Volt)));
            Assert.That(potentialDifference, Is.EqualTo(ElectricPotentialDifference<double>.Of(100d, ElectricPotentialDifferenceUnit.Milli.Volt)));
            Assert.That(concentration, Is.EqualTo(VolumeConcentration<double>.Of(100d, VolumeConcentrationUnit.Centi.Meter.Cubed.Per.Meter.Cubed)));
        }

        [Test]
        public void CubedUnit_CreatesVolume()
        {
            Volume<double> volume = 100d.Meter.Cubed;

            Assert.That(volume, Is.EqualTo(Volume<double>.Of(100d, VolumeUnit.Meter.Cubed)));
        }

        [Test]
        public void SourceDeclaredCompositeBuilders_CreateQuantities()
        {
            Area<double> area = 100d.Foot.Squared;
            Volume<double> volume = 100d.Foot.Cubed;
            SolidAngle<double> solidAngle = 100d.Degree.Squared;
            Area<double> prefixedArea = 100d.Kilo.Parsec.Squared;
            Volume<double> prefixedVolume = 100d.Kilo.Parsec.Cubed;

            Assert.Multiple(() =>
            {
                Assert.That(area, Is.EqualTo(Area<double>.Of(100d, AreaUnit.Foot.Squared)));
                Assert.That(volume, Is.EqualTo(Volume<double>.Of(100d, VolumeUnit.Foot.Cubed)));
                Assert.That(solidAngle, Is.EqualTo(SolidAngle<double>.Of(100d, SolidAngleUnit.Degree.Squared)));
                Assert.That(prefixedArea, Is.EqualTo(Area<double>.Of(100d, AreaUnit.Kilo.Parsec.Squared)));
                Assert.That(prefixedVolume, Is.EqualTo(Volume<double>.Of(100d, VolumeUnit.Kilo.Parsec.Cubed)));
            });
        }
    }
}
