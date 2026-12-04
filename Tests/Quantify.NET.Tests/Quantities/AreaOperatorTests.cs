using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Geometric and mechanical relations: V = A·l, p = F/A (BIPM SI Brochure 9th ed., Table 4; NIST SP 811).
    public class AreaOperatorTests
    {
        [Test]
        public void Area_MultipliedByLength_IsVolume()
        {
            var area = new Area(2, AreaUnit.CreateFrom(LengthUnit.Meter));
            var length = new Length(300, (LengthUnit)"cm");

            OperatorAssert.IsExpected(area * length, 6, "m³");
            OperatorAssert.IsExpected(length * area, 6, "m³");
        }

        [Test]
        public void Area_DividedByLength_IsLength()
        {
            var area = new Area(12, AreaUnit.CreateFrom(LengthUnit.Meter));
            var length = new Length(400, (LengthUnit)"cm");

            OperatorAssert.IsExpected(area / length, 3, "m");
        }

        [Test]
        public void Area_MultipliedByPressure_IsForce()
        {
            var area = new Area(2, AreaUnit.CreateFrom(LengthUnit.Meter));
            var pressure = new Pressure(5, PressureUnit.CreateFrom(ForceUnit.Newton, AreaUnit.CreateFrom(LengthUnit.Meter)));

            OperatorAssert.IsExpected(area * pressure, 10, "N");
            OperatorAssert.IsExpected(pressure * area, 10, "N");
        }

        [Test]
        public void Area_MultipliedByPascal_IsForceInNewton()
        {
            // 1 Pa = 1 N/m² (BIPM SI Brochure, Table 4)
            var area = new Area(10_000, AreaUnit.CreateFrom((LengthUnit)"cm"));
            var pressure = new Pressure(3, PressureUnit.SIBaseUnit);

            OperatorAssert.IsExpected(area * pressure, 3, "N");
        }
    }
}
