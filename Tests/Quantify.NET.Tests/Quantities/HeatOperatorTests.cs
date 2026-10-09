using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // Q = C*dT, P = Q/t; water c ~ 4184 J/(kg*K) (NIST Chemistry WebBook).
    public class HeatOperatorTests
    {
        [Test]
        public void Heat_DividedByTemperatureDifference_IsHeatCapacity()
        {
            var left = new Heat(41840, HeatUnit.BaseUnit);
            var right = new TemperatureDifference(10, TemperatureDifferenceUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 4184, HeatCapacityUnit.BaseUnit.ToString());
        }

        [Test]
        public void Heat_DividedByHeatCapacity_IsTemperatureDifference()
        {
            var left = new Heat(41840, HeatUnit.BaseUnit);
            var right = new HeatCapacity(4184, HeatCapacityUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 10, TemperatureDifferenceUnit.BaseUnit.ToString());
        }

        [Test]
        public void Heat_DividedByTime_IsPower()
        {
            var left = new Heat(41840, HeatUnit.BaseUnit);
            var right = new Time(10, TimeUnit.BaseUnit);

            OperatorAssert.IsExpected(left / right, 4184, PowerUnit.BaseUnit.ToString());
        }

        [Test]
        public void HeatCapacity_MultipliedByTemperatureDifference_IsHeat()
        {
            var left = new HeatCapacity(4184, HeatCapacityUnit.BaseUnit);
            var right = new TemperatureDifference(10, TemperatureDifferenceUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 41840, HeatUnit.BaseUnit.ToString());
        }

        [Test]
        public void TemperatureDifference_MultipliedByHeatCapacity_IsHeat()
        {
            var left = new TemperatureDifference(10, TemperatureDifferenceUnit.BaseUnit);
            var right = new HeatCapacity(4184, HeatCapacityUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 41840, HeatUnit.BaseUnit.ToString());
        }
    }
}
