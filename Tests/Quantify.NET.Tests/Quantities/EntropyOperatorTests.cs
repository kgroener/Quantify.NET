using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Q = T*S (J/K * K = J); BIPM SI Brochure 9th ed., Table 4.
    public class EntropyOperatorTests
    {
        [Test]
        public void Entropy_MultipliedByTemperature_IsEnergy()
        {
            var left = new Entropy(2, EntropyUnit.BaseUnit);
            var right = new Temperature(273.15, TemperatureUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 546.3, EnergyUnit.BaseUnit.ToString());
        }

        [Test]
        public void Temperature_MultipliedByEntropy_IsEnergy()
        {
            var left = new Temperature(273.15, TemperatureUnit.BaseUnit);
            var right = new Entropy(2, EntropyUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 546.3, EnergyUnit.BaseUnit.ToString());
        }

        [Test]
        public void Entropy_DividedByMass_IsSpecificHeatCapacity()
        {
            var left = new Entropy(4184, EntropyUnit.BaseUnit);
            var right = new Mass(1, MassUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 4184, SpecificHeatCapacityUnit.BaseUnit.ToString());
        }
    }
}
