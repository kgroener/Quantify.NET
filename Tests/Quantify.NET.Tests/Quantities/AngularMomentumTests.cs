using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // L = I·ω, kg·m²/s = kg·m² · rad/s (BIPM SI Brochure 9th ed., Table 5; rad is dimensionless).
    public class AngularMomentumTests
    {
        [TestCase(10, "kg", "m", "s", 2, "kg", "m", 5, "rad·s⁻¹")]
        [TestCase(1, "kg", "m", "min", 0.5, "kg", "m", 2, "rad·min⁻¹")]
        public void AngularMomentum_DividedByMomentOfInertia_IsAngularVelocity(double a, string massA, string lengthA, string timeA, double b, string massB, string lengthB, double expected, string expectedUnit)
        {
            var momentum = new AngularMomentum(a, AngularMomentumUnit.CreateFrom((MassUnit)massA, (LengthUnit)lengthA, (TimeUnit)timeA));
            var inertia = new MomentOfInertia(b, MomentOfInertiaUnit.CreateFrom((MassUnit)massB, (LengthUnit)lengthB));

            OperatorAssert.IsExpected(momentum / inertia, expected, expectedUnit);
        }

        [TestCase(10, "kg", "m", "s", 2, "rad", "s", 5)]
        [TestCase(6, "kg", "m", "s", 360, "°", "s", 0.954929658551372)]
        public void AngularMomentum_DividedByAngularVelocity_IsMomentOfInertia(double a, string massA, string lengthA, string timeA, double b, string angleB, string timeB, double expected)
        {
            var momentum = new AngularMomentum(a, AngularMomentumUnit.CreateFrom((MassUnit)massA, (LengthUnit)lengthA, (TimeUnit)timeA));
            var velocity = new AngularVelocity(b, AngularVelocityUnit.CreateFrom((AngleUnit)angleB, (TimeUnit)timeB));

            OperatorAssert.IsExpected(momentum / velocity, expected, MomentOfInertiaUnit.CreateFrom((MassUnit)massA, (LengthUnit)lengthA).ToString());
        }
    }
}
