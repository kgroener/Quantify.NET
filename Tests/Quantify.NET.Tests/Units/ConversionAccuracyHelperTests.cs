using NUnit.Framework;

namespace Quantify.NET.Tests.Units
{
    public class ConversionAccuracyHelperTests
    {
        [Test]
        public void ErrorInUlps_ExactValue_IsZero()
        {
            Assert.That(ConversionAccuracy.ErrorInUlps(2000.0, 2.0, 1000.0, 1.0), Is.EqualTo(0));
        }

        [Test]
        public void ErrorInUlps_NextRepresentableValue_IsOne()
        {
            var next = System.Math.BitIncrement(2000.0);
            Assert.That(ConversionAccuracy.ErrorInUlps(next, 2.0, 1000.0, 1.0), Is.EqualTo(1).Within(0.0001));
        }

        [Test]
        public void ErrorInUlps_PreviousRepresentableValue_IsAboutOne()
        {
            var previous = System.Math.BitDecrement(2000.0);
            Assert.That(ConversionAccuracy.ErrorInUlps(previous, 2.0, 1000.0, 1.0), Is.EqualTo(1).Within(0.0001));
        }

        [Test]
        public void ErrorInUlps_RoundedOneThird_IsAtMostHalfUlp()
        {
            Assert.That(ConversionAccuracy.ErrorInUlps(1.0 / 3.0, 1.0, 1.0, 3.0), Is.LessThanOrEqualTo(0.5));
        }
    }
}
