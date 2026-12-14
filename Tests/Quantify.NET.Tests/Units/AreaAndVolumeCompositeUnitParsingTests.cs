using System;
using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Tests.Units
{
    /// <summary>
    /// Regression tests for composite units with an area or volume component (e.g. gf/cm², W/cm², g/cm³).
    /// The unit created from the component factories must be the same unit that is obtained by parsing,
    /// and its abbreviation must parse back to the same unit.
    /// </summary>
    public class AreaAndVolumeCompositeUnitParsingTests
    {
        private static readonly AreaUnit SquareCentimeter = AreaUnit.CreateFrom(LengthUnit.Centi.Meter);
        private static readonly AreaUnit SquareMeter = AreaUnit.CreateFrom(LengthUnit.Meter);
        private static readonly AreaUnit SquareInch = AreaUnit.CreateFrom(LengthUnit.Inch);
        private static readonly VolumeUnit CubicCentimeter = VolumeUnit.CreateFrom(LengthUnit.Centi.Meter);
        private static readonly VolumeUnit CubicFoot = VolumeUnit.CreateFrom(LengthUnit.Foot);

        private static IEnumerable<TestCaseData> Cases()
        {
            yield return Case("gf/cm²", () => PressureUnit.CreateFrom(ForceUnit.GramForce, SquareCentimeter));
            yield return Case("kgf/cm²", () => PressureUnit.CreateFrom(ForceUnit.Kilo.GramForce, SquareCentimeter));
            yield return Case("N/m²", () => PressureUnit.CreateFrom(ForceUnit.Newton, SquareMeter));
            yield return Case("lbf/in²", () => PressureUnit.CreateFrom(ForceUnit.PoundForce, SquareInch));
            yield return Case("dyn/cm²", () => PressureUnit.CreateFrom(ForceUnit.Dyne, SquareCentimeter));
            yield return Case("dyn·s/cm²", () => DynamicViscosityUnit.CreateFrom(ForceUnit.Dyne, TimeUnit.Second, SquareCentimeter));
            yield return Case("N·s/m²", () => DynamicViscosityUnit.CreateFrom(ForceUnit.Newton, TimeUnit.Second, SquareMeter));
            yield return Case("gf·s/cm²", () => DynamicViscosityUnit.CreateFrom(ForceUnit.GramForce, TimeUnit.Second, SquareCentimeter));
            yield return Case("W/cm²", () => HeatFluxUnit.CreateFrom(PowerUnit.Watt, SquareCentimeter));
            yield return Case("mW/cm²", () => IrradianceUnit.CreateFrom(PowerUnit.Milli.Watt, SquareCentimeter));
            yield return Case("W/m²", () => IntensityUnit.CreateFrom(PowerUnit.Watt, SquareMeter));
            yield return Case("Wb/cm²", () => MagneticFluxDensityUnit.CreateFrom(MagneticFluxUnit.Weber, SquareCentimeter));
            yield return Case("A/cm²", () => ElectricCurrentDensityUnit.CreateFrom(ElectricCurrentUnit.Ampere, SquareCentimeter));
            yield return Case("C/cm²", () => ElectricDisplacementFieldUnit.CreateFrom(ElectricChargeUnit.Coulomb, SquareCentimeter));
            yield return Case("g/cm²", () => AreaDensityUnit.CreateFrom(MassUnit.Gram, SquareCentimeter));
            yield return Case("cd·sr/cm²", () => IlluminanceUnit.CreateFrom(LuminousIntensityUnit.Candela, SolidAngleUnit.Steradian, SquareCentimeter));
            yield return Case("lm/m²", () => IlluminanceUnit.CreateFrom(LuminousFluxUnit.Lumen, SquareMeter));
            yield return Case("lm/cm²", () => IlluminanceUnit.CreateFrom(LuminousFluxUnit.Lumen, SquareCentimeter));
            yield return Case("lm/in²", () => IlluminanceUnit.CreateFrom(LuminousFluxUnit.Lumen, SquareInch));
            yield return Case("cm²/gf", () => CompressibilityUnit.CreateFrom(SquareCentimeter, ForceUnit.GramForce));
            yield return Case("g/cm³", () => DensityUnit.CreateFrom(MassUnit.Gram, CubicCentimeter));
            yield return Case("lb/ft³", () => DensityUnit.CreateFrom(MassUnit.Pound, CubicFoot));
            yield return Case("mol/cm³", () => MolarConcentrationUnit.CreateFrom(AmountOfSubstanceUnit.Mole, CubicCentimeter));
            yield return Case("C/cm³", () => ElectricChargeDensityUnit.CreateFrom(ElectricChargeUnit.Coulomb, CubicCentimeter));
            yield return Case("J/cm³", () => EnergyDensityUnit.CreateFrom(EnergyUnit.Joule, CubicCentimeter));
            yield return Case("cm³/s", () => VolumeFlowUnit.CreateFrom(CubicCentimeter, TimeUnit.Second));
        }

        private static TestCaseData Case<TUnit>(string input, Func<TUnit> expected)
            where TUnit : class, IUnit, IParsable<TUnit>
        {
            Func<string, IUnit?> tryParse = s => TUnit.TryParse(s, CultureInfo.InvariantCulture, out var unit) ? unit : null;
            return new TestCaseData(input, (Func<IUnit>)expected, tryParse).SetName($"{typeof(TUnit).Name}({input})");
        }

        [TestCaseSource(nameof(Cases))]
        public void Parse_MatchesUnitCreatedFromComponents(string input, Func<IUnit> expected, Func<string, IUnit?> tryParse)
        {
            var parsed = tryParse(input);

            Assert.That(parsed, Is.Not.Null, $"'{input}' could not be parsed");
            Assert.That(parsed, Is.EqualTo(expected()));
        }

        [TestCaseSource(nameof(Cases))]
        public void UnitCreatedFromComponents_RoundTripsThroughParse(string input, Func<IUnit> expected, Func<string, IUnit?> tryParse)
        {
            var unit = expected();

            var reparsed = tryParse(unit.ToString()!);

            Assert.That(reparsed, Is.Not.Null, $"'{unit}' could not be parsed");
            Assert.That(reparsed, Is.EqualTo(unit));
        }
    }
}
