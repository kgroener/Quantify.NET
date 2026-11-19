using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Q = C·V (1 F = 1 C/V) and τ = R·C (1 Ω·F = 1 s); BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class CapacitanceOperatorTests
    {
        [TestCase(2, 5, 10)]
        [TestCase(0.000001, 12, 0.000012)]
        public void Capacitance_MultipliedByElectricPotential_IsElectricCharge(double farad, double volt, double expectedCoulomb)
        {
            var capacitance = new Capacitance(farad, CapacitanceUnit.BaseUnit);
            var potential = new ElectricPotential(volt, ElectricPotentialUnit.BaseUnit);
            var expectedUnit = ElectricChargeUnit.BaseUnit.ToString();

            OperatorAssert.IsExpected(capacitance * potential, expectedCoulomb, expectedUnit);
            OperatorAssert.IsExpected(potential * capacitance, expectedCoulomb, expectedUnit);
        }

        [TestCase(0.001, 1000, 1)]
        [TestCase(0.000047, 10000, 0.47)]
        public void Capacitance_MultipliedByElectricalResistance_IsTime(double farad, double ohm, double expectedSecond)
        {
            var capacitance = new Capacitance(farad, CapacitanceUnit.BaseUnit);
            var resistance = new ElectricalResistance(ohm, ElectricalResistanceUnit.BaseUnit);
            var expectedUnit = TimeUnit.BaseUnit.ToString();

            OperatorAssert.IsExpected(capacitance * resistance, expectedSecond, expectedUnit);
            OperatorAssert.IsExpected(resistance * capacitance, expectedSecond, expectedUnit);
        }

        [Test]
        public void CapacitanceUnit_CreateFromFourComponents_ReusesComponentCachedUnit()
        {
            var first = CapacitanceUnit.CreateFrom(ElectricCurrentUnit.Ampere, TimeUnit.Second, MassUnit.Kilo.Gram, LengthUnit.Meter);
            var second = CapacitanceUnit.CreateFrom(ElectricCurrentUnit.Ampere, TimeUnit.Second, MassUnit.Kilo.Gram, LengthUnit.Meter);

            Assert.That(second, Is.SameAs(first));
        }
    }
}
