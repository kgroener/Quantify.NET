using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // t = s/v; BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class LengthOperatorTests
    {
        [Test]
        public void Length_DividedByVelocity_IsTime()
        {
            var left = new Length(100, LengthUnit.BaseUnit);
            var right = new Velocity(10, VelocityUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 10, TimeUnit.BaseUnit.ToString());
        }
    }
}
