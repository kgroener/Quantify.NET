using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Q = I*t, W = Q*V, C = Q/V, F = q*E, p = q*d, rho = Q/V, D = Q/A (BIPM SI Brochure 9th ed.; NIST SP 811). e*1 V = 1.602176634e-19 J (CODATA 2018).
    public class ElectricChargeOperatorTests
    {
        [Test]
        public void Time_MultipliedByCurrent_IsCharge()
        {
            var left = new Time(3600, TimeUnit.BaseUnit);
            var right = new ElectricCurrent(1, ElectricCurrentUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 3600, ElectricChargeUnit.BaseUnit.ToString());
        }

        [Test]
        public void ElementaryCharge_MultipliedByOneVolt_IsElectronVoltInJoule()
        {
            var left = new ElectricCharge(1.602176634e-19, ElectricChargeUnit.BaseUnit);
            var right = new ElectricPotentialDifference(1, ElectricPotentialDifferenceUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 1.602176634e-19, EnergyUnit.BaseUnit.ToString());
        }

        [Test]
        public void PotentialDifference_MultipliedByCharge_IsEnergy()
        {
            var left = new ElectricPotentialDifference(12, ElectricPotentialDifferenceUnit.BaseUnit);
            var right = new ElectricCharge(5, ElectricChargeUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 60, EnergyUnit.BaseUnit.ToString());
        }

        [Test]
        public void Charge_DividedByPotentialDifference_IsCapacitance()
        {
            var left = new ElectricCharge(0.01, ElectricChargeUnit.BaseUnit);
            var right = new ElectricPotentialDifference(10, ElectricPotentialDifferenceUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 0.001, CapacitanceUnit.BaseUnit.ToString());
        }

        [Test]
        public void Charge_DividedByCapacitance_IsPotential()
        {
            var left = new ElectricCharge(0.01, ElectricChargeUnit.BaseUnit);
            var right = new Capacitance(0.001, CapacitanceUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 10, ElectricPotentialUnit.BaseUnit.ToString());
        }

        [Test]
        public void Energy_DividedByCharge_IsPotentialDifference()
        {
            var left = new Energy(60, EnergyUnit.BaseUnit);
            var right = new ElectricCharge(5, ElectricChargeUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 12, ElectricPotentialDifferenceUnit.BaseUnit.ToString());
        }

        [Test]
        public void Charge_MultipliedByFieldStrength_IsForce()
        {
            var left = new ElectricCharge(2e-6, ElectricChargeUnit.BaseUnit);
            var right = new ElectricFieldStrength(5000, ElectricFieldStrengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 0.01, ForceUnit.BaseUnit.ToString());
        }

        [Test]
        public void Charge_MultipliedByLength_IsDipoleMoment()
        {
            var left = new ElectricCharge(1.602176634e-19, ElectricChargeUnit.BaseUnit);
            var right = new Length(1e-10, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 1.602176634e-29, ElectricDipoleMomentUnit.BaseUnit.ToString());
        }

        [Test]
        public void Length_MultipliedByCharge_IsDipoleMoment()
        {
            var left = new Length(1e-10, LengthUnit.BaseUnit);
            var right = new ElectricCharge(1.602176634e-19, ElectricChargeUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 1.602176634e-29, ElectricDipoleMomentUnit.BaseUnit.ToString());
        }

        [Test]
        public void Charge_DividedByVolume_IsChargeDensity()
        {
            var left = new ElectricCharge(6, ElectricChargeUnit.BaseUnit);
            var right = new Volume(2, VolumeUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 3, ElectricChargeDensityUnit.BaseUnit.ToString());
        }

        [Test]
        public void Charge_DividedByArea_IsDisplacementField()
        {
            var left = new ElectricCharge(6, ElectricChargeUnit.BaseUnit);
            var right = new Area(3, AreaUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2, ElectricDisplacementFieldUnit.BaseUnit.ToString());
        }
    }
}
