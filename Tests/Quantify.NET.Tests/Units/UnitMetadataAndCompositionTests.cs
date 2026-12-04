using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Tests.Units
{
    public class UnitMetadataAndCompositionTests
    {
        [Test]
        public void EnumerateUnits_IncludesSingleComponentCompositeUnits()
        {
            Assert.Multiple(() =>
            {
                Assert.That(AreaUnit.EnumerateUnits().Take(1000), Does.Contain(AreaUnit.CreateFrom(LengthUnit.Meter)));
                Assert.That(AreaUnit.EnumerateUnits().Take(1000), Does.Contain(AreaUnit.CreateFrom(LengthUnit.Kilo.Meter)));
                Assert.That(AreaUnit.EnumerateUnits().Take(1000), Does.Contain(AreaUnit.CreateFrom(LengthUnit.Foot)));
                Assert.That(VolumeUnit.EnumerateUnits().Take(1000), Does.Contain(VolumeUnit.CreateFrom(LengthUnit.Centi.Meter)));
                Assert.That(FrequencyUnit.EnumerateUnits().Take(1000), Does.Contain(FrequencyUnit.CreateFrom(TimeUnit.Minute)));
                Assert.That(SolidAngleUnit.EnumerateUnits().Take(1000), Does.Contain(SolidAngleUnit.CreateFrom(AngleUnit.Degree)));
                Assert.That(OpticalPowerUnit.EnumerateUnits().Take(1000), Does.Contain(OpticalPowerUnit.CreateFrom(LengthUnit.Meter)));
            });
        }

        [Test]
        public void Metadata_ExposesRuntimeUnitInformation()
        {
            var metadata = LengthUnit.Meter.Metadata;

            Assert.Multiple(() =>
            {
                Assert.That(metadata, Is.SameAs(LengthUnit.Foot.Metadata));
                Assert.That(metadata.UnitType, Is.EqualTo(typeof(LengthUnit)));
                Assert.That(metadata.SIBaseUnit, Is.SameAs(LengthUnit.SIBaseUnit));
                Assert.That(metadata.BaseUnit, Is.SameAs(LengthUnit.BaseUnit));
                Assert.That(metadata.Dimensions, Is.EqualTo(LengthUnit.Dimensions));
                Assert.That(metadata.Units, Does.Contain(LengthUnit.Meter));
            });
        }

        [Test]
        public void FluentSIBaseUnits_MatchComposedUnits()
        {
            Assert.Multiple(() =>
            {
                Assert.That(PressureGradientUnit.SIBaseUnit, Is.EqualTo(PressureGradientUnit.CreateFrom(PressureUnit.Pascal, LengthUnit.Meter)));
                Assert.That(TemperatureGradientUnit.SIBaseUnit, Is.EqualTo(TemperatureGradientUnit.CreateFrom(TemperatureDifferenceUnit.Kelvin, LengthUnit.Meter)));
                Assert.That(ThermalResistanceUnit.SIBaseUnit, Is.EqualTo(ThermalResistanceUnit.CreateFrom(TemperatureDifferenceUnit.Kelvin, PowerUnit.Watt)));
                Assert.That(RadiantIntensityUnit.SIBaseUnit, Is.EqualTo(RadiantIntensityUnit.CreateFrom(PowerUnit.Watt, SolidAngleUnit.Steradian)));
                Assert.That(ThermalConductivityUnit.SIBaseUnit, Is.EqualTo(ThermalConductivityUnit.CreateFrom(PowerUnit.Watt, LengthUnit.Meter, TemperatureDifferenceUnit.Kelvin)));
                Assert.That(ThermalResistivityUnit.SIBaseUnit, Is.EqualTo(ThermalResistivityUnit.CreateFrom(TemperatureDifferenceUnit.Kelvin, LengthUnit.Meter, PowerUnit.Watt)));
                Assert.That(ThermalInsulanceUnit.SIBaseUnit, Is.EqualTo(ThermalInsulanceUnit.CreateFrom(LengthUnit.Meter, TemperatureDifferenceUnit.Kelvin, PowerUnit.Watt)));
                Assert.That(SpecificHeatCapacityUnit.SIBaseUnit, Is.EqualTo(SpecificHeatCapacityUnit.CreateFrom(HeatUnit.Joule, TemperatureDifferenceUnit.Kelvin, MassUnit.SIBaseUnit)));
                Assert.That(ReactionRateUnit.SIBaseUnit, Is.EqualTo(ReactionRateUnit.CreateFrom(AmountOfSubstanceUnit.Mole, LengthUnit.Meter, TimeUnit.Second)));
                Assert.That(RadianceUnit.SIBaseUnit, Is.EqualTo(RadianceUnit.CreateFrom(PowerUnit.Watt, SolidAngleUnit.Steradian, LengthUnit.Meter)));
            });
        }

        [Test]
        public void PrefixedElectricAndConcentrationUnits_ComposeCorrectly()
        {
            Assert.Multiple(() =>
            {
                Assert.That(CapacitanceUnit.Nano.Farad.Abbreviation, Is.EqualTo("nF"));
                Assert.That(ElectricChargeUnit.Milli.Coulomb.Abbreviation, Is.EqualTo("mC"));
                Assert.That(ElectricChargeUnit.Milli.Ampere.Hour.Abbreviation, Is.EqualTo("mA·h"));
                Assert.That(VoltageUnit.Kilo.Volt.Abbreviation, Is.EqualTo("kV"));
                Assert.That(ElectricPotentialUnit.Kilo.Volt.Abbreviation, Is.EqualTo("kV"));
                Assert.That(ElectricPotentialDifferenceUnit.Milli.Volt.Abbreviation, Is.EqualTo("mV"));

                Assert.That(ElectricChargeUnit.Milli.Ampere.Hour.Convert(1d, ElectricChargeUnit.Coulomb), Is.EqualTo(3.6d).Within(1e-12));
                Assert.That(CapacitanceUnit.Micro.Coulomb.Per.Volt.Convert(1d, CapacitanceUnit.Farad), Is.EqualTo(1e-6d).Within(1e-18));
                Assert.That(CapacitanceUnit.Milli.Ampere.Squared.Second.ToTheFourthPower.Per.Kilo.Gram.Meter.Squared.Convert(1d, CapacitanceUnit.Farad), Is.EqualTo(1e-6d).Within(1e-18));
                Assert.That(VolumeConcentrationUnit.Milli.Liter.Per.Liter.Convert(1d, VolumeConcentrationUnit.SIBaseUnit), Is.EqualTo(1e-3d).Within(1e-15));
                Assert.That(VolumeConcentrationUnit.Centi.Meter.Cubed.Per.Meter.Cubed.Convert(1d, VolumeConcentrationUnit.SIBaseUnit), Is.EqualTo(1e-6d).Within(1e-18));
            });
        }

        [Test]
        public void AllUnits_ReturnsImmutableCatalog()
        {
            var units = (IList)LengthUnit.RegisteredUnits;

            Assert.That(units.IsReadOnly, Is.True);
            Assert.Throws<NotSupportedException>(() => units.Add(LengthUnit.Meter));
        }

        [Test]
        public void Components_DescribeComposedAndAtomicUnits()
        {
            var composed = ForceUnit.CreateFrom(MassUnit.Kilo.Gram, AccelerationUnit.Meter.Per.Second.Squared);

            Assert.Multiple(() =>
            {
                Assert.That(composed.IsComposite, Is.True);
                Assert.That(composed.Components, Is.EqualTo(new IUnit[] { MassUnit.Kilo.Gram, LengthUnit.Meter, TimeUnit.Second }));
                Assert.That(composed.TryGetComponents(out var components), Is.True);
                Assert.That(components, Is.EqualTo(composed.Components));
                Assert.That(((IList)components!).IsReadOnly, Is.True);
                Assert.Throws<NotSupportedException>(() => ((IList)components).Add(LengthUnit.Meter));

                Assert.That(LengthUnit.Meter.IsComposite, Is.False);
                Assert.That(LengthUnit.Meter.Components, Is.EqualTo(new IUnit[] { LengthUnit.Meter }));
                Assert.That(LengthUnit.Meter.TryGetComponents(out _), Is.False);
            });
        }

        [Test]
        public void CompositeFactories_AreAvailableThroughGenericConstraints()
        {
            var forceFromAcceleration = Compose<ForceUnit, MassUnit, AccelerationUnit>(MassUnit.Kilo.Gram, AccelerationUnit.Meter.Per.Second.Squared);
            var forceFromBaseUnits = Compose<ForceUnit, MassUnit, LengthUnit, TimeUnit>(MassUnit.Kilo.Gram, LengthUnit.Meter, TimeUnit.Second);
            var centrifugalForce = Compose<CentrifugalForceUnit, MassUnit, LengthUnit, AngleUnit, TimeUnit>(MassUnit.Kilo.Gram, LengthUnit.Meter, AngleUnit.Radian, TimeUnit.Second);

            Assert.Multiple(() =>
            {
                Assert.That(forceFromAcceleration, Is.SameAs(ForceUnit.CreateFrom(MassUnit.Kilo.Gram, AccelerationUnit.Meter.Per.Second.Squared)));
                Assert.That(forceFromBaseUnits, Is.SameAs(ForceUnit.CreateFrom(MassUnit.Kilo.Gram, LengthUnit.Meter, TimeUnit.Second)));
                Assert.That(centrifugalForce, Is.SameAs(CentrifugalForceUnit.CreateFrom(MassUnit.Kilo.Gram, LengthUnit.Meter, AngleUnit.Radian, TimeUnit.Second)));
            });
        }

        [TestCaseSource(nameof(GetUnitTypes))]
        public void GeneratedCompositions_MatchImplementedCompositeUnitInterfaces(Type unitType)
        {
            string[] expected = unitType.GetInterfaces()
                .Where(i => i.IsGenericType &&
                            CompositeTypes.Contains(i.GetGenericTypeDefinition()) &&
                            !i.GetGenericArguments().Any(t => t == unitType || (t.IsGenericType && Constants.IntermediateTypes.Contains(t.GetGenericTypeDefinition()))))
                .Select(i => string.Join(", ", i.GetGenericArguments().Select(t => t.Name)))
                .ToArray();

            var actual = ((IEnumerable<Type[]>)typeof(UnitMetadataAndCompositionTests)
                    .GetMethod(nameof(GetCompositionTypes), BindingFlags.NonPublic | BindingFlags.Static)!
                    .MakeGenericMethod(unitType)
                    .Invoke(null, null)!)
                .Select(types => string.Join(", ", types.Select(t => t.Name)))
                .ToArray();

            Assert.That(actual, Is.EquivalentTo(expected));
        }

        [Test]
        public void EnumerateUnits_IncludesCompositeUnitsOfHandWrittenUnits()
        {
            Assert.That(VelocityUnit.EnumerateUnits().Take(1000), Does.Contain(VelocityUnit.CreateFrom(LengthUnit.Kilo.Meter, TimeUnit.Second)));
        }

        [Test]
        public void IsSI_RecognizesExactlyOneSiBaseDimension()
        {
            Assert.Multiple(() =>
            {
                Assert.That(LengthUnit.Dimensions.IsSI(), Is.True);
                Assert.That(TemperatureUnit.Dimensions.IsSI(), Is.True);
                Assert.That(AmountOfSubstanceUnit.Dimensions.IsSI(), Is.True);
                Assert.That(default(Dimensions).IsSI(), Is.False);
                Assert.That(AngleUnit.Dimensions.IsSI(), Is.False);
                Assert.That(AccelerationUnit.Dimensions.IsSI(), Is.False);
            });
        }

        private static readonly Type[] CompositeTypes = [typeof(ICompositeUnit<,>), typeof(ICompositeUnit<,,>), typeof(ICompositeUnit<,,,>)];

        public static IEnumerable<TestCaseData> GetUnitTypes()
        {
            foreach (var unitType in typeof(Unit<>).Assembly.GetTypes())
            {
                if (unitType.IsAbstract || unitType.IsGenericType ||
                    !unitType.GetInterfaces().Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IUnitMetadata<>) && i.GetGenericArguments()[0] == unitType))
                {
                    continue;
                }

                yield return new TestCaseData(unitType).SetName($"{nameof(GeneratedCompositions_MatchImplementedCompositeUnitInterfaces)} {unitType.Name}");
            }
        }

        private static IEnumerable<Type[]> GetCompositionTypes<TUnit>()
            where TUnit : IUnitMetadata<TUnit>
        {
            return TUnit.GetCompositions().Select(c => c.Components.Select(component => component.UnitType).ToArray());
        }

        private static TComposite Compose<TComposite, TUnit1, TUnit2>(TUnit1 unit1, TUnit2 unit2)
            where TComposite : class, ICompositeUnit<TUnit1, TUnit2>
        {
            return (TComposite)TComposite.CreateFrom(unit1, unit2);
        }

        private static TComposite Compose<TComposite, TUnit1, TUnit2, TUnit3>(TUnit1 unit1, TUnit2 unit2, TUnit3 unit3)
            where TComposite : class, ICompositeUnit<TUnit1, TUnit2, TUnit3>
        {
            return (TComposite)TComposite.CreateFrom(unit1, unit2, unit3);
        }

        private static TComposite Compose<TComposite, TUnit1, TUnit2, TUnit3, TUnit4>(TUnit1 unit1, TUnit2 unit2, TUnit3 unit3, TUnit4 unit4)
            where TComposite : class, ICompositeUnit<TUnit1, TUnit2, TUnit3, TUnit4>
        {
            return (TComposite)TComposite.CreateFrom(unit1, unit2, unit3, unit4);
        }
    }
}
