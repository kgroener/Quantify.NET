using NUnit.Framework;
using Quantify.NET.Extensions.Builders;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base.Composition;

namespace Quantify.NET.Tests.Extensions
{
    public class QuantityBuilderExtensionsTests
    {
        [Test]
        public void DirectUnit_CreatesGenericAndDefaultQuantities()
        {
            Length<double> genericLength = 100d.Meter;
            Length defaultLength = 100d.Meter;

            Assert.That(genericLength, Is.EqualTo(Length<double>.Of(100d, LengthUnit.Meter)));
            Assert.That(defaultLength, Is.EqualTo(Length.Of(100d, LengthUnit.Meter)));
        }

        [Test]
        public void MetricPrefix_CreatesPrefixedQuantity()
        {
            Length length = 100d.Centi.Meter;

            Assert.That(length, Is.EqualTo(Length.Of(100d, LengthUnit.Meter.GetPrefixedUnit(MetricUnitPrefix.Centi))));
        }

        [Test]
        public void SquaredUnit_CreatesArea()
        {
            Area<double> area = 100d.Meter.Squared;

            Assert.That(area, Is.EqualTo(Area<double>.Of(100d, AreaUnit.Meter.Squared)));
        }

        [Test]
        public void PerUnit_CreatesVelocityAndAcceleration()
        {
            Velocity<double> velocity = 100d.Meter.Per.Second;
            Acceleration<double> acceleration = 100d.Meter.Per.Second.Squared;

            Assert.That(velocity, Is.EqualTo(Velocity<double>.Of(100d, VelocityUnit.Meter.Per.Second)));
            Assert.That(acceleration, Is.EqualTo(Acceleration<double>.Of(100d, AccelerationUnit.Meter.Per.Second.Squared)));
        }

        [Test]
        public void PrefixedCompositeUnit_CreatesPrefixedVelocityAndAcceleration()
        {
            Velocity<double> velocity = 100d.Kilo.Meter.Per.Second;
            Acceleration<double> acceleration = 100d.Kilo.Meter.Per.Milli.Second.Squared;

            Assert.That(velocity, Is.EqualTo(Velocity<double>.Of(100d, VelocityUnit.Kilo.Meter.Per.Second)));
            Assert.That(acceleration, Is.EqualTo(Acceleration<double>.Of(100d, AccelerationUnit.Kilo.Meter.Per.Milli.Second.Squared)));
        }

        [Test]
        public void CubedUnit_CreatesVolume()
        {
            Volume<double> volume = 100d.Meter.Cubed;

            Assert.That(volume, Is.EqualTo(Volume<double>.Of(100d, VolumeUnit.Meter.Cubed)));
        }
    }
}
