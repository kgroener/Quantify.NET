using System.Globalization;
using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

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
            var a = new Length(valueA, LengthUnit.Parse(unitA, CultureInfo.InvariantCulture));
            var b = new Length(valueB, LengthUnit.Parse(unitB, CultureInfo.InvariantCulture));

            Assert.That(a, Is.Not.EqualTo(b));
            Assert.That(a.IsSameAs(b), Is.True);
            Assert.That(a.CompareTo(b), Is.EqualTo(0));
        }

        [TestCase(1, "m", 2, "m")]
        [TestCase(10, "m", 0.02, "km")]
        [TestCase(1, "m", 6.2808398950131233595800524934383, "ft")]
        [TestCase(1.37, "m", 0.2724091386768471982, "perch")]
        public void Test_LengthEquality_ExpectedNotEqual(double valueA, string unitA, double valueB, string unitB)
        {
            var a = new Length(valueA, LengthUnit.Parse(unitA, CultureInfo.InvariantCulture));
            var b = new Length(valueB, LengthUnit.Parse(unitB, CultureInfo.InvariantCulture));

            Assert.That(a, Is.Not.EqualTo(b));
            Assert.That(a.IsSameAs(b), Is.False);
            Assert.That(a.CompareTo(b), Is.Not.EqualTo(0));
        }
    }
}