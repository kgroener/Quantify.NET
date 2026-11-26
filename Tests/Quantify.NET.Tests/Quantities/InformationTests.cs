using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Tests.Quantities
{
    internal class InformationTests
    {

        [Test]
        public void Information_8BitEquals1Byte()
        {
            var bit = Information<double>.Of(8, InformationUnit.Bit);

            AssertIsSame(bit, Information<double>.Of(1, InformationUnit.Byte));
        }

        [Test]
        public void Information_1KbEquals1000Bit()
        {
            var byteValue = Information<double>.Of(1, InformationUnit.Kilo.Byte);
            AssertIsSame(byteValue, Information<double>.Of(8000, InformationUnit.Bit));
        }

        [Test]
        public void Information_1KibEquals1024Bit()
        {
            var byteValue = Information<double>.Of(1, InformationUnit.Kibi.Byte);
            AssertIsSame(byteValue, Information<double>.Of(1024, InformationUnit.Byte));
        }

        [Test]
        public void Information_1MbEquals1000Kb()
        {
            var byteValue = Information<double>.Of(1, InformationUnit.Mega.Byte);
            AssertIsSame(byteValue, Information<double>.Of(1000, InformationUnit.Kilo.Byte));
        }

        [Test]
        public void Information_1MibEquals1024Kib()
        {
            var byteValue = Information<double>.Of(1, InformationUnit.Mebi.Byte);
            AssertIsSame(byteValue, Information<double>.Of(1024, InformationUnit.Kibi.Byte));
        }

        [Test]
        public void Information_1QbEquals2ToThe100Mb()
        {
            var byteValue = Information<double>.Of(1d, InformationUnit.Qubi.Byte);
            AssertIsSame(byteValue, Information<double>.Of(double.Pow(2d, 100d), InformationUnit.Byte));
        }

        private void AssertIsSame<TValue>(Information<TValue> a, Information<TValue> b)
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            Assert.That(a, Is.EqualTo(b).Using<Information<TValue>>((x, y) => x.IsSameAs(y)));
        }
    }
}
