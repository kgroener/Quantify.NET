using NUnit.Framework;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Units
{
    public class IdenticalUnitConversionTests
    {
        private static readonly double[] Values = [0.0, 1.0, 0.1, 123.456, 1e-7, 9.87654321e8, -3.3];

        [Test]
        public void Convert_ToSameUnit_ReturnsExactValue_Length()
        {
            foreach (var value in Values)
            {
                Assert.That(LengthUnit.Foot.Convert(value, LengthUnit.Foot), Is.EqualTo(value));
                Assert.That(LengthUnit.Milli.Meter.Convert(value, LengthUnit.Milli.Meter), Is.EqualTo(value));
            }
        }

        [Test]
        public void Convert_ToSameUnit_ReturnsExactValue_Mass()
        {
            foreach (var value in Values)
            {
                Assert.That(MassUnit.Pound.Convert(value, MassUnit.Pound), Is.EqualTo(value));
                Assert.That(MassUnit.Kilo.Gram.Convert(value, MassUnit.SIBaseUnit), Is.EqualTo(value));
            }
        }
    }
}
