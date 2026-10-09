using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // P = 1/f (1 dpt = 1 m^-1); ISO 13666.
    public class OpticalPowerOperatorTests
    {
        [Test]
        public void One_DividedByOpticalPower_IsFocalLength()
        {
            var left = 1;
            var right = new OpticalPower(2.5, OpticalPowerUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 0.4, LengthUnit.BaseUnit.ToString());
        }
    }
}
