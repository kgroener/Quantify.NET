using Quantify.NET.Quantities;
using NUnit.Framework;
using Length = Quantify.NET.Quantities.Length;

namespace Quantify.NET.Tests.Equality
{
    public class EqualityTests
    {
        [TestCase(1, "m", 1000, "mm")]
        [TestCase(10, "m", 0.01, "km")]
        [TestCase(1, "m", 3.2808398950131233595800524934383, "ft")]
        [TestCase(1.37, "m", 0.2724091306768471982, "perch")]
        public void Test_LengthEquality_ExpectedEqual(double valueA, string unitA, double valueB, string unitB)
        {
            var a = new Length(valueA, (LengthUnit)unitA);
            var b = new Length(valueB, (LengthUnit)unitB);

            Assert.AreEqual(a, b);
        }
    }
}