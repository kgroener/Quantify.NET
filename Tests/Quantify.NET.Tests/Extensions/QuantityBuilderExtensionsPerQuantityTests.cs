using NUnit.Framework;
using Quantify.NET.Extensions.Builders;
using Q = Quantify.NET.Quantities;
using U = Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Extensions
{
    /// <summary>
    /// Verifies the fluent quantity builders for every quantity that exposes one, with and without a metric prefix.
    /// </summary>
    public class QuantityBuilderExtensionsPerQuantityTests
    {
        private const double Value = 100d;

        private static System.Collections.Generic.IEnumerable<TestCaseData> GenericQuantityCases()
        {
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absackle<double>)Value.Meter.Second.ToTheSixthPower), Q.Absackle<double>.Of(Value, U.AbsackleUnit.Meter.Second.ToTheSixthPower))
                .SetName("Absackle_MeterSecondToTheSixthPower_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absackle<double>)Value.Kilo.Meter.Second.ToTheSixthPower), Q.Absackle<double>.Of(Value, U.AbsackleUnit.Kilo.Meter.Second.ToTheSixthPower))
                .SetName("Absackle_Kilo_MeterSecondToTheSixthPower_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Abseleration<double>)Value.Meter.Second.Cubed), Q.Abseleration<double>.Of(Value, U.AbselerationUnit.Meter.Second.Cubed))
                .SetName("Abseleration_MeterSecondCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Abseleration<double>)Value.Kilo.Meter.Second.Cubed), Q.Abseleration<double>.Of(Value, U.AbselerationUnit.Kilo.Meter.Second.Cubed))
                .SetName("Abseleration_Kilo_MeterSecondCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absement<double>)Value.Meter.Second), Q.Absement<double>.Of(Value, U.AbsementUnit.Meter.Second))
                .SetName("Absement_MeterSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absement<double>)Value.Kilo.Meter.Second), Q.Absement<double>.Of(Value, U.AbsementUnit.Kilo.Meter.Second))
                .SetName("Absement_Kilo_MeterSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Abserk<double>)Value.Meter.Second.ToTheFourthPower), Q.Abserk<double>.Of(Value, U.AbserkUnit.Meter.Second.ToTheFourthPower))
                .SetName("Abserk_MeterSecondToTheFourthPower_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Abserk<double>)Value.Kilo.Meter.Second.ToTheFourthPower), Q.Abserk<double>.Of(Value, U.AbserkUnit.Kilo.Meter.Second.ToTheFourthPower))
                .SetName("Abserk_Kilo_MeterSecondToTheFourthPower_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absity<double>)Value.Meter.Second.Squared), Q.Absity<double>.Of(Value, U.AbsityUnit.Meter.Second.Squared))
                .SetName("Absity_MeterSecondSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absity<double>)Value.Kilo.Meter.Second.Squared), Q.Absity<double>.Of(Value, U.AbsityUnit.Kilo.Meter.Second.Squared))
                .SetName("Absity_Kilo_MeterSecondSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absnap<double>)Value.Meter.Second.ToTheFifthPower), Q.Absnap<double>.Of(Value, U.AbsnapUnit.Meter.Second.ToTheFifthPower))
                .SetName("Absnap_MeterSecondToTheFifthPower_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absnap<double>)Value.Kilo.Meter.Second.ToTheFifthPower), Q.Absnap<double>.Of(Value, U.AbsnapUnit.Kilo.Meter.Second.ToTheFifthPower))
                .SetName("Absnap_Kilo_MeterSecondToTheFifthPower_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absop<double>)Value.Meter.Second.ToTheSeventhPower), Q.Absop<double>.Of(Value, U.AbsopUnit.Meter.Second.ToTheSeventhPower))
                .SetName("Absop_MeterSecondToTheSeventhPower_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absop<double>)Value.Kilo.Meter.Second.ToTheSeventhPower), Q.Absop<double>.Of(Value, U.AbsopUnit.Kilo.Meter.Second.ToTheSeventhPower))
                .SetName("Absop_Kilo_MeterSecondToTheSeventhPower_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AbsorbedDose<double>)Value.Gray), Q.AbsorbedDose<double>.Of(Value, U.AbsorbedDoseUnit.Gray))
                .SetName("AbsorbedDose_Gray_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AbsorbedDose<double>)Value.Kilo.Gray), Q.AbsorbedDose<double>.Of(Value, U.AbsorbedDoseUnit.Kilo.Gray))
                .SetName("AbsorbedDose_Kilo_Gray_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AbsorbedDoseRate<double>)Value.Meter.Squared.Per.Second.Cubed), Q.AbsorbedDoseRate<double>.Of(Value, U.AbsorbedDoseRateUnit.Meter.Squared.Per.Second.Cubed))
                .SetName("AbsorbedDoseRate_MeterSquaredPerSecondCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AbsorbedDoseRate<double>)Value.Kilo.Meter.Squared.Per.Second.Cubed), Q.AbsorbedDoseRate<double>.Of(Value, U.AbsorbedDoseRateUnit.Kilo.Meter.Squared.Per.Second.Cubed))
                .SetName("AbsorbedDoseRate_Kilo_MeterSquaredPerSecondCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Acceleration<double>)Value.Meter.Per.Second.Squared), Q.Acceleration<double>.Of(Value, U.AccelerationUnit.Meter.Per.Second.Squared))
                .SetName("Acceleration_MeterPerSecondSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Acceleration<double>)Value.Kilo.Meter.Per.Second.Squared), Q.Acceleration<double>.Of(Value, U.AccelerationUnit.Kilo.Meter.Per.Second.Squared))
                .SetName("Acceleration_Kilo_MeterPerSecondSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Action<double>)Value.Gram.Meter.Cubed.Per.Second), Q.Action<double>.Of(Value, U.ActionUnit.Gram.Meter.Cubed.Per.Second))
                .SetName("Action_GramMeterCubedPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Action<double>)Value.Kilo.Gram.Meter.Cubed.Per.Second), Q.Action<double>.Of(Value, U.ActionUnit.Kilo.Gram.Meter.Cubed.Per.Second))
                .SetName("Action_Kilo_GramMeterCubedPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AmountOfSubstance<double>)Value.Mole), Q.AmountOfSubstance<double>.Of(Value, U.AmountOfSubstanceUnit.Mole))
                .SetName("AmountOfSubstance_Mole_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AmountOfSubstance<double>)Value.Kilo.Mole), Q.AmountOfSubstance<double>.Of(Value, U.AmountOfSubstanceUnit.Kilo.Mole))
                .SetName("AmountOfSubstance_Kilo_Mole_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Angle<double>)Value.Degree), Q.Angle<double>.Of(Value, U.AngleUnit.Degree))
                .SetName("Angle_Degree_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Angle<double>)Value.Kilo.Degree), Q.Angle<double>.Of(Value, U.AngleUnit.Kilo.Degree))
                .SetName("Angle_Kilo_Degree_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AngularAcceleration<double>)Value.Radian.Per.Second.Squared), Q.AngularAcceleration<double>.Of(Value, U.AngularAccelerationUnit.Radian.Per.Second.Squared))
                .SetName("AngularAcceleration_RadianPerSecondSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AngularAcceleration<double>)Value.Kilo.Radian.Per.Second.Squared), Q.AngularAcceleration<double>.Of(Value, U.AngularAccelerationUnit.Kilo.Radian.Per.Second.Squared))
                .SetName("AngularAcceleration_Kilo_RadianPerSecondSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AngularFrequency<double>)Value.Radian.Per.Second), Q.AngularFrequency<double>.Of(Value, U.AngularFrequencyUnit.Radian.Per.Second))
                .SetName("AngularFrequency_RadianPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AngularFrequency<double>)Value.Kilo.Radian.Per.Second), Q.AngularFrequency<double>.Of(Value, U.AngularFrequencyUnit.Kilo.Radian.Per.Second))
                .SetName("AngularFrequency_Kilo_RadianPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AngularMomentum<double>)Value.Gram.Meter.Squared.Per.Second), Q.AngularMomentum<double>.Of(Value, U.AngularMomentumUnit.Gram.Meter.Squared.Per.Second))
                .SetName("AngularMomentum_GramMeterSquaredPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AngularMomentum<double>)Value.Kilo.Gram.Meter.Squared.Per.Second), Q.AngularMomentum<double>.Of(Value, U.AngularMomentumUnit.Kilo.Gram.Meter.Squared.Per.Second))
                .SetName("AngularMomentum_Kilo_GramMeterSquaredPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AngularVelocity<double>)Value.Radian.Per.Second), Q.AngularVelocity<double>.Of(Value, U.AngularVelocityUnit.Radian.Per.Second))
                .SetName("AngularVelocity_RadianPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AngularVelocity<double>)Value.Kilo.Radian.Per.Second), Q.AngularVelocity<double>.Of(Value, U.AngularVelocityUnit.Kilo.Radian.Per.Second))
                .SetName("AngularVelocity_Kilo_RadianPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Area<double>)Value.Are), Q.Area<double>.Of(Value, U.AreaUnit.Are))
                .SetName("Area_Are_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Area<double>)Value.Kilo.Are), Q.Area<double>.Of(Value, U.AreaUnit.Kilo.Are))
                .SetName("Area_Kilo_Are_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AreaDensity<double>)Value.Gram.Per.Meter.Squared), Q.AreaDensity<double>.Of(Value, U.AreaDensityUnit.Gram.Per.Meter.Squared))
                .SetName("AreaDensity_GramPerMeterSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AreaDensity<double>)Value.Kilo.Gram.Per.Meter.Squared), Q.AreaDensity<double>.Of(Value, U.AreaDensityUnit.Kilo.Gram.Per.Meter.Squared))
                .SetName("AreaDensity_Kilo_GramPerMeterSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Capacitance<double>)Value.Farad), Q.Capacitance<double>.Of(Value, U.CapacitanceUnit.Farad))
                .SetName("Capacitance_Farad_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Capacitance<double>)Value.Kilo.Farad), Q.Capacitance<double>.Of(Value, U.CapacitanceUnit.Kilo.Farad))
                .SetName("Capacitance_Kilo_Farad_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.CentrifugalForce<double>)Value.Gram.Meter.Radian.Per.Second.Squared), Q.CentrifugalForce<double>.Of(Value, U.CentrifugalForceUnit.Gram.Meter.Radian.Per.Second.Squared))
                .SetName("CentrifugalForce_GramMeterRadianPerSecondSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.CentrifugalForce<double>)Value.Kilo.Gram.Meter.Radian.Per.Second.Squared), Q.CentrifugalForce<double>.Of(Value, U.CentrifugalForceUnit.Kilo.Gram.Meter.Radian.Per.Second.Squared))
                .SetName("CentrifugalForce_Kilo_GramMeterRadianPerSecondSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ChemicalPotential<double>)Value.Gram.Meter.Squared.Per.Second.Squared.Mole), Q.ChemicalPotential<double>.Of(Value, U.ChemicalPotentialUnit.Gram.Meter.Squared.Per.Second.Squared.Mole))
                .SetName("ChemicalPotential_GramMeterSquaredPerSecondSquaredMole_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ChemicalPotential<double>)Value.Kilo.Gram.Meter.Squared.Per.Second.Squared.Mole), Q.ChemicalPotential<double>.Of(Value, U.ChemicalPotentialUnit.Kilo.Gram.Meter.Squared.Per.Second.Squared.Mole))
                .SetName("ChemicalPotential_Kilo_GramMeterSquaredPerSecondSquaredMole_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Compressibility<double>)Value.Meter.Second.Squared.Per.Kilo.Gram), Q.Compressibility<double>.Of(Value, U.CompressibilityUnit.Meter.Second.Squared.Per.Kilo.Gram))
                .SetName("Compressibility_MeterSecondSquaredPerKiloGram_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Compressibility<double>)Value.Kilo.Meter.Second.Squared.Per.Kilo.Gram), Q.Compressibility<double>.Of(Value, U.CompressibilityUnit.Kilo.Meter.Second.Squared.Per.Kilo.Gram))
                .SetName("Compressibility_Kilo_MeterSecondSquaredPerKiloGram_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Crackle<double>)Value.Meter.Per.Second.ToTheFifthPower), Q.Crackle<double>.Of(Value, U.CrackleUnit.Meter.Per.Second.ToTheFifthPower))
                .SetName("Crackle_MeterPerSecondToTheFifthPower_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Crackle<double>)Value.Kilo.Meter.Per.Second.ToTheFifthPower), Q.Crackle<double>.Of(Value, U.CrackleUnit.Kilo.Meter.Per.Second.ToTheFifthPower))
                .SetName("Crackle_Kilo_MeterPerSecondToTheFifthPower_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Curvature<double>)Value.Per.Meter), Q.Curvature<double>.Of(Value, U.CurvatureUnit.Per.Meter))
                .SetName("Curvature_PerMeter_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Density<double>)Value.Gram.Per.Meter.Cubed), Q.Density<double>.Of(Value, U.DensityUnit.Gram.Per.Meter.Cubed))
                .SetName("Density_GramPerMeterCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Density<double>)Value.Kilo.Gram.Per.Meter.Cubed), Q.Density<double>.Of(Value, U.DensityUnit.Kilo.Gram.Per.Meter.Cubed))
                .SetName("Density_Kilo_GramPerMeterCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.DynamicViscosity<double>)Value.Gram.Per.Meter.Second), Q.DynamicViscosity<double>.Of(Value, U.DynamicViscosityUnit.Gram.Per.Meter.Second))
                .SetName("DynamicViscosity_GramPerMeterSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.DynamicViscosity<double>)Value.Kilo.Gram.Per.Meter.Second), Q.DynamicViscosity<double>.Of(Value, U.DynamicViscosityUnit.Kilo.Gram.Per.Meter.Second))
                .SetName("DynamicViscosity_Kilo_GramPerMeterSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricalConductance<double>)Value.Mho), Q.ElectricalConductance<double>.Of(Value, U.ElectricalConductanceUnit.Mho))
                .SetName("ElectricalConductance_Mho_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricalConductance<double>)Value.Kilo.Mho), Q.ElectricalConductance<double>.Of(Value, U.ElectricalConductanceUnit.Kilo.Mho))
                .SetName("ElectricalConductance_Kilo_Mho_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricalConductivity<double>)Value.Second.Cubed.Ampere.Squared.Per.Kilo.Gram.Meter.Cubed), Q.ElectricalConductivity<double>.Of(Value, U.ElectricalConductivityUnit.Second.Cubed.Ampere.Squared.Per.Kilo.Gram.Meter.Cubed))
                .SetName("ElectricalConductivity_SecondCubedAmpereSquaredPerKiloGramMeterCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricalConductivity<double>)Value.Kilo.Second.Cubed.Ampere.Squared.Per.Kilo.Gram.Meter.Cubed), Q.ElectricalConductivity<double>.Of(Value, U.ElectricalConductivityUnit.Kilo.Second.Cubed.Ampere.Squared.Per.Kilo.Gram.Meter.Cubed))
                .SetName("ElectricalConductivity_Kilo_SecondCubedAmpereSquaredPerKiloGramMeterCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricalResistance<double>)Value.Ohm), Q.ElectricalResistance<double>.Of(Value, U.ElectricalResistanceUnit.Ohm))
                .SetName("ElectricalResistance_Ohm_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricalResistance<double>)Value.Kilo.Ohm), Q.ElectricalResistance<double>.Of(Value, U.ElectricalResistanceUnit.Kilo.Ohm))
                .SetName("ElectricalResistance_Kilo_Ohm_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricalResistivity<double>)Value.Gram.Meter.Cubed.Per.Second.Cubed.Ampere.Squared), Q.ElectricalResistivity<double>.Of(Value, U.ElectricalResistivityUnit.Gram.Meter.Cubed.Per.Second.Cubed.Ampere.Squared))
                .SetName("ElectricalResistivity_GramMeterCubedPerSecondCubedAmpereSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricalResistivity<double>)Value.Kilo.Gram.Meter.Cubed.Per.Second.Cubed.Ampere.Squared), Q.ElectricalResistivity<double>.Of(Value, U.ElectricalResistivityUnit.Kilo.Gram.Meter.Cubed.Per.Second.Cubed.Ampere.Squared))
                .SetName("ElectricalResistivity_Kilo_GramMeterCubedPerSecondCubedAmpereSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricCharge<double>)Value.Coulomb), Q.ElectricCharge<double>.Of(Value, U.ElectricChargeUnit.Coulomb))
                .SetName("ElectricCharge_Coulomb_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricCharge<double>)Value.Kilo.Coulomb), Q.ElectricCharge<double>.Of(Value, U.ElectricChargeUnit.Kilo.Coulomb))
                .SetName("ElectricCharge_Kilo_Coulomb_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricChargeDensity<double>)Value.Second.Ampere.Per.Meter.Cubed), Q.ElectricChargeDensity<double>.Of(Value, U.ElectricChargeDensityUnit.Second.Ampere.Per.Meter.Cubed))
                .SetName("ElectricChargeDensity_SecondAmperePerMeterCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricChargeDensity<double>)Value.Kilo.Second.Ampere.Per.Meter.Cubed), Q.ElectricChargeDensity<double>.Of(Value, U.ElectricChargeDensityUnit.Kilo.Second.Ampere.Per.Meter.Cubed))
                .SetName("ElectricChargeDensity_Kilo_SecondAmperePerMeterCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricCurrent<double>)Value.Ampere), Q.ElectricCurrent<double>.Of(Value, U.ElectricCurrentUnit.Ampere))
                .SetName("ElectricCurrent_Ampere_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricCurrent<double>)Value.Kilo.Ampere), Q.ElectricCurrent<double>.Of(Value, U.ElectricCurrentUnit.Kilo.Ampere))
                .SetName("ElectricCurrent_Kilo_Ampere_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricCurrentDensity<double>)Value.Ampere.Per.Meter.Squared), Q.ElectricCurrentDensity<double>.Of(Value, U.ElectricCurrentDensityUnit.Ampere.Per.Meter.Squared))
                .SetName("ElectricCurrentDensity_AmperePerMeterSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricCurrentDensity<double>)Value.Kilo.Ampere.Per.Meter.Squared), Q.ElectricCurrentDensity<double>.Of(Value, U.ElectricCurrentDensityUnit.Kilo.Ampere.Per.Meter.Squared))
                .SetName("ElectricCurrentDensity_Kilo_AmperePerMeterSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricDipoleMoment<double>)Value.Meter.Second.Ampere), Q.ElectricDipoleMoment<double>.Of(Value, U.ElectricDipoleMomentUnit.Meter.Second.Ampere))
                .SetName("ElectricDipoleMoment_MeterSecondAmpere_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricDipoleMoment<double>)Value.Kilo.Meter.Second.Ampere), Q.ElectricDipoleMoment<double>.Of(Value, U.ElectricDipoleMomentUnit.Kilo.Meter.Second.Ampere))
                .SetName("ElectricDipoleMoment_Kilo_MeterSecondAmpere_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricDisplacementField<double>)Value.Ampere.Second.Per.Meter.Squared), Q.ElectricDisplacementField<double>.Of(Value, U.ElectricDisplacementFieldUnit.Ampere.Second.Per.Meter.Squared))
                .SetName("ElectricDisplacementField_AmpereSecondPerMeterSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricDisplacementField<double>)Value.Kilo.Ampere.Second.Per.Meter.Squared), Q.ElectricDisplacementField<double>.Of(Value, U.ElectricDisplacementFieldUnit.Kilo.Ampere.Second.Per.Meter.Squared))
                .SetName("ElectricDisplacementField_Kilo_AmpereSecondPerMeterSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricFieldStrength<double>)Value.Gram.Meter.Per.Second.Cubed.Ampere), Q.ElectricFieldStrength<double>.Of(Value, U.ElectricFieldStrengthUnit.Gram.Meter.Per.Second.Cubed.Ampere))
                .SetName("ElectricFieldStrength_GramMeterPerSecondCubedAmpere_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricFieldStrength<double>)Value.Kilo.Gram.Meter.Per.Second.Cubed.Ampere), Q.ElectricFieldStrength<double>.Of(Value, U.ElectricFieldStrengthUnit.Kilo.Gram.Meter.Per.Second.Cubed.Ampere))
                .SetName("ElectricFieldStrength_Kilo_GramMeterPerSecondCubedAmpere_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricPotential<double>)Value.Volt), Q.ElectricPotential<double>.Of(Value, U.ElectricPotentialUnit.Volt))
                .SetName("ElectricPotential_Volt_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricPotential<double>)Value.Kilo.Volt), Q.ElectricPotential<double>.Of(Value, U.ElectricPotentialUnit.Kilo.Volt))
                .SetName("ElectricPotential_Kilo_Volt_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricPotentialDifference<double>)Value.Volt), Q.ElectricPotentialDifference<double>.Of(Value, U.ElectricPotentialDifferenceUnit.Volt))
                .SetName("ElectricPotentialDifference_Volt_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricPotentialDifference<double>)Value.Kilo.Volt), Q.ElectricPotentialDifference<double>.Of(Value, U.ElectricPotentialDifferenceUnit.Kilo.Volt))
                .SetName("ElectricPotentialDifference_Kilo_Volt_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Energy<double>)Value.Btu), Q.Energy<double>.Of(Value, U.EnergyUnit.Btu))
                .SetName("Energy_Btu_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Energy<double>)Value.Kilo.Btu), Q.Energy<double>.Of(Value, U.EnergyUnit.Kilo.Btu))
                .SetName("Energy_Kilo_Btu_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.EnergyDensity<double>)Value.Gram.Per.Meter.Second.Squared), Q.EnergyDensity<double>.Of(Value, U.EnergyDensityUnit.Gram.Per.Meter.Second.Squared))
                .SetName("EnergyDensity_GramPerMeterSecondSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.EnergyDensity<double>)Value.Kilo.Gram.Per.Meter.Second.Squared), Q.EnergyDensity<double>.Of(Value, U.EnergyDensityUnit.Kilo.Gram.Per.Meter.Second.Squared))
                .SetName("EnergyDensity_Kilo_GramPerMeterSecondSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Entropy<double>)Value.Gram.Meter.Squared.Per.Second.Squared.Kelvin), Q.Entropy<double>.Of(Value, U.EntropyUnit.Gram.Meter.Squared.Per.Second.Squared.Kelvin))
                .SetName("Entropy_GramMeterSquaredPerSecondSquaredKelvin_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Entropy<double>)Value.Kilo.Gram.Meter.Squared.Per.Second.Squared.Kelvin), Q.Entropy<double>.Of(Value, U.EntropyUnit.Kilo.Gram.Meter.Squared.Per.Second.Squared.Kelvin))
                .SetName("Entropy_Kilo_GramMeterSquaredPerSecondSquaredKelvin_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.EquivalentDose<double>)Value.RöntgenEquivalentMan), Q.EquivalentDose<double>.Of(Value, U.EquivalentDoseUnit.RöntgenEquivalentMan))
                .SetName("EquivalentDose_RöntgenEquivalentMan_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.EquivalentDose<double>)Value.Kilo.RöntgenEquivalentMan), Q.EquivalentDose<double>.Of(Value, U.EquivalentDoseUnit.Kilo.RöntgenEquivalentMan))
                .SetName("EquivalentDose_Kilo_RöntgenEquivalentMan_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Force<double>)Value.Dyne), Q.Force<double>.Of(Value, U.ForceUnit.Dyne))
                .SetName("Force_Dyne_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Force<double>)Value.Kilo.Dyne), Q.Force<double>.Of(Value, U.ForceUnit.Kilo.Dyne))
                .SetName("Force_Kilo_Dyne_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Frequency<double>)Value.Hertz), Q.Frequency<double>.Of(Value, U.FrequencyUnit.Hertz))
                .SetName("Frequency_Hertz_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Frequency<double>)Value.Kilo.Hertz), Q.Frequency<double>.Of(Value, U.FrequencyUnit.Kilo.Hertz))
                .SetName("Frequency_Kilo_Hertz_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.HalfLife<double>)Value.Second), Q.HalfLife<double>.Of(Value, U.HalfLifeUnit.Second))
                .SetName("HalfLife_Second_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.HalfLife<double>)Value.Kilo.Second), Q.HalfLife<double>.Of(Value, U.HalfLifeUnit.Kilo.Second))
                .SetName("HalfLife_Kilo_Second_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Heat<double>)Value.Btu), Q.Heat<double>.Of(Value, U.HeatUnit.Btu))
                .SetName("Heat_Btu_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Heat<double>)Value.Kilo.Btu), Q.Heat<double>.Of(Value, U.HeatUnit.Kilo.Btu))
                .SetName("Heat_Kilo_Btu_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.HeatCapacity<double>)Value.Gram.Meter.Squared.Per.Second.Squared.Kelvin), Q.HeatCapacity<double>.Of(Value, U.HeatCapacityUnit.Gram.Meter.Squared.Per.Second.Squared.Kelvin))
                .SetName("HeatCapacity_GramMeterSquaredPerSecondSquaredKelvin_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.HeatCapacity<double>)Value.Kilo.Gram.Meter.Squared.Per.Second.Squared.Kelvin), Q.HeatCapacity<double>.Of(Value, U.HeatCapacityUnit.Kilo.Gram.Meter.Squared.Per.Second.Squared.Kelvin))
                .SetName("HeatCapacity_Kilo_GramMeterSquaredPerSecondSquaredKelvin_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.HeatFlux<double>)Value.Gram.Per.Second.Cubed), Q.HeatFlux<double>.Of(Value, U.HeatFluxUnit.Gram.Per.Second.Cubed))
                .SetName("HeatFlux_GramPerSecondCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.HeatFlux<double>)Value.Kilo.Gram.Per.Second.Cubed), Q.HeatFlux<double>.Of(Value, U.HeatFluxUnit.Kilo.Gram.Per.Second.Cubed))
                .SetName("HeatFlux_Kilo_GramPerSecondCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Illuminance<double>)Value.Lux), Q.Illuminance<double>.Of(Value, U.IlluminanceUnit.Lux))
                .SetName("Illuminance_Lux_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Illuminance<double>)Value.Kilo.Lux), Q.Illuminance<double>.Of(Value, U.IlluminanceUnit.Kilo.Lux))
                .SetName("Illuminance_Kilo_Lux_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impedance<double>)Value.Ohm), Q.Impedance<double>.Of(Value, U.ImpedanceUnit.Ohm))
                .SetName("Impedance_Ohm_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impedance<double>)Value.Kilo.Ohm), Q.Impedance<double>.Of(Value, U.ImpedanceUnit.Kilo.Ohm))
                .SetName("Impedance_Kilo_Ohm_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impulse<double>)Value.Gram.Meter.Per.Second), Q.Impulse<double>.Of(Value, U.ImpulseUnit.Gram.Meter.Per.Second))
                .SetName("Impulse_GramMeterPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impulse<double>)Value.Kilo.Gram.Meter.Per.Second), Q.Impulse<double>.Of(Value, U.ImpulseUnit.Kilo.Gram.Meter.Per.Second))
                .SetName("Impulse_Kilo_GramMeterPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impulse<double>)Value.Newton.Second), Q.Impulse<double>.Of(Value, U.ImpulseUnit.Newton.Second))
                .SetName("Impulse_NewtonSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impulse<double>)Value.Kilo.Newton.Second), Q.Impulse<double>.Of(Value, U.ImpulseUnit.Kilo.Newton.Second))
                .SetName("Impulse_Kilo_NewtonSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impulse<double>)Value.Dyne.Second), Q.Impulse<double>.Of(Value, U.ImpulseUnit.Dyne.Second))
                .SetName("Impulse_DyneSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impulse<double>)Value.Kilo.Dyne.Second), Q.Impulse<double>.Of(Value, U.ImpulseUnit.Kilo.Dyne.Second))
                .SetName("Impulse_Kilo_DyneSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impulse<double>)Value.Kip.Second), Q.Impulse<double>.Of(Value, U.ImpulseUnit.Kip.Second))
                .SetName("Impulse_KipSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impulse<double>)Value.PoundForce.Hour), Q.Impulse<double>.Of(Value, U.ImpulseUnit.PoundForce.Hour))
                .SetName("Impulse_PoundForceHour_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Inductance<double>)Value.Henry), Q.Inductance<double>.Of(Value, U.InductanceUnit.Henry))
                .SetName("Inductance_Henry_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Inductance<double>)Value.Kilo.Henry), Q.Inductance<double>.Of(Value, U.InductanceUnit.Kilo.Henry))
                .SetName("Inductance_Kilo_Henry_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Information<double>)Value.Byte), Q.Information<double>.Of(Value, U.InformationUnit.Byte))
                .SetName("Information_Byte_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Information<double>)Value.Kilo.Byte), Q.Information<double>.Of(Value, U.InformationUnit.Kilo.Byte))
                .SetName("Information_Kilo_Byte_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Information<double>)Value.Kibi.Byte), Q.Information<double>.Of(Value, U.InformationUnit.Kibi.Byte))
                .SetName("Information_Kibi_Byte_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.InformationRate<double>)Value.Bit.Per.Second), Q.InformationRate<double>.Of(Value, U.InformationRateUnit.Bit.Per.Second))
                .SetName("InformationRate_Bit_Per_Second_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.InformationRate<double>)Value.Kilo.Bit.Per.Second), Q.InformationRate<double>.Of(Value, U.InformationRateUnit.Kilo.Bit.Per.Second))
                .SetName("InformationRate_Kilo_Bit_Per_Second_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Intensity<double>)Value.Gram.Per.Second.Cubed), Q.Intensity<double>.Of(Value, U.IntensityUnit.Gram.Per.Second.Cubed))
                .SetName("Intensity_GramPerSecondCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Intensity<double>)Value.Kilo.Gram.Per.Second.Cubed), Q.Intensity<double>.Of(Value, U.IntensityUnit.Kilo.Gram.Per.Second.Cubed))
                .SetName("Intensity_Kilo_GramPerSecondCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Irradiance<double>)Value.Gram.Per.Second.Cubed), Q.Irradiance<double>.Of(Value, U.IrradianceUnit.Gram.Per.Second.Cubed))
                .SetName("Irradiance_GramPerSecondCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Irradiance<double>)Value.Kilo.Gram.Per.Second.Cubed), Q.Irradiance<double>.Of(Value, U.IrradianceUnit.Kilo.Gram.Per.Second.Cubed))
                .SetName("Irradiance_Kilo_GramPerSecondCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Jerk<double>)Value.Meter.Per.Second.Cubed), Q.Jerk<double>.Of(Value, U.JerkUnit.Meter.Per.Second.Cubed))
                .SetName("Jerk_MeterPerSecondCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Jerk<double>)Value.Kilo.Meter.Per.Second.Cubed), Q.Jerk<double>.Of(Value, U.JerkUnit.Kilo.Meter.Per.Second.Cubed))
                .SetName("Jerk_Kilo_MeterPerSecondCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.KinematicViscosity<double>)Value.Stoke), Q.KinematicViscosity<double>.Of(Value, U.KinematicViscosityUnit.Stoke))
                .SetName("KinematicViscosity_Stoke_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.KinematicViscosity<double>)Value.Kilo.Stoke), Q.KinematicViscosity<double>.Of(Value, U.KinematicViscosityUnit.Kilo.Stoke))
                .SetName("KinematicViscosity_Kilo_Stoke_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Length<double>)Value.Meter), Q.Length<double>.Of(Value, U.LengthUnit.Meter))
                .SetName("Length_Meter_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Length<double>)Value.Kilo.Meter), Q.Length<double>.Of(Value, U.LengthUnit.Kilo.Meter))
                .SetName("Length_Kilo_Meter_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.LinearDensity<double>)Value.Tex), Q.LinearDensity<double>.Of(Value, U.LinearDensityUnit.Tex))
                .SetName("LinearDensity_Tex_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.LinearDensity<double>)Value.Kilo.Tex), Q.LinearDensity<double>.Of(Value, U.LinearDensityUnit.Kilo.Tex))
                .SetName("LinearDensity_Kilo_Tex_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.LuminousFlux<double>)Value.Candela.Steradian), Q.LuminousFlux<double>.Of(Value, U.LuminousFluxUnit.Candela.Steradian))
                .SetName("LuminousFlux_CandelaSteradian_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.LuminousFlux<double>)Value.Kilo.Candela.Steradian), Q.LuminousFlux<double>.Of(Value, U.LuminousFluxUnit.Kilo.Candela.Steradian))
                .SetName("LuminousFlux_Kilo_CandelaSteradian_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.LuminousIntensity<double>)Value.Candela), Q.LuminousIntensity<double>.Of(Value, U.LuminousIntensityUnit.Candela))
                .SetName("LuminousIntensity_Candela_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.LuminousIntensity<double>)Value.Kilo.Candela), Q.LuminousIntensity<double>.Of(Value, U.LuminousIntensityUnit.Kilo.Candela))
                .SetName("LuminousIntensity_Kilo_Candela_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticFieldStrength<double>)Value.Ampere.Per.Meter), Q.MagneticFieldStrength<double>.Of(Value, U.MagneticFieldStrengthUnit.Ampere.Per.Meter))
                .SetName("MagneticFieldStrength_AmperePerMeter_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticFieldStrength<double>)Value.Kilo.Ampere.Per.Meter), Q.MagneticFieldStrength<double>.Of(Value, U.MagneticFieldStrengthUnit.Kilo.Ampere.Per.Meter))
                .SetName("MagneticFieldStrength_Kilo_AmperePerMeter_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticFlux<double>)Value.Weber), Q.MagneticFlux<double>.Of(Value, U.MagneticFluxUnit.Weber))
                .SetName("MagneticFlux_Weber_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticFlux<double>)Value.Kilo.Weber), Q.MagneticFlux<double>.Of(Value, U.MagneticFluxUnit.Kilo.Weber))
                .SetName("MagneticFlux_Kilo_Weber_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticFluxDensity<double>)Value.Tesla), Q.MagneticFluxDensity<double>.Of(Value, U.MagneticFluxDensityUnit.Tesla))
                .SetName("MagneticFluxDensity_Tesla_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticFluxDensity<double>)Value.Kilo.Tesla), Q.MagneticFluxDensity<double>.Of(Value, U.MagneticFluxDensityUnit.Kilo.Tesla))
                .SetName("MagneticFluxDensity_Kilo_Tesla_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticMoment<double>)Value.Ampere.Meter.Squared), Q.MagneticMoment<double>.Of(Value, U.MagneticMomentUnit.Ampere.Meter.Squared))
                .SetName("MagneticMoment_AmpereMeterSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticMoment<double>)Value.Kilo.Ampere.Meter.Squared), Q.MagneticMoment<double>.Of(Value, U.MagneticMomentUnit.Kilo.Ampere.Meter.Squared))
                .SetName("MagneticMoment_Kilo_AmpereMeterSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticReluctance<double>)Value.Second.Squared.Ampere.Squared.Per.Kilo.Gram.Meter.Squared), Q.MagneticReluctance<double>.Of(Value, U.MagneticReluctanceUnit.Second.Squared.Ampere.Squared.Per.Kilo.Gram.Meter.Squared))
                .SetName("MagneticReluctance_SecondSquaredAmpereSquaredPerKiloGramMeterSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticReluctance<double>)Value.Kilo.Second.Squared.Ampere.Squared.Per.Kilo.Gram.Meter.Squared), Q.MagneticReluctance<double>.Of(Value, U.MagneticReluctanceUnit.Kilo.Second.Squared.Ampere.Squared.Per.Kilo.Gram.Meter.Squared))
                .SetName("MagneticReluctance_Kilo_SecondSquaredAmpereSquaredPerKiloGramMeterSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Magnetization<double>)Value.Ampere.Per.Meter), Q.Magnetization<double>.Of(Value, U.MagnetizationUnit.Ampere.Per.Meter))
                .SetName("Magnetization_AmperePerMeter_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Magnetization<double>)Value.Kilo.Ampere.Per.Meter), Q.Magnetization<double>.Of(Value, U.MagnetizationUnit.Kilo.Ampere.Per.Meter))
                .SetName("Magnetization_Kilo_AmperePerMeter_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Mass<double>)Value.Gram), Q.Mass<double>.Of(Value, U.MassUnit.Gram))
                .SetName("Mass_Gram_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Mass<double>)Value.Kilo.Gram), Q.Mass<double>.Of(Value, U.MassUnit.Kilo.Gram))
                .SetName("Mass_Kilo_Gram_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MassConcentration<double>)Value.Gram.Per.Kilo.Gram), Q.MassConcentration<double>.Of(Value, U.MassConcentrationUnit.Gram.Per.Kilo.Gram))
                .SetName("MassConcentration_GramPerKiloGram_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MassConcentration<double>)Value.Kilo.Gram.Per.Kilo.Gram), Q.MassConcentration<double>.Of(Value, U.MassConcentrationUnit.Kilo.Gram.Per.Kilo.Gram))
                .SetName("MassConcentration_Kilo_GramPerKiloGram_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MassFlow<double>)Value.Gram.Per.Second), Q.MassFlow<double>.Of(Value, U.MassFlowUnit.Gram.Per.Second))
                .SetName("MassFlow_GramPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MassFlow<double>)Value.Kilo.Gram.Per.Second), Q.MassFlow<double>.Of(Value, U.MassFlowUnit.Kilo.Gram.Per.Second))
                .SetName("MassFlow_Kilo_GramPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MolarConcentration<double>)Value.Mole.Per.Meter.Cubed), Q.MolarConcentration<double>.Of(Value, U.MolarConcentrationUnit.Mole.Per.Meter.Cubed))
                .SetName("MolarConcentration_MolePerMeterCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MolarConcentration<double>)Value.Kilo.Mole.Per.Meter.Cubed), Q.MolarConcentration<double>.Of(Value, U.MolarConcentrationUnit.Kilo.Mole.Per.Meter.Cubed))
                .SetName("MolarConcentration_Kilo_MolePerMeterCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MolarEnergy<double>)Value.Gram.Meter.Squared.Per.Second.Squared.Mole), Q.MolarEnergy<double>.Of(Value, U.MolarEnergyUnit.Gram.Meter.Squared.Per.Second.Squared.Mole))
                .SetName("MolarEnergy_GramMeterSquaredPerSecondSquaredMole_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MolarEnergy<double>)Value.Kilo.Gram.Meter.Squared.Per.Second.Squared.Mole), Q.MolarEnergy<double>.Of(Value, U.MolarEnergyUnit.Kilo.Gram.Meter.Squared.Per.Second.Squared.Mole))
                .SetName("MolarEnergy_Kilo_GramMeterSquaredPerSecondSquaredMole_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MomentOfInertia<double>)Value.Gram.Meter.Squared), Q.MomentOfInertia<double>.Of(Value, U.MomentOfInertiaUnit.Gram.Meter.Squared))
                .SetName("MomentOfInertia_GramMeterSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MomentOfInertia<double>)Value.Kilo.Gram.Meter.Squared), Q.MomentOfInertia<double>.Of(Value, U.MomentOfInertiaUnit.Kilo.Gram.Meter.Squared))
                .SetName("MomentOfInertia_Kilo_GramMeterSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Momentum<double>)Value.Gram.Meter.Per.Second), Q.Momentum<double>.Of(Value, U.MomentumUnit.Gram.Meter.Per.Second))
                .SetName("Momentum_GramMeterPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Momentum<double>)Value.Kilo.Gram.Meter.Per.Second), Q.Momentum<double>.Of(Value, U.MomentumUnit.Kilo.Gram.Meter.Per.Second))
                .SetName("Momentum_Kilo_GramMeterPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.OpticalPower<double>)Value.Diopter), Q.OpticalPower<double>.Of(Value, U.OpticalPowerUnit.Diopter))
                .SetName("OpticalPower_Diopter_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.OpticalPower<double>)Value.Kilo.Diopter), Q.OpticalPower<double>.Of(Value, U.OpticalPowerUnit.Kilo.Diopter))
                .SetName("OpticalPower_Kilo_Diopter_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Permeability<double>)Value.Gram.Meter.Per.Second.Squared.Ampere.Squared), Q.Permeability<double>.Of(Value, U.PermeabilityUnit.Gram.Meter.Per.Second.Squared.Ampere.Squared))
                .SetName("Permeability_GramMeterPerSecondSquaredAmpereSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Permeability<double>)Value.Kilo.Gram.Meter.Per.Second.Squared.Ampere.Squared), Q.Permeability<double>.Of(Value, U.PermeabilityUnit.Kilo.Gram.Meter.Per.Second.Squared.Ampere.Squared))
                .SetName("Permeability_Kilo_GramMeterPerSecondSquaredAmpereSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Permittivity<double>)Value.Ampere.Squared.Second.ToTheFourthPower.Per.Kilo.Gram.Meter.Cubed), Q.Permittivity<double>.Of(Value, U.PermittivityUnit.Ampere.Squared.Second.ToTheFourthPower.Per.Kilo.Gram.Meter.Cubed))
                .SetName("Permittivity_AmpereSquaredSecondToTheFourthPowerPerKiloGramMeterCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Permittivity<double>)Value.Kilo.Ampere.Squared.Second.ToTheFourthPower.Per.Kilo.Gram.Meter.Cubed), Q.Permittivity<double>.Of(Value, U.PermittivityUnit.Kilo.Ampere.Squared.Second.ToTheFourthPower.Per.Kilo.Gram.Meter.Cubed))
                .SetName("Permittivity_Kilo_AmpereSquaredSecondToTheFourthPowerPerKiloGramMeterCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Pop<double>)Value.Meter.Per.Second.ToTheSixthPower), Q.Pop<double>.Of(Value, U.PopUnit.Meter.Per.Second.ToTheSixthPower))
                .SetName("Pop_MeterPerSecondToTheSixthPower_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Pop<double>)Value.Kilo.Meter.Per.Second.ToTheSixthPower), Q.Pop<double>.Of(Value, U.PopUnit.Kilo.Meter.Per.Second.ToTheSixthPower))
                .SetName("Pop_Kilo_MeterPerSecondToTheSixthPower_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Power<double>)Value.Watt), Q.Power<double>.Of(Value, U.PowerUnit.Watt))
                .SetName("Power_Watt_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Power<double>)Value.Kilo.Watt), Q.Power<double>.Of(Value, U.PowerUnit.Kilo.Watt))
                .SetName("Power_Kilo_Watt_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Pressure<double>)Value.Bar), Q.Pressure<double>.Of(Value, U.PressureUnit.Bar))
                .SetName("Pressure_Bar_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Pressure<double>)Value.Kilo.Bar), Q.Pressure<double>.Of(Value, U.PressureUnit.Kilo.Bar))
                .SetName("Pressure_Kilo_Bar_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.PressureGradient<double>)Value.Pascal.Per.Meter), Q.PressureGradient<double>.Of(Value, U.PressureGradientUnit.Pascal.Per.Meter))
                .SetName("PressureGradient_PascalPerMeter_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.PressureGradient<double>)Value.Kilo.Pascal.Per.Meter), Q.PressureGradient<double>.Of(Value, U.PressureGradientUnit.Kilo.Pascal.Per.Meter))
                .SetName("PressureGradient_Kilo_PascalPerMeter_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Radiance<double>)Value.Watt.Per.Steradian.Per.Meter.Squared), Q.Radiance<double>.Of(Value, U.RadianceUnit.Watt.Per.Steradian.Per.Meter.Squared))
                .SetName("Radiance_WattPerSteradianPerMeterSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Radiance<double>)Value.Kilo.Watt.Per.Steradian.Per.Meter.Squared), Q.Radiance<double>.Of(Value, U.RadianceUnit.Kilo.Watt.Per.Steradian.Per.Meter.Squared))
                .SetName("Radiance_Kilo_WattPerSteradianPerMeterSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.RadiantIntensity<double>)Value.Watt.Per.Steradian), Q.RadiantIntensity<double>.Of(Value, U.RadiantIntensityUnit.Watt.Per.Steradian))
                .SetName("RadiantIntensity_WattPerSteradian_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.RadiantIntensity<double>)Value.Kilo.Watt.Per.Steradian), Q.RadiantIntensity<double>.Of(Value, U.RadiantIntensityUnit.Kilo.Watt.Per.Steradian))
                .SetName("RadiantIntensity_Kilo_WattPerSteradian_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Radioactivity<double>)Value.Becquerel), Q.Radioactivity<double>.Of(Value, U.RadioactivityUnit.Becquerel))
                .SetName("Radioactivity_Becquerel_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Radioactivity<double>)Value.Kilo.Becquerel), Q.Radioactivity<double>.Of(Value, U.RadioactivityUnit.Kilo.Becquerel))
                .SetName("Radioactivity_Kilo_Becquerel_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ReactionRate<double>)Value.Mole.Per.Meter.Cubed.Per.Second), Q.ReactionRate<double>.Of(Value, U.ReactionRateUnit.Mole.Per.Meter.Cubed.Per.Second))
                .SetName("ReactionRate_MolePerMeterCubedPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ReactionRate<double>)Value.Kilo.Mole.Per.Meter.Cubed.Per.Second), Q.ReactionRate<double>.Of(Value, U.ReactionRateUnit.Kilo.Mole.Per.Meter.Cubed.Per.Second))
                .SetName("ReactionRate_Kilo_MolePerMeterCubedPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Snap<double>)Value.Meter.Per.Second.ToTheFourthPower), Q.Snap<double>.Of(Value, U.SnapUnit.Meter.Per.Second.ToTheFourthPower))
                .SetName("Snap_MeterPerSecondToTheFourthPower_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Snap<double>)Value.Kilo.Meter.Per.Second.ToTheFourthPower), Q.Snap<double>.Of(Value, U.SnapUnit.Kilo.Meter.Per.Second.ToTheFourthPower))
                .SetName("Snap_Kilo_MeterPerSecondToTheFourthPower_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.SolidAngle<double>)Value.Steradian), Q.SolidAngle<double>.Of(Value, U.SolidAngleUnit.Steradian))
                .SetName("SolidAngle_Steradian_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.SolidAngle<double>)Value.Kilo.Steradian), Q.SolidAngle<double>.Of(Value, U.SolidAngleUnit.Kilo.Steradian))
                .SetName("SolidAngle_Kilo_Steradian_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.SpecificHeatCapacity<double>)Value.Joule.Per.Kelvin.Kilo.Gram), Q.SpecificHeatCapacity<double>.Of(Value, U.SpecificHeatCapacityUnit.Joule.Per.Kelvin.Kilo.Gram))
                .SetName("SpecificHeatCapacity_JoulePerKelvinKiloGram_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.SpecificHeatCapacity<double>)Value.Kilo.Joule.Per.Kelvin.Kilo.Gram), Q.SpecificHeatCapacity<double>.Of(Value, U.SpecificHeatCapacityUnit.Kilo.Joule.Per.Kelvin.Kilo.Gram))
                .SetName("SpecificHeatCapacity_Kilo_JoulePerKelvinKiloGram_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Temperature<double>)Value.Kelvin), Q.Temperature<double>.Of(Value, U.TemperatureUnit.Kelvin))
                .SetName("Temperature_Kelvin_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Temperature<double>)Value.Kilo.Kelvin), Q.Temperature<double>.Of(Value, U.TemperatureUnit.Kilo.Kelvin))
                .SetName("Temperature_Kilo_Kelvin_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.TemperatureDifference<double>)Value.Kelvin), Q.TemperatureDifference<double>.Of(Value, U.TemperatureDifferenceUnit.Kelvin))
                .SetName("TemperatureDifference_Kelvin_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.TemperatureDifference<double>)Value.Kilo.Kelvin), Q.TemperatureDifference<double>.Of(Value, U.TemperatureDifferenceUnit.Kilo.Kelvin))
                .SetName("TemperatureDifference_Kilo_Kelvin_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.TemperatureGradient<double>)Value.Kelvin.Per.Meter), Q.TemperatureGradient<double>.Of(Value, U.TemperatureGradientUnit.Kelvin.Per.Meter))
                .SetName("TemperatureGradient_KelvinPerMeter_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.TemperatureGradient<double>)Value.Kilo.Kelvin.Per.Meter), Q.TemperatureGradient<double>.Of(Value, U.TemperatureGradientUnit.Kilo.Kelvin.Per.Meter))
                .SetName("TemperatureGradient_Kilo_KelvinPerMeter_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ThermalConductivity<double>)Value.Watt.Per.Meter.Kelvin), Q.ThermalConductivity<double>.Of(Value, U.ThermalConductivityUnit.Watt.Per.Meter.Kelvin))
                .SetName("ThermalConductivity_WattPerMeterKelvin_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ThermalConductivity<double>)Value.Kilo.Watt.Per.Meter.Kelvin), Q.ThermalConductivity<double>.Of(Value, U.ThermalConductivityUnit.Kilo.Watt.Per.Meter.Kelvin))
                .SetName("ThermalConductivity_Kilo_WattPerMeterKelvin_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ThermalInsulance<double>)Value.Meter.Squared.Kelvin.Per.Watt), Q.ThermalInsulance<double>.Of(Value, U.ThermalInsulanceUnit.Meter.Squared.Kelvin.Per.Watt))
                .SetName("ThermalInsulance_MeterSquaredKelvinPerWatt_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ThermalResistance<double>)Value.Kelvin.Per.Watt), Q.ThermalResistance<double>.Of(Value, U.ThermalResistanceUnit.Kelvin.Per.Watt))
                .SetName("ThermalResistance_KelvinPerWatt_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ThermalResistance<double>)Value.Kilo.Kelvin.Per.Watt), Q.ThermalResistance<double>.Of(Value, U.ThermalResistanceUnit.Kilo.Kelvin.Per.Watt))
                .SetName("ThermalResistance_Kilo_KelvinPerWatt_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ThermalResistivity<double>)Value.Kelvin.Meter.Per.Watt), Q.ThermalResistivity<double>.Of(Value, U.ThermalResistivityUnit.Kelvin.Meter.Per.Watt))
                .SetName("ThermalResistivity_KelvinMeterPerWatt_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ThermalResistivity<double>)Value.Kilo.Kelvin.Meter.Per.Watt), Q.ThermalResistivity<double>.Of(Value, U.ThermalResistivityUnit.Kilo.Kelvin.Meter.Per.Watt))
                .SetName("ThermalResistivity_Kilo_KelvinMeterPerWatt_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Time<double>)Value.Second), Q.Time<double>.Of(Value, U.TimeUnit.Second))
                .SetName("Time_Second_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Time<double>)Value.Kilo.Second), Q.Time<double>.Of(Value, U.TimeUnit.Kilo.Second))
                .SetName("Time_Kilo_Second_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Torque<double>)Value.Gram.Meter.Squared.Per.Second.Squared), Q.Torque<double>.Of(Value, U.TorqueUnit.Gram.Meter.Squared.Per.Second.Squared))
                .SetName("Torque_GramMeterSquaredPerSecondSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Torque<double>)Value.Kilo.Gram.Meter.Squared.Per.Second.Squared), Q.Torque<double>.Of(Value, U.TorqueUnit.Kilo.Gram.Meter.Squared.Per.Second.Squared))
                .SetName("Torque_Kilo_GramMeterSquaredPerSecondSquared_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Torque<double>)Value.Newton.Meter), Q.Torque<double>.Of(Value, U.TorqueUnit.Newton.Meter))
                .SetName("Torque_NewtonMeter_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Velocity<double>)Value.Foot.Per.Minute), Q.Velocity<double>.Of(Value, U.VelocityUnit.Foot.Per.Minute))
                .SetName("Velocity_FootPerMinute_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Velocity<double>)Value.Kilo.Meter.Per.Hour), Q.Velocity<double>.Of(Value, U.VelocityUnit.Kilo.Meter.Per.Hour))
                .SetName("Velocity_Kilo_MeterPerHour_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Velocity<double>)Value.Meter.Per.Second), Q.Velocity<double>.Of(Value, U.VelocityUnit.Meter.Per.Second))
                .SetName("Velocity_MeterPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Velocity<double>)Value.Kilo.Meter.Per.Second), Q.Velocity<double>.Of(Value, U.VelocityUnit.Kilo.Meter.Per.Second))
                .SetName("Velocity_Kilo_MeterPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Voltage<double>)Value.Volt), Q.Voltage<double>.Of(Value, U.VoltageUnit.Volt))
                .SetName("Voltage_Volt_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Voltage<double>)Value.Kilo.Volt), Q.Voltage<double>.Of(Value, U.VoltageUnit.Kilo.Volt))
                .SetName("Voltage_Kilo_Volt_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Volume<double>)Value.Liter), Q.Volume<double>.Of(Value, U.VolumeUnit.Liter))
                .SetName("Volume_Liter_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Volume<double>)Value.Kilo.Liter), Q.Volume<double>.Of(Value, U.VolumeUnit.Kilo.Liter))
                .SetName("Volume_Kilo_Liter_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.VolumeConcentration<double>)Value.Meter.Cubed.Per.Meter.Cubed), Q.VolumeConcentration<double>.Of(Value, U.VolumeConcentrationUnit.Meter.Cubed.Per.Meter.Cubed))
                .SetName("VolumeConcentration_MeterCubedPerMeterCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.VolumeConcentration<double>)Value.Kilo.Meter.Cubed.Per.Meter.Cubed), Q.VolumeConcentration<double>.Of(Value, U.VolumeConcentrationUnit.Kilo.Meter.Cubed.Per.Meter.Cubed))
                .SetName("VolumeConcentration_Kilo_MeterCubedPerMeterCubed_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.VolumeFlow<double>)Value.Meter.Cubed.Per.Second), Q.VolumeFlow<double>.Of(Value, U.VolumeFlowUnit.Meter.Cubed.Per.Second))
                .SetName("VolumeFlow_MeterCubedPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.VolumeFlow<double>)Value.Kilo.Meter.Cubed.Per.Second), Q.VolumeFlow<double>.Of(Value, U.VolumeFlowUnit.Kilo.Meter.Cubed.Per.Second))
                .SetName("VolumeFlow_Kilo_MeterCubedPerSecond_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Weight<double>)Value.Dyne), Q.Weight<double>.Of(Value, U.WeightUnit.Dyne))
                .SetName("Weight_Dyne_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Weight<double>)Value.Kilo.Dyne), Q.Weight<double>.Of(Value, U.WeightUnit.Kilo.Dyne))
                .SetName("Weight_Kilo_Dyne_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Work<double>)Value.Btu), Q.Work<double>.Of(Value, U.WorkUnit.Btu))
                .SetName("Work_Btu_Generic");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Work<double>)Value.Kilo.Btu), Q.Work<double>.Of(Value, U.WorkUnit.Kilo.Btu))
                .SetName("Work_Kilo_Btu_Generic");
        }

        private static System.Collections.Generic.IEnumerable<TestCaseData> DefaultQuantityCases()
        {
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absackle)Value.Meter.Second.ToTheSixthPower), Q.Absackle.Of(Value, U.AbsackleUnit.Meter.Second.ToTheSixthPower))
                .SetName("Absackle_MeterSecondToTheSixthPower_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absackle)Value.Kilo.Meter.Second.ToTheSixthPower), Q.Absackle.Of(Value, U.AbsackleUnit.Kilo.Meter.Second.ToTheSixthPower))
                .SetName("Absackle_Kilo_MeterSecondToTheSixthPower_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Abseleration)Value.Meter.Second.Cubed), Q.Abseleration.Of(Value, U.AbselerationUnit.Meter.Second.Cubed))
                .SetName("Abseleration_MeterSecondCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Abseleration)Value.Kilo.Meter.Second.Cubed), Q.Abseleration.Of(Value, U.AbselerationUnit.Kilo.Meter.Second.Cubed))
                .SetName("Abseleration_Kilo_MeterSecondCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absement)Value.Meter.Second), Q.Absement.Of(Value, U.AbsementUnit.Meter.Second))
                .SetName("Absement_MeterSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absement)Value.Kilo.Meter.Second), Q.Absement.Of(Value, U.AbsementUnit.Kilo.Meter.Second))
                .SetName("Absement_Kilo_MeterSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Abserk)Value.Meter.Second.ToTheFourthPower), Q.Abserk.Of(Value, U.AbserkUnit.Meter.Second.ToTheFourthPower))
                .SetName("Abserk_MeterSecondToTheFourthPower_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Abserk)Value.Kilo.Meter.Second.ToTheFourthPower), Q.Abserk.Of(Value, U.AbserkUnit.Kilo.Meter.Second.ToTheFourthPower))
                .SetName("Abserk_Kilo_MeterSecondToTheFourthPower_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absity)Value.Meter.Second.Squared), Q.Absity.Of(Value, U.AbsityUnit.Meter.Second.Squared))
                .SetName("Absity_MeterSecondSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absity)Value.Kilo.Meter.Second.Squared), Q.Absity.Of(Value, U.AbsityUnit.Kilo.Meter.Second.Squared))
                .SetName("Absity_Kilo_MeterSecondSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absnap)Value.Meter.Second.ToTheFifthPower), Q.Absnap.Of(Value, U.AbsnapUnit.Meter.Second.ToTheFifthPower))
                .SetName("Absnap_MeterSecondToTheFifthPower_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absnap)Value.Kilo.Meter.Second.ToTheFifthPower), Q.Absnap.Of(Value, U.AbsnapUnit.Kilo.Meter.Second.ToTheFifthPower))
                .SetName("Absnap_Kilo_MeterSecondToTheFifthPower_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absop)Value.Meter.Second.ToTheSeventhPower), Q.Absop.Of(Value, U.AbsopUnit.Meter.Second.ToTheSeventhPower))
                .SetName("Absop_MeterSecondToTheSeventhPower_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Absop)Value.Kilo.Meter.Second.ToTheSeventhPower), Q.Absop.Of(Value, U.AbsopUnit.Kilo.Meter.Second.ToTheSeventhPower))
                .SetName("Absop_Kilo_MeterSecondToTheSeventhPower_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AbsorbedDose)Value.Gray), Q.AbsorbedDose.Of(Value, U.AbsorbedDoseUnit.Gray))
                .SetName("AbsorbedDose_Gray_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AbsorbedDose)Value.Kilo.Gray), Q.AbsorbedDose.Of(Value, U.AbsorbedDoseUnit.Kilo.Gray))
                .SetName("AbsorbedDose_Kilo_Gray_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AbsorbedDoseRate)Value.Meter.Squared.Per.Second.Cubed), Q.AbsorbedDoseRate.Of(Value, U.AbsorbedDoseRateUnit.Meter.Squared.Per.Second.Cubed))
                .SetName("AbsorbedDoseRate_MeterSquaredPerSecondCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AbsorbedDoseRate)Value.Kilo.Meter.Squared.Per.Second.Cubed), Q.AbsorbedDoseRate.Of(Value, U.AbsorbedDoseRateUnit.Kilo.Meter.Squared.Per.Second.Cubed))
                .SetName("AbsorbedDoseRate_Kilo_MeterSquaredPerSecondCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Acceleration)Value.Meter.Per.Second.Squared), Q.Acceleration.Of(Value, U.AccelerationUnit.Meter.Per.Second.Squared))
                .SetName("Acceleration_MeterPerSecondSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Acceleration)Value.Kilo.Meter.Per.Second.Squared), Q.Acceleration.Of(Value, U.AccelerationUnit.Kilo.Meter.Per.Second.Squared))
                .SetName("Acceleration_Kilo_MeterPerSecondSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Action)Value.Gram.Meter.Cubed.Per.Second), Q.Action.Of(Value, U.ActionUnit.Gram.Meter.Cubed.Per.Second))
                .SetName("Action_GramMeterCubedPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Action)Value.Kilo.Gram.Meter.Cubed.Per.Second), Q.Action.Of(Value, U.ActionUnit.Kilo.Gram.Meter.Cubed.Per.Second))
                .SetName("Action_Kilo_GramMeterCubedPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AmountOfSubstance)Value.Mole), Q.AmountOfSubstance.Of(Value, U.AmountOfSubstanceUnit.Mole))
                .SetName("AmountOfSubstance_Mole_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AmountOfSubstance)Value.Kilo.Mole), Q.AmountOfSubstance.Of(Value, U.AmountOfSubstanceUnit.Kilo.Mole))
                .SetName("AmountOfSubstance_Kilo_Mole_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Angle)Value.Degree), Q.Angle.Of(Value, U.AngleUnit.Degree))
                .SetName("Angle_Degree_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Angle)Value.Kilo.Degree), Q.Angle.Of(Value, U.AngleUnit.Kilo.Degree))
                .SetName("Angle_Kilo_Degree_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AngularAcceleration)Value.Radian.Per.Second.Squared), Q.AngularAcceleration.Of(Value, U.AngularAccelerationUnit.Radian.Per.Second.Squared))
                .SetName("AngularAcceleration_RadianPerSecondSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AngularAcceleration)Value.Kilo.Radian.Per.Second.Squared), Q.AngularAcceleration.Of(Value, U.AngularAccelerationUnit.Kilo.Radian.Per.Second.Squared))
                .SetName("AngularAcceleration_Kilo_RadianPerSecondSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AngularFrequency)Value.Radian.Per.Second), Q.AngularFrequency.Of(Value, U.AngularFrequencyUnit.Radian.Per.Second))
                .SetName("AngularFrequency_RadianPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AngularFrequency)Value.Kilo.Radian.Per.Second), Q.AngularFrequency.Of(Value, U.AngularFrequencyUnit.Kilo.Radian.Per.Second))
                .SetName("AngularFrequency_Kilo_RadianPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AngularMomentum)Value.Gram.Meter.Squared.Per.Second), Q.AngularMomentum.Of(Value, U.AngularMomentumUnit.Gram.Meter.Squared.Per.Second))
                .SetName("AngularMomentum_GramMeterSquaredPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AngularMomentum)Value.Kilo.Gram.Meter.Squared.Per.Second), Q.AngularMomentum.Of(Value, U.AngularMomentumUnit.Kilo.Gram.Meter.Squared.Per.Second))
                .SetName("AngularMomentum_Kilo_GramMeterSquaredPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AngularVelocity)Value.Radian.Per.Second), Q.AngularVelocity.Of(Value, U.AngularVelocityUnit.Radian.Per.Second))
                .SetName("AngularVelocity_RadianPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AngularVelocity)Value.Kilo.Radian.Per.Second), Q.AngularVelocity.Of(Value, U.AngularVelocityUnit.Kilo.Radian.Per.Second))
                .SetName("AngularVelocity_Kilo_RadianPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Area)Value.Are), Q.Area.Of(Value, U.AreaUnit.Are))
                .SetName("Area_Are_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Area)Value.Kilo.Are), Q.Area.Of(Value, U.AreaUnit.Kilo.Are))
                .SetName("Area_Kilo_Are_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AreaDensity)Value.Gram.Per.Meter.Squared), Q.AreaDensity.Of(Value, U.AreaDensityUnit.Gram.Per.Meter.Squared))
                .SetName("AreaDensity_GramPerMeterSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.AreaDensity)Value.Kilo.Gram.Per.Meter.Squared), Q.AreaDensity.Of(Value, U.AreaDensityUnit.Kilo.Gram.Per.Meter.Squared))
                .SetName("AreaDensity_Kilo_GramPerMeterSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Capacitance)Value.Farad), Q.Capacitance.Of(Value, U.CapacitanceUnit.Farad))
                .SetName("Capacitance_Farad_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Capacitance)Value.Kilo.Farad), Q.Capacitance.Of(Value, U.CapacitanceUnit.Kilo.Farad))
                .SetName("Capacitance_Kilo_Farad_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.CentrifugalForce)Value.Gram.Meter.Radian.Per.Second.Squared), Q.CentrifugalForce.Of(Value, U.CentrifugalForceUnit.Gram.Meter.Radian.Per.Second.Squared))
                .SetName("CentrifugalForce_GramMeterRadianPerSecondSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.CentrifugalForce)Value.Kilo.Gram.Meter.Radian.Per.Second.Squared), Q.CentrifugalForce.Of(Value, U.CentrifugalForceUnit.Kilo.Gram.Meter.Radian.Per.Second.Squared))
                .SetName("CentrifugalForce_Kilo_GramMeterRadianPerSecondSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ChemicalPotential)Value.Gram.Meter.Squared.Per.Second.Squared.Mole), Q.ChemicalPotential.Of(Value, U.ChemicalPotentialUnit.Gram.Meter.Squared.Per.Second.Squared.Mole))
                .SetName("ChemicalPotential_GramMeterSquaredPerSecondSquaredMole_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ChemicalPotential)Value.Kilo.Gram.Meter.Squared.Per.Second.Squared.Mole), Q.ChemicalPotential.Of(Value, U.ChemicalPotentialUnit.Kilo.Gram.Meter.Squared.Per.Second.Squared.Mole))
                .SetName("ChemicalPotential_Kilo_GramMeterSquaredPerSecondSquaredMole_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Compressibility)Value.Meter.Second.Squared.Per.Kilo.Gram), Q.Compressibility.Of(Value, U.CompressibilityUnit.Meter.Second.Squared.Per.Kilo.Gram))
                .SetName("Compressibility_MeterSecondSquaredPerKiloGram_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Compressibility)Value.Kilo.Meter.Second.Squared.Per.Kilo.Gram), Q.Compressibility.Of(Value, U.CompressibilityUnit.Kilo.Meter.Second.Squared.Per.Kilo.Gram))
                .SetName("Compressibility_Kilo_MeterSecondSquaredPerKiloGram_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Crackle)Value.Meter.Per.Second.ToTheFifthPower), Q.Crackle.Of(Value, U.CrackleUnit.Meter.Per.Second.ToTheFifthPower))
                .SetName("Crackle_MeterPerSecondToTheFifthPower_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Crackle)Value.Kilo.Meter.Per.Second.ToTheFifthPower), Q.Crackle.Of(Value, U.CrackleUnit.Kilo.Meter.Per.Second.ToTheFifthPower))
                .SetName("Crackle_Kilo_MeterPerSecondToTheFifthPower_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Curvature)Value.Per.Meter), Q.Curvature.Of(Value, U.CurvatureUnit.Per.Meter))
                .SetName("Curvature_PerMeter_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Density)Value.Gram.Per.Meter.Cubed), Q.Density.Of(Value, U.DensityUnit.Gram.Per.Meter.Cubed))
                .SetName("Density_GramPerMeterCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Density)Value.Kilo.Gram.Per.Meter.Cubed), Q.Density.Of(Value, U.DensityUnit.Kilo.Gram.Per.Meter.Cubed))
                .SetName("Density_Kilo_GramPerMeterCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.DynamicViscosity)Value.Gram.Per.Meter.Second), Q.DynamicViscosity.Of(Value, U.DynamicViscosityUnit.Gram.Per.Meter.Second))
                .SetName("DynamicViscosity_GramPerMeterSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.DynamicViscosity)Value.Kilo.Gram.Per.Meter.Second), Q.DynamicViscosity.Of(Value, U.DynamicViscosityUnit.Kilo.Gram.Per.Meter.Second))
                .SetName("DynamicViscosity_Kilo_GramPerMeterSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricalConductance)Value.Mho), Q.ElectricalConductance.Of(Value, U.ElectricalConductanceUnit.Mho))
                .SetName("ElectricalConductance_Mho_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricalConductance)Value.Kilo.Mho), Q.ElectricalConductance.Of(Value, U.ElectricalConductanceUnit.Kilo.Mho))
                .SetName("ElectricalConductance_Kilo_Mho_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricalConductivity)Value.Second.Cubed.Ampere.Squared.Per.Kilo.Gram.Meter.Cubed), Q.ElectricalConductivity.Of(Value, U.ElectricalConductivityUnit.Second.Cubed.Ampere.Squared.Per.Kilo.Gram.Meter.Cubed))
                .SetName("ElectricalConductivity_SecondCubedAmpereSquaredPerKiloGramMeterCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricalConductivity)Value.Kilo.Second.Cubed.Ampere.Squared.Per.Kilo.Gram.Meter.Cubed), Q.ElectricalConductivity.Of(Value, U.ElectricalConductivityUnit.Kilo.Second.Cubed.Ampere.Squared.Per.Kilo.Gram.Meter.Cubed))
                .SetName("ElectricalConductivity_Kilo_SecondCubedAmpereSquaredPerKiloGramMeterCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricalResistance)Value.Ohm), Q.ElectricalResistance.Of(Value, U.ElectricalResistanceUnit.Ohm))
                .SetName("ElectricalResistance_Ohm_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricalResistance)Value.Kilo.Ohm), Q.ElectricalResistance.Of(Value, U.ElectricalResistanceUnit.Kilo.Ohm))
                .SetName("ElectricalResistance_Kilo_Ohm_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricalResistivity)Value.Gram.Meter.Cubed.Per.Second.Cubed.Ampere.Squared), Q.ElectricalResistivity.Of(Value, U.ElectricalResistivityUnit.Gram.Meter.Cubed.Per.Second.Cubed.Ampere.Squared))
                .SetName("ElectricalResistivity_GramMeterCubedPerSecondCubedAmpereSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricalResistivity)Value.Kilo.Gram.Meter.Cubed.Per.Second.Cubed.Ampere.Squared), Q.ElectricalResistivity.Of(Value, U.ElectricalResistivityUnit.Kilo.Gram.Meter.Cubed.Per.Second.Cubed.Ampere.Squared))
                .SetName("ElectricalResistivity_Kilo_GramMeterCubedPerSecondCubedAmpereSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricCharge)Value.Coulomb), Q.ElectricCharge.Of(Value, U.ElectricChargeUnit.Coulomb))
                .SetName("ElectricCharge_Coulomb_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricCharge)Value.Kilo.Coulomb), Q.ElectricCharge.Of(Value, U.ElectricChargeUnit.Kilo.Coulomb))
                .SetName("ElectricCharge_Kilo_Coulomb_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricChargeDensity)Value.Second.Ampere.Per.Meter.Cubed), Q.ElectricChargeDensity.Of(Value, U.ElectricChargeDensityUnit.Second.Ampere.Per.Meter.Cubed))
                .SetName("ElectricChargeDensity_SecondAmperePerMeterCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricChargeDensity)Value.Kilo.Second.Ampere.Per.Meter.Cubed), Q.ElectricChargeDensity.Of(Value, U.ElectricChargeDensityUnit.Kilo.Second.Ampere.Per.Meter.Cubed))
                .SetName("ElectricChargeDensity_Kilo_SecondAmperePerMeterCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricCurrent)Value.Ampere), Q.ElectricCurrent.Of(Value, U.ElectricCurrentUnit.Ampere))
                .SetName("ElectricCurrent_Ampere_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricCurrent)Value.Kilo.Ampere), Q.ElectricCurrent.Of(Value, U.ElectricCurrentUnit.Kilo.Ampere))
                .SetName("ElectricCurrent_Kilo_Ampere_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricCurrentDensity)Value.Ampere.Per.Meter.Squared), Q.ElectricCurrentDensity.Of(Value, U.ElectricCurrentDensityUnit.Ampere.Per.Meter.Squared))
                .SetName("ElectricCurrentDensity_AmperePerMeterSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricCurrentDensity)Value.Kilo.Ampere.Per.Meter.Squared), Q.ElectricCurrentDensity.Of(Value, U.ElectricCurrentDensityUnit.Kilo.Ampere.Per.Meter.Squared))
                .SetName("ElectricCurrentDensity_Kilo_AmperePerMeterSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricDipoleMoment)Value.Meter.Second.Ampere), Q.ElectricDipoleMoment.Of(Value, U.ElectricDipoleMomentUnit.Meter.Second.Ampere))
                .SetName("ElectricDipoleMoment_MeterSecondAmpere_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricDipoleMoment)Value.Kilo.Meter.Second.Ampere), Q.ElectricDipoleMoment.Of(Value, U.ElectricDipoleMomentUnit.Kilo.Meter.Second.Ampere))
                .SetName("ElectricDipoleMoment_Kilo_MeterSecondAmpere_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricDisplacementField)Value.Ampere.Second.Per.Meter.Squared), Q.ElectricDisplacementField.Of(Value, U.ElectricDisplacementFieldUnit.Ampere.Second.Per.Meter.Squared))
                .SetName("ElectricDisplacementField_AmpereSecondPerMeterSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricDisplacementField)Value.Kilo.Ampere.Second.Per.Meter.Squared), Q.ElectricDisplacementField.Of(Value, U.ElectricDisplacementFieldUnit.Kilo.Ampere.Second.Per.Meter.Squared))
                .SetName("ElectricDisplacementField_Kilo_AmpereSecondPerMeterSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricFieldStrength)Value.Gram.Meter.Per.Second.Cubed.Ampere), Q.ElectricFieldStrength.Of(Value, U.ElectricFieldStrengthUnit.Gram.Meter.Per.Second.Cubed.Ampere))
                .SetName("ElectricFieldStrength_GramMeterPerSecondCubedAmpere_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricFieldStrength)Value.Kilo.Gram.Meter.Per.Second.Cubed.Ampere), Q.ElectricFieldStrength.Of(Value, U.ElectricFieldStrengthUnit.Kilo.Gram.Meter.Per.Second.Cubed.Ampere))
                .SetName("ElectricFieldStrength_Kilo_GramMeterPerSecondCubedAmpere_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricPotential)Value.Volt), Q.ElectricPotential.Of(Value, U.ElectricPotentialUnit.Volt))
                .SetName("ElectricPotential_Volt_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricPotential)Value.Kilo.Volt), Q.ElectricPotential.Of(Value, U.ElectricPotentialUnit.Kilo.Volt))
                .SetName("ElectricPotential_Kilo_Volt_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricPotentialDifference)Value.Volt), Q.ElectricPotentialDifference.Of(Value, U.ElectricPotentialDifferenceUnit.Volt))
                .SetName("ElectricPotentialDifference_Volt_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ElectricPotentialDifference)Value.Kilo.Volt), Q.ElectricPotentialDifference.Of(Value, U.ElectricPotentialDifferenceUnit.Kilo.Volt))
                .SetName("ElectricPotentialDifference_Kilo_Volt_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Energy)Value.Btu), Q.Energy.Of(Value, U.EnergyUnit.Btu))
                .SetName("Energy_Btu_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Energy)Value.Kilo.Btu), Q.Energy.Of(Value, U.EnergyUnit.Kilo.Btu))
                .SetName("Energy_Kilo_Btu_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.EnergyDensity)Value.Gram.Per.Meter.Second.Squared), Q.EnergyDensity.Of(Value, U.EnergyDensityUnit.Gram.Per.Meter.Second.Squared))
                .SetName("EnergyDensity_GramPerMeterSecondSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.EnergyDensity)Value.Kilo.Gram.Per.Meter.Second.Squared), Q.EnergyDensity.Of(Value, U.EnergyDensityUnit.Kilo.Gram.Per.Meter.Second.Squared))
                .SetName("EnergyDensity_Kilo_GramPerMeterSecondSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Entropy)Value.Gram.Meter.Squared.Per.Second.Squared.Kelvin), Q.Entropy.Of(Value, U.EntropyUnit.Gram.Meter.Squared.Per.Second.Squared.Kelvin))
                .SetName("Entropy_GramMeterSquaredPerSecondSquaredKelvin_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Entropy)Value.Kilo.Gram.Meter.Squared.Per.Second.Squared.Kelvin), Q.Entropy.Of(Value, U.EntropyUnit.Kilo.Gram.Meter.Squared.Per.Second.Squared.Kelvin))
                .SetName("Entropy_Kilo_GramMeterSquaredPerSecondSquaredKelvin_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.EquivalentDose)Value.RöntgenEquivalentMan), Q.EquivalentDose.Of(Value, U.EquivalentDoseUnit.RöntgenEquivalentMan))
                .SetName("EquivalentDose_RöntgenEquivalentMan_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.EquivalentDose)Value.Kilo.RöntgenEquivalentMan), Q.EquivalentDose.Of(Value, U.EquivalentDoseUnit.Kilo.RöntgenEquivalentMan))
                .SetName("EquivalentDose_Kilo_RöntgenEquivalentMan_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Force)Value.Dyne), Q.Force.Of(Value, U.ForceUnit.Dyne))
                .SetName("Force_Dyne_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Force)Value.Kilo.Dyne), Q.Force.Of(Value, U.ForceUnit.Kilo.Dyne))
                .SetName("Force_Kilo_Dyne_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Frequency)Value.Hertz), Q.Frequency.Of(Value, U.FrequencyUnit.Hertz))
                .SetName("Frequency_Hertz_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Frequency)Value.Kilo.Hertz), Q.Frequency.Of(Value, U.FrequencyUnit.Kilo.Hertz))
                .SetName("Frequency_Kilo_Hertz_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.HalfLife)Value.Second), Q.HalfLife.Of(Value, U.HalfLifeUnit.Second))
                .SetName("HalfLife_Second_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.HalfLife)Value.Kilo.Second), Q.HalfLife.Of(Value, U.HalfLifeUnit.Kilo.Second))
                .SetName("HalfLife_Kilo_Second_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Heat)Value.Btu), Q.Heat.Of(Value, U.HeatUnit.Btu))
                .SetName("Heat_Btu_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Heat)Value.Kilo.Btu), Q.Heat.Of(Value, U.HeatUnit.Kilo.Btu))
                .SetName("Heat_Kilo_Btu_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.HeatCapacity)Value.Gram.Meter.Squared.Per.Second.Squared.Kelvin), Q.HeatCapacity.Of(Value, U.HeatCapacityUnit.Gram.Meter.Squared.Per.Second.Squared.Kelvin))
                .SetName("HeatCapacity_GramMeterSquaredPerSecondSquaredKelvin_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.HeatCapacity)Value.Kilo.Gram.Meter.Squared.Per.Second.Squared.Kelvin), Q.HeatCapacity.Of(Value, U.HeatCapacityUnit.Kilo.Gram.Meter.Squared.Per.Second.Squared.Kelvin))
                .SetName("HeatCapacity_Kilo_GramMeterSquaredPerSecondSquaredKelvin_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.HeatFlux)Value.Gram.Per.Second.Cubed), Q.HeatFlux.Of(Value, U.HeatFluxUnit.Gram.Per.Second.Cubed))
                .SetName("HeatFlux_GramPerSecondCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.HeatFlux)Value.Kilo.Gram.Per.Second.Cubed), Q.HeatFlux.Of(Value, U.HeatFluxUnit.Kilo.Gram.Per.Second.Cubed))
                .SetName("HeatFlux_Kilo_GramPerSecondCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Illuminance)Value.Lux), Q.Illuminance.Of(Value, U.IlluminanceUnit.Lux))
                .SetName("Illuminance_Lux_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Illuminance)Value.Kilo.Lux), Q.Illuminance.Of(Value, U.IlluminanceUnit.Kilo.Lux))
                .SetName("Illuminance_Kilo_Lux_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impedance)Value.Ohm), Q.Impedance.Of(Value, U.ImpedanceUnit.Ohm))
                .SetName("Impedance_Ohm_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impedance)Value.Kilo.Ohm), Q.Impedance.Of(Value, U.ImpedanceUnit.Kilo.Ohm))
                .SetName("Impedance_Kilo_Ohm_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impulse)Value.Gram.Meter.Per.Second), Q.Impulse.Of(Value, U.ImpulseUnit.Gram.Meter.Per.Second))
                .SetName("Impulse_GramMeterPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impulse)Value.Kilo.Gram.Meter.Per.Second), Q.Impulse.Of(Value, U.ImpulseUnit.Kilo.Gram.Meter.Per.Second))
                .SetName("Impulse_Kilo_GramMeterPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impulse)Value.Newton.Second), Q.Impulse.Of(Value, U.ImpulseUnit.Newton.Second))
                .SetName("Impulse_NewtonSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impulse)Value.Kilo.Newton.Second), Q.Impulse.Of(Value, U.ImpulseUnit.Kilo.Newton.Second))
                .SetName("Impulse_Kilo_NewtonSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impulse)Value.Dyne.Second), Q.Impulse.Of(Value, U.ImpulseUnit.Dyne.Second))
                .SetName("Impulse_DyneSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impulse)Value.Kilo.Dyne.Second), Q.Impulse.Of(Value, U.ImpulseUnit.Kilo.Dyne.Second))
                .SetName("Impulse_Kilo_DyneSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impulse)Value.Kip.Second), Q.Impulse.Of(Value, U.ImpulseUnit.Kip.Second))
                .SetName("Impulse_KipSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Impulse)Value.PoundForce.Hour), Q.Impulse.Of(Value, U.ImpulseUnit.PoundForce.Hour))
                .SetName("Impulse_PoundForceHour_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Inductance)Value.Henry), Q.Inductance.Of(Value, U.InductanceUnit.Henry))
                .SetName("Inductance_Henry_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Inductance)Value.Kilo.Henry), Q.Inductance.Of(Value, U.InductanceUnit.Kilo.Henry))
                .SetName("Inductance_Kilo_Henry_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Information)Value.Byte), Q.Information.Of(Value, U.InformationUnit.Byte))
                .SetName("Information_Byte_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Information)Value.Kilo.Byte), Q.Information.Of(Value, U.InformationUnit.Kilo.Byte))
                .SetName("Information_Kilo_Byte_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Information)Value.Kibi.Byte), Q.Information.Of(Value, U.InformationUnit.Kibi.Byte))
                .SetName("Information_Kibi_Byte_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.InformationRate)Value.Bit.Per.Second), Q.InformationRate.Of(Value, U.InformationRateUnit.Bit.Per.Second))
                .SetName("InformationRate_Bit_Per_Second_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.InformationRate)Value.Kilo.Bit.Per.Second), Q.InformationRate.Of(Value, U.InformationRateUnit.Kilo.Bit.Per.Second))
                .SetName("InformationRate_Kilo_Bit_Per_Second_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Intensity)Value.Gram.Per.Second.Cubed), Q.Intensity.Of(Value, U.IntensityUnit.Gram.Per.Second.Cubed))
                .SetName("Intensity_GramPerSecondCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Intensity)Value.Kilo.Gram.Per.Second.Cubed), Q.Intensity.Of(Value, U.IntensityUnit.Kilo.Gram.Per.Second.Cubed))
                .SetName("Intensity_Kilo_GramPerSecondCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Irradiance)Value.Gram.Per.Second.Cubed), Q.Irradiance.Of(Value, U.IrradianceUnit.Gram.Per.Second.Cubed))
                .SetName("Irradiance_GramPerSecondCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Irradiance)Value.Kilo.Gram.Per.Second.Cubed), Q.Irradiance.Of(Value, U.IrradianceUnit.Kilo.Gram.Per.Second.Cubed))
                .SetName("Irradiance_Kilo_GramPerSecondCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Jerk)Value.Meter.Per.Second.Cubed), Q.Jerk.Of(Value, U.JerkUnit.Meter.Per.Second.Cubed))
                .SetName("Jerk_MeterPerSecondCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Jerk)Value.Kilo.Meter.Per.Second.Cubed), Q.Jerk.Of(Value, U.JerkUnit.Kilo.Meter.Per.Second.Cubed))
                .SetName("Jerk_Kilo_MeterPerSecondCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.KinematicViscosity)Value.Stoke), Q.KinematicViscosity.Of(Value, U.KinematicViscosityUnit.Stoke))
                .SetName("KinematicViscosity_Stoke_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.KinematicViscosity)Value.Kilo.Stoke), Q.KinematicViscosity.Of(Value, U.KinematicViscosityUnit.Kilo.Stoke))
                .SetName("KinematicViscosity_Kilo_Stoke_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Length)Value.Meter), Q.Length.Of(Value, U.LengthUnit.Meter))
                .SetName("Length_Meter_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Length)Value.Kilo.Meter), Q.Length.Of(Value, U.LengthUnit.Kilo.Meter))
                .SetName("Length_Kilo_Meter_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.LinearDensity)Value.Tex), Q.LinearDensity.Of(Value, U.LinearDensityUnit.Tex))
                .SetName("LinearDensity_Tex_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.LinearDensity)Value.Kilo.Tex), Q.LinearDensity.Of(Value, U.LinearDensityUnit.Kilo.Tex))
                .SetName("LinearDensity_Kilo_Tex_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.LuminousFlux)Value.Candela.Steradian), Q.LuminousFlux.Of(Value, U.LuminousFluxUnit.Candela.Steradian))
                .SetName("LuminousFlux_CandelaSteradian_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.LuminousFlux)Value.Kilo.Candela.Steradian), Q.LuminousFlux.Of(Value, U.LuminousFluxUnit.Kilo.Candela.Steradian))
                .SetName("LuminousFlux_Kilo_CandelaSteradian_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.LuminousIntensity)Value.Candela), Q.LuminousIntensity.Of(Value, U.LuminousIntensityUnit.Candela))
                .SetName("LuminousIntensity_Candela_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.LuminousIntensity)Value.Kilo.Candela), Q.LuminousIntensity.Of(Value, U.LuminousIntensityUnit.Kilo.Candela))
                .SetName("LuminousIntensity_Kilo_Candela_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticFieldStrength)Value.Ampere.Per.Meter), Q.MagneticFieldStrength.Of(Value, U.MagneticFieldStrengthUnit.Ampere.Per.Meter))
                .SetName("MagneticFieldStrength_AmperePerMeter_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticFieldStrength)Value.Kilo.Ampere.Per.Meter), Q.MagneticFieldStrength.Of(Value, U.MagneticFieldStrengthUnit.Kilo.Ampere.Per.Meter))
                .SetName("MagneticFieldStrength_Kilo_AmperePerMeter_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticFlux)Value.Weber), Q.MagneticFlux.Of(Value, U.MagneticFluxUnit.Weber))
                .SetName("MagneticFlux_Weber_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticFlux)Value.Kilo.Weber), Q.MagneticFlux.Of(Value, U.MagneticFluxUnit.Kilo.Weber))
                .SetName("MagneticFlux_Kilo_Weber_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticFluxDensity)Value.Tesla), Q.MagneticFluxDensity.Of(Value, U.MagneticFluxDensityUnit.Tesla))
                .SetName("MagneticFluxDensity_Tesla_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticFluxDensity)Value.Kilo.Tesla), Q.MagneticFluxDensity.Of(Value, U.MagneticFluxDensityUnit.Kilo.Tesla))
                .SetName("MagneticFluxDensity_Kilo_Tesla_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticMoment)Value.Ampere.Meter.Squared), Q.MagneticMoment.Of(Value, U.MagneticMomentUnit.Ampere.Meter.Squared))
                .SetName("MagneticMoment_AmpereMeterSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticMoment)Value.Kilo.Ampere.Meter.Squared), Q.MagneticMoment.Of(Value, U.MagneticMomentUnit.Kilo.Ampere.Meter.Squared))
                .SetName("MagneticMoment_Kilo_AmpereMeterSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticReluctance)Value.Second.Squared.Ampere.Squared.Per.Kilo.Gram.Meter.Squared), Q.MagneticReluctance.Of(Value, U.MagneticReluctanceUnit.Second.Squared.Ampere.Squared.Per.Kilo.Gram.Meter.Squared))
                .SetName("MagneticReluctance_SecondSquaredAmpereSquaredPerKiloGramMeterSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MagneticReluctance)Value.Kilo.Second.Squared.Ampere.Squared.Per.Kilo.Gram.Meter.Squared), Q.MagneticReluctance.Of(Value, U.MagneticReluctanceUnit.Kilo.Second.Squared.Ampere.Squared.Per.Kilo.Gram.Meter.Squared))
                .SetName("MagneticReluctance_Kilo_SecondSquaredAmpereSquaredPerKiloGramMeterSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Magnetization)Value.Ampere.Per.Meter), Q.Magnetization.Of(Value, U.MagnetizationUnit.Ampere.Per.Meter))
                .SetName("Magnetization_AmperePerMeter_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Magnetization)Value.Kilo.Ampere.Per.Meter), Q.Magnetization.Of(Value, U.MagnetizationUnit.Kilo.Ampere.Per.Meter))
                .SetName("Magnetization_Kilo_AmperePerMeter_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Mass)Value.Gram), Q.Mass.Of(Value, U.MassUnit.Gram))
                .SetName("Mass_Gram_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Mass)Value.Kilo.Gram), Q.Mass.Of(Value, U.MassUnit.Kilo.Gram))
                .SetName("Mass_Kilo_Gram_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MassConcentration)Value.Gram.Per.Kilo.Gram), Q.MassConcentration.Of(Value, U.MassConcentrationUnit.Gram.Per.Kilo.Gram))
                .SetName("MassConcentration_GramPerKiloGram_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MassConcentration)Value.Kilo.Gram.Per.Kilo.Gram), Q.MassConcentration.Of(Value, U.MassConcentrationUnit.Kilo.Gram.Per.Kilo.Gram))
                .SetName("MassConcentration_Kilo_GramPerKiloGram_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MassFlow)Value.Gram.Per.Second), Q.MassFlow.Of(Value, U.MassFlowUnit.Gram.Per.Second))
                .SetName("MassFlow_GramPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MassFlow)Value.Kilo.Gram.Per.Second), Q.MassFlow.Of(Value, U.MassFlowUnit.Kilo.Gram.Per.Second))
                .SetName("MassFlow_Kilo_GramPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MolarConcentration)Value.Mole.Per.Meter.Cubed), Q.MolarConcentration.Of(Value, U.MolarConcentrationUnit.Mole.Per.Meter.Cubed))
                .SetName("MolarConcentration_MolePerMeterCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MolarConcentration)Value.Kilo.Mole.Per.Meter.Cubed), Q.MolarConcentration.Of(Value, U.MolarConcentrationUnit.Kilo.Mole.Per.Meter.Cubed))
                .SetName("MolarConcentration_Kilo_MolePerMeterCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MolarEnergy)Value.Gram.Meter.Squared.Per.Second.Squared.Mole), Q.MolarEnergy.Of(Value, U.MolarEnergyUnit.Gram.Meter.Squared.Per.Second.Squared.Mole))
                .SetName("MolarEnergy_GramMeterSquaredPerSecondSquaredMole_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MolarEnergy)Value.Kilo.Gram.Meter.Squared.Per.Second.Squared.Mole), Q.MolarEnergy.Of(Value, U.MolarEnergyUnit.Kilo.Gram.Meter.Squared.Per.Second.Squared.Mole))
                .SetName("MolarEnergy_Kilo_GramMeterSquaredPerSecondSquaredMole_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MomentOfInertia)Value.Gram.Meter.Squared), Q.MomentOfInertia.Of(Value, U.MomentOfInertiaUnit.Gram.Meter.Squared))
                .SetName("MomentOfInertia_GramMeterSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.MomentOfInertia)Value.Kilo.Gram.Meter.Squared), Q.MomentOfInertia.Of(Value, U.MomentOfInertiaUnit.Kilo.Gram.Meter.Squared))
                .SetName("MomentOfInertia_Kilo_GramMeterSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Momentum)Value.Gram.Meter.Per.Second), Q.Momentum.Of(Value, U.MomentumUnit.Gram.Meter.Per.Second))
                .SetName("Momentum_GramMeterPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Momentum)Value.Kilo.Gram.Meter.Per.Second), Q.Momentum.Of(Value, U.MomentumUnit.Kilo.Gram.Meter.Per.Second))
                .SetName("Momentum_Kilo_GramMeterPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.OpticalPower)Value.Diopter), Q.OpticalPower.Of(Value, U.OpticalPowerUnit.Diopter))
                .SetName("OpticalPower_Diopter_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.OpticalPower)Value.Kilo.Diopter), Q.OpticalPower.Of(Value, U.OpticalPowerUnit.Kilo.Diopter))
                .SetName("OpticalPower_Kilo_Diopter_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Permeability)Value.Gram.Meter.Per.Second.Squared.Ampere.Squared), Q.Permeability.Of(Value, U.PermeabilityUnit.Gram.Meter.Per.Second.Squared.Ampere.Squared))
                .SetName("Permeability_GramMeterPerSecondSquaredAmpereSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Permeability)Value.Kilo.Gram.Meter.Per.Second.Squared.Ampere.Squared), Q.Permeability.Of(Value, U.PermeabilityUnit.Kilo.Gram.Meter.Per.Second.Squared.Ampere.Squared))
                .SetName("Permeability_Kilo_GramMeterPerSecondSquaredAmpereSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Permittivity)Value.Ampere.Squared.Second.ToTheFourthPower.Per.Kilo.Gram.Meter.Cubed), Q.Permittivity.Of(Value, U.PermittivityUnit.Ampere.Squared.Second.ToTheFourthPower.Per.Kilo.Gram.Meter.Cubed))
                .SetName("Permittivity_AmpereSquaredSecondToTheFourthPowerPerKiloGramMeterCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Permittivity)Value.Kilo.Ampere.Squared.Second.ToTheFourthPower.Per.Kilo.Gram.Meter.Cubed), Q.Permittivity.Of(Value, U.PermittivityUnit.Kilo.Ampere.Squared.Second.ToTheFourthPower.Per.Kilo.Gram.Meter.Cubed))
                .SetName("Permittivity_Kilo_AmpereSquaredSecondToTheFourthPowerPerKiloGramMeterCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Pop)Value.Meter.Per.Second.ToTheSixthPower), Q.Pop.Of(Value, U.PopUnit.Meter.Per.Second.ToTheSixthPower))
                .SetName("Pop_MeterPerSecondToTheSixthPower_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Pop)Value.Kilo.Meter.Per.Second.ToTheSixthPower), Q.Pop.Of(Value, U.PopUnit.Kilo.Meter.Per.Second.ToTheSixthPower))
                .SetName("Pop_Kilo_MeterPerSecondToTheSixthPower_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Power)Value.Watt), Q.Power.Of(Value, U.PowerUnit.Watt))
                .SetName("Power_Watt_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Power)Value.Kilo.Watt), Q.Power.Of(Value, U.PowerUnit.Kilo.Watt))
                .SetName("Power_Kilo_Watt_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Pressure)Value.Bar), Q.Pressure.Of(Value, U.PressureUnit.Bar))
                .SetName("Pressure_Bar_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Pressure)Value.Kilo.Bar), Q.Pressure.Of(Value, U.PressureUnit.Kilo.Bar))
                .SetName("Pressure_Kilo_Bar_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.PressureGradient)Value.Pascal.Per.Meter), Q.PressureGradient.Of(Value, U.PressureGradientUnit.Pascal.Per.Meter))
                .SetName("PressureGradient_PascalPerMeter_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.PressureGradient)Value.Kilo.Pascal.Per.Meter), Q.PressureGradient.Of(Value, U.PressureGradientUnit.Kilo.Pascal.Per.Meter))
                .SetName("PressureGradient_Kilo_PascalPerMeter_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Radiance)Value.Watt.Per.Steradian.Per.Meter.Squared), Q.Radiance.Of(Value, U.RadianceUnit.Watt.Per.Steradian.Per.Meter.Squared))
                .SetName("Radiance_WattPerSteradianPerMeterSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Radiance)Value.Kilo.Watt.Per.Steradian.Per.Meter.Squared), Q.Radiance.Of(Value, U.RadianceUnit.Kilo.Watt.Per.Steradian.Per.Meter.Squared))
                .SetName("Radiance_Kilo_WattPerSteradianPerMeterSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.RadiantIntensity)Value.Watt.Per.Steradian), Q.RadiantIntensity.Of(Value, U.RadiantIntensityUnit.Watt.Per.Steradian))
                .SetName("RadiantIntensity_WattPerSteradian_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.RadiantIntensity)Value.Kilo.Watt.Per.Steradian), Q.RadiantIntensity.Of(Value, U.RadiantIntensityUnit.Kilo.Watt.Per.Steradian))
                .SetName("RadiantIntensity_Kilo_WattPerSteradian_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Radioactivity)Value.Becquerel), Q.Radioactivity.Of(Value, U.RadioactivityUnit.Becquerel))
                .SetName("Radioactivity_Becquerel_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Radioactivity)Value.Kilo.Becquerel), Q.Radioactivity.Of(Value, U.RadioactivityUnit.Kilo.Becquerel))
                .SetName("Radioactivity_Kilo_Becquerel_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ReactionRate)Value.Mole.Per.Meter.Cubed.Per.Second), Q.ReactionRate.Of(Value, U.ReactionRateUnit.Mole.Per.Meter.Cubed.Per.Second))
                .SetName("ReactionRate_MolePerMeterCubedPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ReactionRate)Value.Kilo.Mole.Per.Meter.Cubed.Per.Second), Q.ReactionRate.Of(Value, U.ReactionRateUnit.Kilo.Mole.Per.Meter.Cubed.Per.Second))
                .SetName("ReactionRate_Kilo_MolePerMeterCubedPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Snap)Value.Meter.Per.Second.ToTheFourthPower), Q.Snap.Of(Value, U.SnapUnit.Meter.Per.Second.ToTheFourthPower))
                .SetName("Snap_MeterPerSecondToTheFourthPower_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Snap)Value.Kilo.Meter.Per.Second.ToTheFourthPower), Q.Snap.Of(Value, U.SnapUnit.Kilo.Meter.Per.Second.ToTheFourthPower))
                .SetName("Snap_Kilo_MeterPerSecondToTheFourthPower_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.SolidAngle)Value.Steradian), Q.SolidAngle.Of(Value, U.SolidAngleUnit.Steradian))
                .SetName("SolidAngle_Steradian_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.SolidAngle)Value.Kilo.Steradian), Q.SolidAngle.Of(Value, U.SolidAngleUnit.Kilo.Steradian))
                .SetName("SolidAngle_Kilo_Steradian_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.SpecificHeatCapacity)Value.Joule.Per.Kelvin.Kilo.Gram), Q.SpecificHeatCapacity.Of(Value, U.SpecificHeatCapacityUnit.Joule.Per.Kelvin.Kilo.Gram))
                .SetName("SpecificHeatCapacity_JoulePerKelvinKiloGram_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.SpecificHeatCapacity)Value.Kilo.Joule.Per.Kelvin.Kilo.Gram), Q.SpecificHeatCapacity.Of(Value, U.SpecificHeatCapacityUnit.Kilo.Joule.Per.Kelvin.Kilo.Gram))
                .SetName("SpecificHeatCapacity_Kilo_JoulePerKelvinKiloGram_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Temperature)Value.Kelvin), Q.Temperature.Of(Value, U.TemperatureUnit.Kelvin))
                .SetName("Temperature_Kelvin_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Temperature)Value.Kilo.Kelvin), Q.Temperature.Of(Value, U.TemperatureUnit.Kilo.Kelvin))
                .SetName("Temperature_Kilo_Kelvin_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.TemperatureDifference)Value.Kelvin), Q.TemperatureDifference.Of(Value, U.TemperatureDifferenceUnit.Kelvin))
                .SetName("TemperatureDifference_Kelvin_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.TemperatureDifference)Value.Kilo.Kelvin), Q.TemperatureDifference.Of(Value, U.TemperatureDifferenceUnit.Kilo.Kelvin))
                .SetName("TemperatureDifference_Kilo_Kelvin_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.TemperatureGradient)Value.Kelvin.Per.Meter), Q.TemperatureGradient.Of(Value, U.TemperatureGradientUnit.Kelvin.Per.Meter))
                .SetName("TemperatureGradient_KelvinPerMeter_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.TemperatureGradient)Value.Kilo.Kelvin.Per.Meter), Q.TemperatureGradient.Of(Value, U.TemperatureGradientUnit.Kilo.Kelvin.Per.Meter))
                .SetName("TemperatureGradient_Kilo_KelvinPerMeter_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ThermalConductivity)Value.Watt.Per.Meter.Kelvin), Q.ThermalConductivity.Of(Value, U.ThermalConductivityUnit.Watt.Per.Meter.Kelvin))
                .SetName("ThermalConductivity_WattPerMeterKelvin_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ThermalConductivity)Value.Kilo.Watt.Per.Meter.Kelvin), Q.ThermalConductivity.Of(Value, U.ThermalConductivityUnit.Kilo.Watt.Per.Meter.Kelvin))
                .SetName("ThermalConductivity_Kilo_WattPerMeterKelvin_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ThermalInsulance)Value.Meter.Squared.Kelvin.Per.Watt), Q.ThermalInsulance.Of(Value, U.ThermalInsulanceUnit.Meter.Squared.Kelvin.Per.Watt))
                .SetName("ThermalInsulance_MeterSquaredKelvinPerWatt_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ThermalResistance)Value.Kelvin.Per.Watt), Q.ThermalResistance.Of(Value, U.ThermalResistanceUnit.Kelvin.Per.Watt))
                .SetName("ThermalResistance_KelvinPerWatt_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ThermalResistance)Value.Kilo.Kelvin.Per.Watt), Q.ThermalResistance.Of(Value, U.ThermalResistanceUnit.Kilo.Kelvin.Per.Watt))
                .SetName("ThermalResistance_Kilo_KelvinPerWatt_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ThermalResistivity)Value.Kelvin.Meter.Per.Watt), Q.ThermalResistivity.Of(Value, U.ThermalResistivityUnit.Kelvin.Meter.Per.Watt))
                .SetName("ThermalResistivity_KelvinMeterPerWatt_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.ThermalResistivity)Value.Kilo.Kelvin.Meter.Per.Watt), Q.ThermalResistivity.Of(Value, U.ThermalResistivityUnit.Kilo.Kelvin.Meter.Per.Watt))
                .SetName("ThermalResistivity_Kilo_KelvinMeterPerWatt_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Time)Value.Second), Q.Time.Of(Value, U.TimeUnit.Second))
                .SetName("Time_Second_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Time)Value.Kilo.Second), Q.Time.Of(Value, U.TimeUnit.Kilo.Second))
                .SetName("Time_Kilo_Second_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Torque)Value.Gram.Meter.Squared.Per.Second.Squared), Q.Torque.Of(Value, U.TorqueUnit.Gram.Meter.Squared.Per.Second.Squared))
                .SetName("Torque_GramMeterSquaredPerSecondSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Torque)Value.Kilo.Gram.Meter.Squared.Per.Second.Squared), Q.Torque.Of(Value, U.TorqueUnit.Kilo.Gram.Meter.Squared.Per.Second.Squared))
                .SetName("Torque_Kilo_GramMeterSquaredPerSecondSquared_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Torque)Value.Newton.Meter), Q.Torque.Of(Value, U.TorqueUnit.Newton.Meter))
                .SetName("Torque_NewtonMeter_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Velocity)Value.Foot.Per.Minute), Q.Velocity.Of(Value, U.VelocityUnit.Foot.Per.Minute))
                .SetName("Velocity_FootPerMinute_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Velocity)Value.Kilo.Meter.Per.Hour), Q.Velocity.Of(Value, U.VelocityUnit.Kilo.Meter.Per.Hour))
                .SetName("Velocity_Kilo_MeterPerHour_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Velocity)Value.Meter.Per.Second), Q.Velocity.Of(Value, U.VelocityUnit.Meter.Per.Second))
                .SetName("Velocity_MeterPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Velocity)Value.Kilo.Meter.Per.Second), Q.Velocity.Of(Value, U.VelocityUnit.Kilo.Meter.Per.Second))
                .SetName("Velocity_Kilo_MeterPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Voltage)Value.Volt), Q.Voltage.Of(Value, U.VoltageUnit.Volt))
                .SetName("Voltage_Volt_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Voltage)Value.Kilo.Volt), Q.Voltage.Of(Value, U.VoltageUnit.Kilo.Volt))
                .SetName("Voltage_Kilo_Volt_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Volume)Value.Liter), Q.Volume.Of(Value, U.VolumeUnit.Liter))
                .SetName("Volume_Liter_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Volume)Value.Kilo.Liter), Q.Volume.Of(Value, U.VolumeUnit.Kilo.Liter))
                .SetName("Volume_Kilo_Liter_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.VolumeConcentration)Value.Meter.Cubed.Per.Meter.Cubed), Q.VolumeConcentration.Of(Value, U.VolumeConcentrationUnit.Meter.Cubed.Per.Meter.Cubed))
                .SetName("VolumeConcentration_MeterCubedPerMeterCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.VolumeConcentration)Value.Kilo.Meter.Cubed.Per.Meter.Cubed), Q.VolumeConcentration.Of(Value, U.VolumeConcentrationUnit.Kilo.Meter.Cubed.Per.Meter.Cubed))
                .SetName("VolumeConcentration_Kilo_MeterCubedPerMeterCubed_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.VolumeFlow)Value.Meter.Cubed.Per.Second), Q.VolumeFlow.Of(Value, U.VolumeFlowUnit.Meter.Cubed.Per.Second))
                .SetName("VolumeFlow_MeterCubedPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.VolumeFlow)Value.Kilo.Meter.Cubed.Per.Second), Q.VolumeFlow.Of(Value, U.VolumeFlowUnit.Kilo.Meter.Cubed.Per.Second))
                .SetName("VolumeFlow_Kilo_MeterCubedPerSecond_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Weight)Value.Dyne), Q.Weight.Of(Value, U.WeightUnit.Dyne))
                .SetName("Weight_Dyne_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Weight)Value.Kilo.Dyne), Q.Weight.Of(Value, U.WeightUnit.Kilo.Dyne))
                .SetName("Weight_Kilo_Dyne_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Work)Value.Btu), Q.Work.Of(Value, U.WorkUnit.Btu))
                .SetName("Work_Btu_Default");
            yield return new TestCaseData((System.Func<object>)(() => (Q.Work)Value.Kilo.Btu), Q.Work.Of(Value, U.WorkUnit.Kilo.Btu))
                .SetName("Work_Kilo_Btu_Default");
        }

        [TestCaseSource(nameof(GenericQuantityCases))]
        public void Builder_CreatesGenericQuantity(System.Func<object> build, object expected)
        {
            Assert.That(build(), Is.EqualTo(expected));
        }

        [TestCaseSource(nameof(DefaultQuantityCases))]
        public void Builder_CreatesDefaultQuantity(System.Func<object> build, object expected)
        {
            Assert.That(build(), Is.EqualTo(expected));
        }
    }
}
