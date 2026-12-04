using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // rho = m / V, unit kg/m^3 (BIPM SI Brochure 9th ed., Table 4; NIST SP 811). Water ~ 1000 kg/m^3.
    public class DensityOperatorTests
    {
        private static DensityUnit KgPerCubicMeter => DensityUnit.CreateFrom((MassUnit)"kg", LengthUnit.Meter);

        [Test]
        public void Volume_MultipliedByDensity_IsMass()
        {
            var rho = new Density(1000, KgPerCubicMeter);
            var volume = new Volume(2, VolumeUnit.CreateFrom(LengthUnit.Meter));

            OperatorAssert.IsExpected(volume * rho, 2000, "kg");
        }

        [Test]
        public void Length_MultipliedByDensity_IsAreaDensity()
        {
            var rho = new Density(7850, KgPerCubicMeter);
            var thickness = new Length(2, (LengthUnit)"mm");

            var result = thickness * rho;
            OperatorAssert.IsExpected(result, 15.7, AreaDensityUnit.CreateFrom((MassUnit)"kg", LengthUnit.Meter).ToString());
        }

        [Test]
        public void Mass_DividedByDensity_IsVolume()
        {
            var mass = new Mass(500, (MassUnit)"kg");
            var rho = new Density(1000, KgPerCubicMeter);

            OperatorAssert.IsExpected(mass / rho, 0.5, "m³");
        }

        [Test]
        public void Mass_DividedByDensity_ConvertsMassUnit()
        {
            var mass = new Mass(2500, (MassUnit)"g");
            var rho = new Density(1000, KgPerCubicMeter);

            OperatorAssert.IsExpected(mass / rho, 0.0025, "m³");
        }

        [Test]
        public void Mass_DividedByVolume_CreatesEquivalentDensity()
        {
            var mass = new Mass(2, MassUnit.Kilo.Gram);
            var volume = new Volume(4, VolumeUnit.Liter);

            var result = mass / volume;

            Assert.That(result.ConvertTo(KgPerCubicMeter).Value, Is.EqualTo(500).Within(1).Ulps);
        }

        [Test]
        public void DensityUnit_CreateFrom_ReusesComponentCachedUnit()
        {
            var first = DensityUnit.CreateFrom(MassUnit.Kilo.Gram, VolumeUnit.Liter);
            var second = DensityUnit.CreateFrom(MassUnit.Kilo.Gram, VolumeUnit.Liter);

            Assert.That(second, Is.SameAs(first));
        }
    }
}
