using Apocalibs.Units.Types;
using NUnit.Framework;

namespace Units.Tests.Types
{
    public class TimeTests
    {
        [TestCase(1, "s", 1, "s")]
        [TestCase(1, "ks", 1000, "s")]
        [TestCase(1, "s", 1000, "ms")]
        [TestCase(1, "wk", 7, "d")]
        [TestCase(1, "mo", 30.416666666666667, "d")]
        [TestCase(1, "yr", 365, "d")]
        public void Length_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Time(valueFrom, unitFrom);
            var convertedTo = from.AsUnit(unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);

            var convertedBack = convertedTo.AsUnit(unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);
        }
    }
}