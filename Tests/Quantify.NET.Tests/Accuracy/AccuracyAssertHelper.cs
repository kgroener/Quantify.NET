using System;
using System.Numerics;
using NUnit.Framework;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Tests.Accuracy
{
    internal class AccuracyAssertHelper
    {
        private const double ACCURACY_SPEC = 1E-15;

        public static void AssertAccuracy<TQuantity, TValue, TUnit>(TQuantity q1, TUnit unit, TValue expectedValue)
            where TQuantity : struct, IQuantity<TQuantity, TValue, TUnit>
            where TValue : struct, IConvertible, IFloatingPoint<TValue>, IPowerFunctions<TValue>
            where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
        {
            // Convert to the specified unit and check if the value is as expected
            var q2 = q1.ConvertTo(unit);
            Assert.That(q2.Value, Is.EqualTo(expectedValue).Within(TValue.CreateChecked(ACCURACY_SPEC)));

            // Convert back to the original unit and check if the value is the exact same as the original
            var q3 = q2.ConvertTo(q1.Unit);
            Assert.That(q3.Value, Is.EqualTo(q1.Value));
        }

        public static void AssertRoundTrip<TQuantity, TValue, TUnit>(TQuantity q1, TUnit unit)
            where TQuantity : struct, IQuantity<TQuantity, TValue, TUnit>
            where TValue : struct, IConvertible, IFloatingPoint<TValue>, IPowerFunctions<TValue>
            where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
        {
            var q3 = q1.ConvertTo(unit).ConvertTo(q1.Unit);
            Assert.That(q3.Value, Is.EqualTo(q1.Value).Within(1).Ulps, $"Round-trip {q1.Unit} -> {unit} -> {q1.Unit} changed value {q1.Value} to {q3.Value}");
        }

        public static void AssertWithinUlps<TQuantity, TUnit>(TQuantity q1, TUnit unit, double expectedValue, long maxUlps)
            where TQuantity : struct, IQuantity<TQuantity, double, TUnit>
            where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
        {
            var actual = q1.ConvertTo(unit).Value;
            var distance = GetUlpDistance(actual, expectedValue);
            Assert.That(distance, Is.LessThanOrEqualTo(maxUlps), $"Converting {q1.Value} {q1.Unit} to {unit}: expected {expectedValue:R}, got {actual:R} ({distance} ULPs off)");
        }

        public static long GetUlpDistance(double a, double b)
        {
            if (double.IsNaN(a) || double.IsNaN(b))
            {
                return long.MaxValue;
            }

            if (a == b)
            {
                return 0;
            }

            var ia = ToOrderedBits(a);
            var ib = ToOrderedBits(b);
            return ia > ib ? ia - ib : ib - ia;
        }

        private static long ToOrderedBits(double value)
        {
            var bits = BitConverter.DoubleToInt64Bits(value);
            return bits < 0 ? long.MinValue - bits : bits;
        }
    }
}
