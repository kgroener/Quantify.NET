using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // v = f*lambda; 440 Hz with 0.78 m wavelength (Hz = s^-1, NIST SP 330).
    public class FrequencyOperatorTests
    {
        [Test]
        public void Frequency_MultipliedByLength_IsVelocity()
        {
            var left = new Frequency(440, FrequencyUnit.BaseUnit);
            var right = new Length(0.78, LengthUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 343.2, VelocityUnit.BaseUnit.ToString());
        }

        [Test]
        public void Length_MultipliedByFrequency_IsVelocity()
        {
            var left = new Length(0.78, LengthUnit.BaseUnit);
            var right = new Frequency(440, FrequencyUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 343.2, VelocityUnit.BaseUnit.ToString());
        }
    }
}
