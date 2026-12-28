using NUnit.Framework;
using Quantify.NET.Extensions;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Extensions
{
    public class QuantityExtensionsTests
    {
        [Test]
        public void ConvertUsingIdealGasLaw_SupportsDoubleFloatAndRationalValues()
        {
            var doubleFlow = new VolumeFlow<double, NormalConditions>(1, VolumeFlowUnit<NormalConditions>.SIBaseUnit);
            var floatFlow = new VolumeFlow<float, NormalConditions>(1, VolumeFlowUnit<NormalConditions>.SIBaseUnit);
            var rationalFlow = VolumeFlow<Rational128, NormalConditions>.Of(Rational128.One, VolumeFlowUnit<NormalConditions>.SIBaseUnit);

            var doubleResult = doubleFlow.ConvertUsingIdealGasLaw<NormalConditions, StandardConditions>();
            var floatResult = floatFlow.ConvertUsingIdealGasLaw<float, NormalConditions, StandardConditions>();
            var rationalResult = rationalFlow.ConvertUsingIdealGasLaw<Rational128, NormalConditions, StandardConditions>();

            Assert.Multiple(() =>
            {
                Assert.That(doubleResult.Value, Is.EqualTo(293.15 / 273.15).Within(1e-12));
                Assert.That(floatResult.Value, Is.EqualTo((float)(293.15 / 273.15)).Within(1e-6));
                Assert.That(rationalResult.Value, Is.EqualTo(new Rational128(5863, 5463)));
                Assert.That(doubleResult.Unit, Is.EqualTo(VolumeFlowUnit<StandardConditions>.SIBaseUnit));
                Assert.That(floatResult.Unit, Is.EqualTo(VolumeFlowUnit<StandardConditions>.SIBaseUnit));
                Assert.That(rationalResult.Unit, Is.EqualTo(VolumeFlowUnit<StandardConditions>.SIBaseUnit));
            });
        }
    }
}
