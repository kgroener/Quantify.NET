using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // 1 Bq = 1 decay/s; N = A*t for constant activity; BIPM SI Brochure 9th ed., Table 4; NIST SP 811.
    public class RadioactivityOperatorTests
    {
        [Test]
        public void Radioactivity_MultipliedByTime_IsNumberOfDecays()
        {
            var left = new Radioactivity(1000, RadioactivityUnit.BaseUnit);
            var right = new Time(60, TimeUnit.BaseUnit);

            Assert.That(left * right, Is.EqualTo(60000).Within(1e-9));
        }

        [Test]
        public void Time_MultipliedByRadioactivity_IsNumberOfDecays()
        {
            var left = new Time(60, TimeUnit.BaseUnit);
            var right = new Radioactivity(1000, RadioactivityUnit.BaseUnit);

            Assert.That(left * right, Is.EqualTo(60000).Within(1e-9));
        }
    }
}
