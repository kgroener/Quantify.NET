using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // P = W/t, F = W/s, D = E/m, u = E/V, S = Q/T, Em = E/n, E = h*f; BIPM SI Brochure 9th ed.; NIST SP 811; CODATA 2018 (h = 6.62607015e-34 J*s).
    public class EnergyOperatorTests
    {
        [Test]
        public void Energy_DividedByTime_IsPower()
        {
            var left = new Energy(3600, EnergyUnit.BaseUnit);
            var right = new Time(60, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 60, PowerUnit.BaseUnit.ToString());
        }

        [Test]
        public void Energy_DividedByPower_IsTime()
        {
            var left = new Energy(3600, EnergyUnit.BaseUnit);
            var right = new Power(60, PowerUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 60, TimeUnit.BaseUnit.ToString());
        }

        [Test]
        public void Energy_DividedByLength_IsForce()
        {
            var left = new Energy(100, EnergyUnit.BaseUnit);
            var right = new Length(4, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 25, ForceUnit.BaseUnit.ToString());
        }

        [Test]
        public void Energy_DividedByForce_IsLength()
        {
            var left = new Energy(100, EnergyUnit.BaseUnit);
            var right = new Force(25, ForceUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 4, LengthUnit.BaseUnit.ToString());
        }

        [Test]
        public void Energy_DividedByMass_IsAbsorbedDose()
        {
            var left = new Energy(14, EnergyUnit.BaseUnit);
            var right = new Mass(70, MassUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 0.2, AbsorbedDoseUnit.BaseUnit.ToString());
        }

        [Test]
        public void Energy_DividedByAbsorbedDose_IsMass()
        {
            var left = new Energy(14, EnergyUnit.BaseUnit);
            var right = new AbsorbedDose(0.2, AbsorbedDoseUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 70, MassUnit.BaseUnit.ToString());
        }

        [Test]
        public void Energy_DividedByVolume_IsEnergyDensity()
        {
            var left = new Energy(500, EnergyUnit.BaseUnit);
            var right = new Volume(2, VolumeUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 250, EnergyDensityUnit.BaseUnit.ToString());
        }

        [Test]
        public void Energy_DividedByEnergyDensity_IsVolume()
        {
            var left = new Energy(500, EnergyUnit.BaseUnit);
            var right = new EnergyDensity(250, EnergyDensityUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2, VolumeUnit.BaseUnit.ToString());
        }

        [Test]
        public void Energy_DividedByTemperature_IsEntropy()
        {
            var left = new Energy(546.3, EnergyUnit.BaseUnit);
            var right = new Temperature(273.15, TemperatureUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2, EntropyUnit.BaseUnit.ToString());
        }

        [Test]
        public void Energy_DividedByEntropy_IsTemperature()
        {
            var left = new Energy(546.3, EnergyUnit.BaseUnit);
            var right = new Entropy(2, EntropyUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 273.15, TemperatureUnit.BaseUnit.ToString());
        }

        [Test]
        public void Energy_DividedByAmountOfSubstance_IsMolarEnergy()
        {
            var left = new Energy(40660, EnergyUnit.BaseUnit);
            var right = new AmountOfSubstance(2, AmountOfSubstanceUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 20330, MolarEnergyUnit.BaseUnit.ToString());
        }

        [Test]
        public void Energy_DividedByMolarEnergy_IsAmountOfSubstance()
        {
            var left = new Energy(40660, EnergyUnit.BaseUnit);
            var right = new MolarEnergy(20330, MolarEnergyUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2, AmountOfSubstanceUnit.BaseUnit.ToString());
        }

        [Test]
        public void Energy_MultipliedByTime_IsAction()
        {
            var left = new Energy(3, EnergyUnit.BaseUnit);
            var right = new Time(2, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 6, ActionUnit.BaseUnit.ToString());
        }

        [Test]
        public void Time_MultipliedByEnergy_IsAction()
        {
            var left = new Time(2, TimeUnit.BaseUnit);
            var right = new Energy(3, EnergyUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 6, ActionUnit.BaseUnit.ToString());
        }

        [Test]
        public void Energy_DividedByFrequency_IsAction()
        {
            var left = new Energy(6.62607015e-34, EnergyUnit.BaseUnit);
            var right = new Frequency(1, FrequencyUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 6.62607015e-34, ActionUnit.BaseUnit.ToString());
        }

        [Test]
        public void Energy_DividedByAction_IsFrequency()
        {
            var left = new Energy(3.313035075e-19, EnergyUnit.BaseUnit);
            var right = new Action(6.62607015e-34, ActionUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 5e14, FrequencyUnit.BaseUnit.ToString());
        }
    }
}
