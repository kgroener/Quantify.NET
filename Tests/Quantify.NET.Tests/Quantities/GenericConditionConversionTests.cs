using System.Numerics;
using NUnit.Framework;
using Quantify.NET.Numerics;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    [TestFixture(typeof(Rational32))]
    [TestFixture(typeof(Rational64))]
    [TestFixture(typeof(Rational128))]
    [TestFixture(typeof(Rational256))]
    public class GenericConditionConversionTests<T>
        where T : struct, IFloatingPoint<T>, IPowerFunctions<T>, IRationalValue
    {
        [Test]
        public void NormalVolume_ToStandardVolume_PreservesExactRatio()
        {
            var expected = T.CreateChecked(new Rational128(5863, 5463));
            var volume = NormalVolume<T>.Of(T.CreateChecked(1), VolumeUnit<NormalConditions>.SIBaseUnit);

            var result = volume.ConvertUsingIdealGasLaw<T, StandardConditions>();

            Assert.That(result.Value, Is.EqualTo(expected), typeof(T).Name);
        }
    }
}
