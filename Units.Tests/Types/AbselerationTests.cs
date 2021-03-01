using Apocalibs.Units.Quantities.Mechanics.Kinematics;
using NUnit.Framework;

namespace Apocalibs.Units.Tests.Types
{
    public class AbselerationTests
    {
        [TestCase(1, "m.s^3", 1, "m.s^3")]
        [TestCase(20, "m.s^3", 4.2866941015089162E-13d, "km.h^3")]
        [TestCase(1, "ft.s^3", 4.0593693996913586E-15d, "mi.h^3")]
        public void Abseleration_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Abseleration(valueFrom, unitFrom);
            var convertedTo = from.AsUnit(unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);

            var convertedBack = convertedTo.AsUnit(unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

            var to = new Abseleration(expectedValue, unitTo);
            var convertedFrom = to.AsUnit(unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
        }
    }
}
