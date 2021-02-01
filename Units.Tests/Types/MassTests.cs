using Apocalibs.Units.Types;
using NUnit.Framework;

namespace Units.Tests.Types
{
    public class MassTests
    {
        [TestCase(1, "g", 1, "g")]
        [TestCase(1, "kg", 1000, "g")]
        [TestCase(1, "g", 1000, "mg")]
        [TestCase(1, "oz", 0.02834952, "kg")]
        [TestCase(1, "lb", 0.45359237, "kg")]
        [TestCase(5, "oz", 14174.76, "cg")]
        public void Length_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Mass(valueFrom, unitFrom);
            var convertedTo = from.AsUnit(unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);

            var convertedBack = convertedTo.AsUnit(unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);
        }
    }
}
