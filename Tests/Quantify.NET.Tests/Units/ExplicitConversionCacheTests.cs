using System;
using NUnit.Framework;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Units
{
    public class ExplicitConversionCacheTests
    {
        private static MassUnit CreateUnit(double factor) =>
            MassUnit.CreateCustomUnit($"cache-{Guid.NewGuid():N}", $"cache test unit {Guid.NewGuid():N}", factor);

        [TestCase(false)]
        [TestCase(true)]
        public void RegisterDirectConversion_InvalidatesBothCaches(bool replaceLastConversion)
        {
            var from = CreateUnit(2);
            var to = CreateUnit(4);
            var other = CreateUnit(5);

            Assert.That(from.Convert(8d, to), Is.EqualTo(4d));
            if (replaceLastConversion)
            {
                Assert.That(from.Convert(10d, other), Is.EqualTo(4d));
            }

            MassUnit.RegisterExplicitConversion(from, to, value => value + 7);

            Assert.That(from.Convert(8d, to), Is.EqualTo(15d));
            Assert.That(from.Convert<double>(8d, to), Is.EqualTo(15d));
            Assert.That(from.IsLinearConversion(to), Is.False);
            Assert.Throws<ArgumentException>(() => MassUnit.RegisterExplicitConversion(from, to, value => value + 9));
            Assert.That(from.Convert(8d, to), Is.EqualTo(15d));
        }

        [Test]
        public void RegisterConversionToBase_InvalidatesAllAffectedPairs()
        {
            var from = CreateUnit(2);
            var first = CreateUnit(4);
            var second = CreateUnit(5);

            Assert.That(from.Convert(10d, first), Is.EqualTo(5d));
            Assert.That(from.Convert(10d, second), Is.EqualTo(4d));

            MassUnit.RegisterExplicitConversion(from, MassUnit.BaseUnit, value => value * 10);

            Assert.That(from.Convert(10d, second), Is.EqualTo(20d));
            Assert.That(from.Convert(10d, first), Is.EqualTo(25d));
        }

        [Test]
        public void RegisterConversionFromBase_InvalidatesAllAffectedPairs()
        {
            var first = CreateUnit(2);
            var second = CreateUnit(3);
            var to = CreateUnit(4);

            Assert.That(first.Convert(10d, to), Is.EqualTo(5d));
            Assert.That(second.Convert(10d, to), Is.EqualTo(7.5d));

            MassUnit.RegisterExplicitConversion(MassUnit.BaseUnit, to, value => value + 10);

            Assert.That(first.Convert(10d, to), Is.EqualTo(30d));
            Assert.That(second.Convert(10d, to), Is.EqualTo(40d));
        }
    }
}
