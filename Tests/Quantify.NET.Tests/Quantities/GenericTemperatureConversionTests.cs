using System.Numerics;
using NUnit.Framework;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    [TestFixture(typeof(Rational64))]
    [TestFixture(typeof(Rational128))]
    [TestFixture(typeof(Rational256))]
    public class GenericTemperatureConversionTests<T>
        where T : struct, IFloatingPoint<T>, IPowerFunctions<T>
    {
        [TestCase(25, "\u00B0C", "K", 298.15)]
        [TestCase(0, "K", "\u00B0C", -273.15)]
        [TestCase(-40, "\u00B0C", "\u00B0F", -40)]
        [TestCase(100, "\u00B0C", "\u00B0F", 212)]
        [TestCase(212, "\u00B0F", "\u00B0C", 100)]
        [TestCase(32, "\u00B0F", "K", 273.15)]
        [TestCase(273.15, "K", "\u00B0F", 32)]
        [TestCase(0, "\u00B0F", "\u00B0R", 459.67)]
        [TestCase(100, "\u00B0C", "\u00B0R\u00E9", 80)]
        [TestCase(20, "\u00B0C", "\u00B0C", 20)]
        public void Temperature_Convert_AppliesOffset(double value, string from, string to, double expected)
        {
            var temperature = Temperature<T>.Of(T.CreateChecked((decimal)value), (TemperatureUnit)from);

            var converted = double.CreateChecked(temperature.ConvertTo((TemperatureUnit)to).Value);

            Assert.That(converted, Is.EqualTo(expected).Within(1e-9), $"Converting {value} {from} to {to}");
        }

        [TestCase(25, "\u00B0C", "\u00B0F")]
        [TestCase(-40, "\u00B0F", "K")]
        [TestCase(300, "K", "\u00B0C")]
        public void Temperature_Convert_RoundTrips(double value, string from, string to)
        {
            var temperature = Temperature<T>.Of(T.CreateChecked((decimal)value), (TemperatureUnit)from);

            var roundTripped = double.CreateChecked(temperature.ConvertTo((TemperatureUnit)to).ConvertTo((TemperatureUnit)from).Value);

            Assert.That(roundTripped, Is.EqualTo(value).Within(1e-9));
        }
    }
}
