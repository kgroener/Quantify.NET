using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Curvature kappa = d(theta)/ds, unit m^-1 with rad = 1 (BIPM SI Brochure 9th ed., Table 4; NIST SP 811 7.10).
    public class CurvatureOperatorTests
    {
        [Test]
        public void Curvature_MultipliedByLength_IsAngle()
        {
            // Circle of radius 2 m: kappa = 0.5 m^-1; full circumference 4*pi m gives 2*pi rad.
            var kappa = new Curvature(0.5, CurvatureUnit.BaseUnit);
            var s = new Length(4 * System.Math.PI, LengthUnit.Meter);

            OperatorAssert.IsExpected(kappa * s, 2 * System.Math.PI, "rad");
            OperatorAssert.IsExpected(s * kappa, 2 * System.Math.PI, "rad");
        }

        [Test]
        public void Curvature_InPerKilometer_MultipliedByMeters_IsAngle()
        {
            var kappa = new Curvature(2, CurvatureUnit.CreateFrom((LengthUnit)"km"));
            var s = new Length(500, LengthUnit.Meter);

            OperatorAssert.IsExpected(kappa * s, 1, "rad");
        }

        [Test]
        public void Angle_DividedByCurvature_IsLength()
        {
            var angle = new Angle(System.Math.PI, AngleUnit.Radian);
            var kappa = new Curvature(1, CurvatureUnit.CreateFrom((LengthUnit)"km"));

            OperatorAssert.IsExpected(angle / kappa, System.Math.PI, "km");
        }
    }
}
