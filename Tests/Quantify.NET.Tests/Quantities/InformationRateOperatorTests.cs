using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // R = I/t, I = R*t, t = I/R.
    public class InformationRateOperatorTests
    {
        [Test]
        public void Information_DividedByTime_IsInformationRate()
        {
            var left = Information.Of(1, InformationUnit.Giga.Byte);
            var right = Time.Of(10, TimeUnit.Second);

            OperatorAssert.IsExpected(left / right, 0.1, "GB.s⁻¹");
        }

        [Test]
        public void Information_DividedByTime_KeepsBinaryPrefixedUnit()
        {
            var left = Information.Of(30, InformationUnit.Mebi.Byte);
            var right = Time.Of(1, TimeUnit.Minute);

            var result = left / right;

            OperatorAssert.IsExpected(result, 30, InformationRateUnit.Mebi.Byte.Per.Minute.ToString());
            Assert.That(result.ConvertTo(InformationRateUnit.Mebi.Byte.Per.Second).Value, Is.EqualTo(0.5).Within(1e-9).Percent);
        }

        [Test]
        public void Information_DividedByPrefixedTime_KeepsUnits()
        {
            var left = Information.Of(1, InformationUnit.Kilo.Bit);
            var right = Time.Of(2, TimeUnit.Kilo.Second);

            OperatorAssert.IsExpected(left / right, 0.5, "kb.ks⁻¹");
        }

        [Test]
        public void Information_DividedByInformationRate_IsTime()
        {
            var left = Information.Of(1, InformationUnit.Giga.Byte);
            var right = InformationRate.Of(100, InformationRateUnit.Mega.Byte.Per.Second);

            OperatorAssert.IsExpected(left / right, 10, TimeUnit.Second.ToString());
        }

        [Test]
        public void Information_DividedByInformationRate_UsesRateTimeUnit()
        {
            var left = Information.Of(1, InformationUnit.Gibi.Byte);
            var right = InformationRate.Of(8, InformationRateUnit.Mebi.Bit.Per.Minute);

            OperatorAssert.IsExpected(left / right, 1024, TimeUnit.Minute.ToString());
        }

        [Test]
        public void InformationRate_MultipliedByTime_IsInformation()
        {
            var left = InformationRate.Of(100, InformationRateUnit.Mega.Bit.Per.Second);
            var right = Time.Of(1, TimeUnit.Minute);

            OperatorAssert.IsExpected(left * right, 6000, "Mb");
        }

        [Test]
        public void Time_MultipliedByInformationRate_IsInformation()
        {
            var left = Time.Of(1, TimeUnit.Hour);
            var right = InformationRate.Of(2, InformationRateUnit.Kibi.Byte.Per.Second);

            OperatorAssert.IsExpected(left * right, 7200, "KiB");
        }

        [Test]
        public void InformationRate_MultipliedByTime_IsInverseOfDivision()
        {
            var information = Information.Of(750, InformationUnit.Mega.Byte);
            var time = Time.Of(30, TimeUnit.Second);

            var rate = information / time;
            var result = rate * time;

            Assert.That(result.IsSameAs(information), Is.True);
        }

        [Test]
        public void Generic_Information_DividedByTime_IsInformationRate()
        {
            var left = Information<float>.Of(1, InformationUnit.Kibi.Byte);
            var right = Time<float>.Of(2, TimeUnit.Second);

            var result = left / right;

            Assert.That(result.Value, Is.EqualTo(0.5f));
            Assert.That(result.Unit, Is.EqualTo(InformationRateUnit.Kibi.Byte.Per.Second));
        }

        [Test]
        public void Generic_Information_DividedByInformationRate_IsTime()
        {
            var left = Information<float>.Of(1, InformationUnit.Giga.Bit);
            var right = InformationRate<float>.Of(100, InformationRateUnit.Mega.Bit.Per.Second);

            var result = left / right;

            Assert.That(result.Value, Is.EqualTo(10f));
            Assert.That(result.Unit, Is.EqualTo(TimeUnit.Second));
        }

        [Test]
        public void Generic_InformationRate_MultipliedByTime_IsInformation()
        {
            var rate = InformationRate<float>.Of(10, InformationRateUnit.Mega.Byte.Per.Second);
            var time = Time<float>.Of(2, TimeUnit.Minute);

            var left = rate * time;
            var right = time * rate;

            Assert.That(left.Value, Is.EqualTo(1200f));
            Assert.That(left.Unit, Is.EqualTo(InformationUnit.Mega.Byte));
            Assert.That(right.Value, Is.EqualTo(1200f));
            Assert.That(right.Unit, Is.EqualTo(InformationUnit.Mega.Byte));
        }
    }
}
