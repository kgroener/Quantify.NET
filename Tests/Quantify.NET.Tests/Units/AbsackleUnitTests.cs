using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base.Composition;
using System.Diagnostics.Metrics;

namespace Quantify.NET.Tests.Units
{
    [TestFixture]
    public class AbsackleUnitTests
    {
        [Test]
        public void TestAbsackleConversionToSIBaseUnit()
        {
            var absackle = new Absackle(1, AbsackleUnit.SIBaseUnit);
            Assert.That(absackle.Value, Is.EqualTo(1));
            Assert.That(absackle.Unit, Is.EqualTo(AbsackleUnit.SIBaseUnit));
        }

        [Test]
        public void TestAbsackleConversionFromSIBaseUnit()
        {
            var absackle = new Absackle(1, AbsackleUnit.SIBaseUnit);
            var convertedValue = absackle.ConvertTo(AbsackleUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Second));
            Assert.That(convertedValue.Value, Is.EqualTo(1));
            Assert.That(convertedValue.Unit, Is.EqualTo(AbsackleUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Second)));
        }

        [Test]
        public void TestAbsackleConversionToDifferentUnit()
        {
            var absackle = new Absackle(1, AbsackleUnit.Meter.Second.ToTheSixthPower);
            var convertedValue = absackle.ConvertTo(AbsackleUnit.Kilo.Meter.Hour.ToTheSixthPower);
            Assert.That(convertedValue.Value, Is.EqualTo(4.5939365799778339E-25));
            Assert.That(convertedValue.Unit, Is.EqualTo(AbsackleUnit.Kilo.Meter.Hour.ToTheSixthPower));
        }

        [Test]
        public void TestAbsackleConversionWithPrefix()
        {
            var absackle = new Absackle(1, AbsackleUnit.Kilo.Meter.Second.ToTheSixthPower);
            var convertedValue = absackle.ConvertTo(AbsackleUnit.Meter.Second.ToTheSixthPower);
            Assert.That(convertedValue.Value, Is.EqualTo(1E3));
            Assert.That(convertedValue.Unit, Is.EqualTo(AbsackleUnit.Meter.Second.ToTheSixthPower));
        }
    }
}
