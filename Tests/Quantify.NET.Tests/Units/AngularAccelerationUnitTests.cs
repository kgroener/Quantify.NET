using NUnit.Framework;
using Quantify.NET.Quantities.Units;
using System.Globalization;

namespace Quantify.NET.Tests.Units
{
    public class AngularAccelerationUnitTests
    {
        [Test]
        public void AngularAccelerationUnit_ArcSecondUnit_Correct()
        {
            var baseUnit = AngularAccelerationUnit.Arcsecond.Per.Second.Squared;
            Assert.That(baseUnit.Abbreviation, Is.EqualTo("″·s⁻²"));
            Assert.That(baseUnit.Name, Is.EqualTo("arcsecond per second squared"));

            Assert.That(AngularAccelerationUnit.Parse(baseUnit.Abbreviation).Abbreviation, Is.EqualTo(baseUnit.Abbreviation));
        }
    }
}
