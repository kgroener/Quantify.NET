using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // c = C/m; water c ~ 4184 J/(kg*K) (NIST Chemistry WebBook).
    public class HeatCapacityOperatorTests
    {
        [Test]
        public void HeatCapacity_DividedByMass_IsSpecificHeatCapacity()
        {
            var left = new HeatCapacity(8368, HeatCapacityUnit.BaseUnit);
            var right = new Mass(2, MassUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 4184, SpecificHeatCapacityUnit.BaseUnit.ToString());
        }

        [Test]
        public void HeatCapacity_DividedBySpecificHeatCapacity_IsMass()
        {
            var left = new HeatCapacity(8368, HeatCapacityUnit.BaseUnit);
            var right = new SpecificHeatCapacity(4184, SpecificHeatCapacityUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 2, MassUnit.BaseUnit.ToString());
        }
    }
}
