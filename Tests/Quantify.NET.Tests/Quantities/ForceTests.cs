using NUnit.Framework;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    public class ForceTests
    {
        [Test]
        public void Force_IsNotSI()
        {
            Assert.That(ForceUnit.Dimensions.IsSI(), Is.False);
        }

        [TestCase(1, "N", 1, "N")]
        [TestCase(1, "kg.m/s^2", 1, "kg.m.s^-2")]
        [TestCase(1, "kg.m/s^2", 1, "N")]
        [TestCase(1, "g.cm/s^2", 1E-5, "N")]
        [TestCase(2, "dyn", 2E-5, "N")]
        [TestCase(1, "kg.m/s^2", 1E5, "g.cm.s^-2")]
        [TestCase(5, "N", 0.509858106488964D, "kp")]
        [TestCase(5, "N", 1.1240447154985524, "lbf")]
        [TestCase(2.5, "dyn", 25, "µN")]
        [TestCase(1, "sn", 1, "kN")]
        [TestCase(1, "sn", 1, "t.m/s^2")]
        public void Force_Conversion_CorrectResult(double valueFrom, string unitFrom, double expectedValue, string unitTo)
        {
            var from = new Force(valueFrom, (ForceUnit)unitFrom);
            var convertedTo = from.ConvertTo((ForceUnit)unitTo);

            Assert.That(convertedTo.Value, Is.EqualTo(expectedValue).Within(1).Ulps);
            Assert.That(from == convertedTo, Is.True);
            Assert.That(convertedTo == from, Is.True);

            var convertedBack = convertedTo.ConvertTo((ForceUnit)unitFrom);

            Assert.That(convertedBack.Value, Is.EqualTo(valueFrom).Within(1).Ulps);

            var to = new Force(expectedValue, (ForceUnit)unitTo);
            var convertedFrom = to.ConvertTo((ForceUnit)unitFrom);

            Assert.That(convertedFrom.Value, Is.EqualTo(valueFrom).Within(3).Ulps);
        }
    }
}