using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // ρA = m/A and ρ = ρA/l (NIST SP 811 §8; BIPM SI Brochure 9th ed., Table 4).
    public class AreaDensityOperatorTests
    {
        [Test]
        public void Area_MultipliedByAreaDensity_IsMass()
        {
            var areaDensity = new AreaDensity(3, AreaDensityUnit.CreateFrom((MassUnit)"kg", AreaUnit.CreateFrom(LengthUnit.Meter)));
            var area = new Area(4, AreaUnit.CreateFrom(LengthUnit.Meter));

            OperatorAssert.IsExpected(area * areaDensity, 12, "kg");
        }

        [Test]
        public void AreaDensity_DividedByLength_IsDensity()
        {
            var areaDensity = new AreaDensity(10, AreaDensityUnit.CreateFrom((MassUnit)"kg", AreaUnit.CreateFrom(LengthUnit.Meter)));
            var length = new Length(200, (LengthUnit)"cm");

            OperatorAssert.IsExpected(areaDensity / length, 5, "kg·m⁻³");
        }

        [Test]
        public void AreaDensity_DividedByDensity_IsLength()
        {
            // 7.85 kg/m² of steel (7850 kg/m³) corresponds to 1 mm plate thickness.
            var areaDensity = new AreaDensity(7.85, AreaDensityUnit.CreateFrom((MassUnit)"kg", AreaUnit.CreateFrom(LengthUnit.Meter)));
            var density = new Density(7850, DensityUnit.CreateFrom((MassUnit)"kg", LengthUnit.Meter));

            OperatorAssert.IsExpected(areaDensity / density, 0.001, "m");
        }
    }
}
