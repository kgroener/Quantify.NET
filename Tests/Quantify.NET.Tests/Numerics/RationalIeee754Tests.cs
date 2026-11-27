using System;
using System.Numerics;
using NUnit.Framework;
using Quantify.NET.Numerics;

namespace Quantify.NET.Tests.Numerics
{
    [TestFixture(typeof(Rational32))]
    [TestFixture(typeof(Rational64))]
    [TestFixture(typeof(Rational128))]
    [TestFixture(typeof(Rational256))]
    public class RationalIeee754Tests<T>
        where T : IRationalValue, IFloatingPointIeee754<T>, IMinMaxValue<T>
    {
        // The worst case relative error of the closest representable value (about 1 / MaxComponent), limited by the precision of the double reference values
        private static readonly double Tolerance = Math.Max(1e-14, 1.0 /
                                                                   ( typeof(T) == typeof(Rational32) ? Rational<short>.MaxComponent
                                                                   : typeof(T) == typeof(Rational64) ? Rational<int>.MaxComponent
                                                                   : Rational<long>.MaxComponent));

        private static T V(double value) => T.CreateChecked(value);

        private static double D(T value) => double.CreateChecked(value);

        private static void AssertIsWithinTolerance(T actual, double expected)
        {
            var value = D(actual);
            Assert.That(value, Is.EqualTo(expected).Within(Tolerance * Math.Max(1, Math.Abs(expected))), $"Expected {expected} but was {value}");
        }

        #region Hyperbolic functions

        [Test]
        public void Test_Hyperbolic_MatchesMath([Values(-20, -1.5, -0.001, 0.001, 0.5, 1, 3.7, 20)] double value)
        {
            var x = V(value);
            var exact = D(x);
            using var _ = Assert.EnterMultipleScope();
            AssertIsWithinTolerance(T.Sinh(x), Math.Sinh(exact));
            AssertIsWithinTolerance(T.Cosh(x), Math.Cosh(exact));
            AssertIsWithinTolerance(T.Tanh(x), Math.Tanh(exact));
            AssertIsWithinTolerance(T.Asinh(x), Math.Asinh(exact));
        }

        [Test]
        public void Test_Acosh_MatchesMath([Values(1.0001, 1.5, 2, 10, 1e6)] double value)
        {
            AssertIsWithinTolerance(T.Acosh(V(value)), Math.Acosh(D(V(value))));
        }

        [Test]
        public void Test_Atanh_MatchesMath([Values(-0.999, -0.5, 0.001, 0.3, 0.9)] double value)
        {
            AssertIsWithinTolerance(T.Atanh(V(value)), Math.Atanh(D(V(value))));
        }

        [Test]
        public void Test_Hyperbolic_SmallArguments_KeepRelativePrecision()
        {
            var x = T.ScaleB(T.One, -20);
            var d = D(x);
            using var _ = Assert.EnterMultipleScope();
            AssertIsWithinTolerance(T.Sinh(x) / x, Math.Sinh(d) / d);
            AssertIsWithinTolerance(T.Tanh(x) / x, Math.Tanh(d) / d);
            AssertIsWithinTolerance(T.Asinh(x) / x, Math.Asinh(d) / d);
            AssertIsWithinTolerance(T.Atanh(x) / x, Math.Atanh(d) / d);
        }

        [Test]
        public void Test_Hyperbolic_SpecialValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.Sinh(T.Zero), Is.EqualTo(T.Zero));
            Assert.That(T.Cosh(T.Zero), Is.EqualTo(T.One));
            Assert.That(T.Tanh(T.Zero), Is.EqualTo(T.Zero));
            Assert.That(T.Asinh(T.Zero), Is.EqualTo(T.Zero));
            Assert.That(T.Acosh(T.One), Is.EqualTo(T.Zero));
            Assert.That(T.Atanh(T.Zero), Is.EqualTo(T.Zero));
            Assert.That(T.IsPositiveInfinity(T.Sinh(T.PositiveInfinity)), Is.True);
            Assert.That(T.IsNegativeInfinity(T.Sinh(T.NegativeInfinity)), Is.True);
            Assert.That(T.IsPositiveInfinity(T.Cosh(T.NegativeInfinity)), Is.True);
            Assert.That(T.Tanh(T.PositiveInfinity), Is.EqualTo(T.One));
            Assert.That(T.Tanh(T.NegativeInfinity), Is.EqualTo(T.NegativeOne));
            Assert.That(T.IsPositiveInfinity(T.Sinh(T.MaxValue)), Is.True);
            Assert.That(T.IsNaN(T.Acosh(V(0.5))), Is.True);
            Assert.That(T.IsPositiveInfinity(T.Atanh(T.One)), Is.True);
            Assert.That(T.IsNegativeInfinity(T.Atanh(T.NegativeOne)), Is.True);
            Assert.That(T.IsNaN(T.Atanh(V(2))), Is.True);
            Assert.That(T.IsNaN(T.Sinh(T.NaN)), Is.True);
        }

        #endregion

        #region Atan2

        [Test]
        public void Test_Atan2_MatchesMath([Values(-3, -0.5, 0, 0.25, 7)] double y, [Values(-2, -0.1, 0, 0.3, 5)] double x)
        {
            using var _ = Assert.EnterMultipleScope();
            AssertIsWithinTolerance(T.Atan2(V(y), V(x)), Math.Atan2(D(V(y)), D(V(x))));
            AssertIsWithinTolerance(T.Atan2Pi(V(y), V(x)), double.Atan2Pi(D(V(y)), D(V(x))));
        }

        [Test]
        public void Test_Atan2_InfiniteArguments([Values(double.NegativeInfinity, -1, 1, double.PositiveInfinity)] double y, [Values(double.NegativeInfinity, -1, 1, double.PositiveInfinity)] double x)
        {
            AssertIsWithinTolerance(T.Atan2(V(y), V(x)), Math.Atan2(y, x));
        }

        [Test]
        public void Test_Atan2Pi_ExactValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.Atan2Pi(T.One, T.One), Is.EqualTo(V(0.25)));
            Assert.That(T.Atan2Pi(T.One, T.NegativeOne), Is.EqualTo(V(0.75)));
            Assert.That(T.Atan2Pi(T.One, T.Zero), Is.EqualTo(V(0.5)));
            Assert.That(T.Atan2Pi(T.Zero, T.NegativeOne), Is.EqualTo(T.One));
            Assert.That(T.IsNaN(T.Atan2(T.NaN, T.One)), Is.True);
        }

        #endregion

        #region IEEE 754 functions

        [Test]
        public void Test_BitIncrement_BitDecrement_AreAdjacent([Values(-1000, -1, -0.3, 0.001, 1, 1.5, 3, 1e10)] double value)
        {
            var x = V(value);
            var next = T.BitIncrement(x);
            var previous = T.BitDecrement(x);

            using var _ = Assert.EnterMultipleScope();
            Assert.That(next, Is.GreaterThan(x));
            Assert.That(previous, Is.LessThan(x));
            Assert.That(T.BitDecrement(next), Is.EqualTo(x));
            Assert.That(T.BitIncrement(previous), Is.EqualTo(x));
        }

        [Test]
        public void Test_BitIncrement_BitDecrement_SpecialValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.BitIncrement(T.MaxValue), Is.EqualTo(T.PositiveInfinity));
            Assert.That(T.BitDecrement(T.PositiveInfinity), Is.EqualTo(T.MaxValue));
            Assert.That(T.BitIncrement(T.NegativeInfinity), Is.EqualTo(T.MinValue));
            Assert.That(T.BitDecrement(T.MinValue), Is.EqualTo(T.NegativeInfinity));
            Assert.That(T.BitDecrement(T.BitIncrement(T.Zero)), Is.EqualTo(T.Zero));
            Assert.That(T.BitIncrement(T.BitDecrement(T.Zero)), Is.EqualTo(T.Zero));
            Assert.That(T.ScaleB(T.BitIncrement(T.Zero), -1), Is.EqualTo(T.Zero));
            Assert.That(T.IsNaN(T.BitIncrement(T.NaN)), Is.True);
        }

        // 2^MinExponent: Epsilon is 1 / MaxComponent times this value
        private static T SmallestNormal => T.ScaleB(T.One, T.ILogB(T.Epsilon) + (int)((IRationalValue)T.One).MaxComponent.GetBitLength());

        [Test]
        public void Test_Epsilon_IsSmallestPositiveValue()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.BitIncrement(T.Zero), Is.EqualTo(T.Epsilon));
            Assert.That(T.BitDecrement(T.Zero), Is.EqualTo(-T.Epsilon));
            Assert.That(T.BitDecrement(T.Epsilon), Is.EqualTo(T.Zero));
            Assert.That(T.Epsilon, Is.GreaterThan(T.Zero));
            Assert.That(T.IsSubnormal(T.Epsilon), Is.True);
            Assert.That(T.IsNormal(T.Epsilon), Is.False);
            Assert.That(T.Epsilon / T.One, Is.EqualTo(T.Epsilon));
        }

        [Test]
        public void Test_Subnormal_BoundaryWithSmallestNormal()
        {
            var below = T.BitDecrement(SmallestNormal);
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.IsNormal(SmallestNormal), Is.True);
            Assert.That(T.IsSubnormal(SmallestNormal), Is.False);
            Assert.That(T.IsSubnormal(below), Is.True);
            Assert.That(T.BitIncrement(below), Is.EqualTo(SmallestNormal));
            Assert.That(T.BitIncrement(T.BitIncrement(T.Epsilon)), Is.GreaterThan(T.BitIncrement(T.Epsilon)));
            Assert.That(T.BitDecrement(T.BitIncrement(T.Epsilon)), Is.EqualTo(T.Epsilon));
        }

        [Test]
        public void Test_Subnormal_Arithmetic_UnderflowsGradually()
        {
            var third = SmallestNormal / V(3);
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.IsSubnormal(third), Is.True);
            Assert.That(third * V(3), Is.EqualTo(SmallestNormal));
            Assert.That(T.Epsilon * T.One, Is.EqualTo(T.Epsilon));
            Assert.That(T.Epsilon + T.Epsilon, Is.EqualTo(T.ScaleB(T.Epsilon, 1)));
            Assert.That(T.Epsilon + T.Epsilon - T.Epsilon, Is.EqualTo(T.Epsilon));
            Assert.That(T.Epsilon * T.Epsilon, Is.EqualTo(T.Zero));
            Assert.That(T.Ceiling(T.Epsilon), Is.EqualTo(T.One));
            Assert.That(T.Truncate(T.Epsilon), Is.EqualTo(T.Zero));
            AssertIsWithinTolerance(T.Exp(T.Log(T.Epsilon)) / T.Epsilon, 1);
            AssertIsWithinTolerance(T.Sqrt(T.Epsilon) * T.Sqrt(T.Epsilon) / T.Epsilon, 1);
        }

        [Test]
        public void Test_Subnormal_RoundTripsThroughFormatting([Values("R", "G")] string format)
        {
            var values = new[] { T.Epsilon, -T.Epsilon, T.BitIncrement(T.Epsilon), T.BitDecrement(SmallestNormal), SmallestNormal / V(3) };
            foreach (var value in values)
            {
                Assert.That(T.Parse(value.ToString(format, System.Globalization.CultureInfo.InvariantCulture), System.Globalization.CultureInfo.InvariantCulture), Is.EqualTo(value));
            }
        }

        [Test]
        public void Test_FusedMultiplyAdd_IsRoundedOnce()
        {
            // The square of the value just above one is not representable, so only an unrounded product leaves a residual
            var x = T.BitIncrement(T.One);
            var rounded = x * x;
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.FusedMultiplyAdd(V(2), V(3), V(4)), Is.EqualTo(V(10)));
            Assert.That(rounded - rounded, Is.EqualTo(T.Zero));
            Assert.That(T.FusedMultiplyAdd(x, x, -rounded), Is.Not.EqualTo(T.Zero));
            Assert.That(T.IsNegativeInfinity(T.FusedMultiplyAdd(T.MaxValue, T.MaxValue, T.NegativeInfinity)), Is.True);
            Assert.That(T.IsNaN(T.FusedMultiplyAdd(T.PositiveInfinity, T.Zero, T.One)), Is.True);
        }

        [Test]
        public void Test_Ieee754Remainder_MatchesMath([Values(-7.5, -5, 0.3, 5, 7, 10.25)] double x, [Values(-3, 0.7, 2, 4)] double y)
        {
            AssertIsWithinTolerance(T.Ieee754Remainder(V(x), V(y)), Math.IEEERemainder(D(V(x)), D(V(y))));
        }

        [Test]
        public void Test_Ieee754Remainder_SpecialValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.Ieee754Remainder(V(5), V(2)), Is.EqualTo(T.One));
            Assert.That(T.Ieee754Remainder(V(7), V(2)), Is.EqualTo(T.NegativeOne));
            Assert.That(T.Ieee754Remainder(V(3), T.PositiveInfinity), Is.EqualTo(V(3)));
            Assert.That(T.IsNaN(T.Ieee754Remainder(T.One, T.Zero)), Is.True);
            Assert.That(T.IsNaN(T.Ieee754Remainder(T.PositiveInfinity, T.One)), Is.True);
        }

        [Test]
        public void Test_ILogB_MatchesMath([Values(-1000, -0.3, 0.001, 1, 1.999, 2, 1e10)] double value)
        {
            Assert.That(T.ILogB(V(value)), Is.EqualTo(Math.ILogB(D(V(value)))));
        }

        [Test]
        public void Test_ILogB_SpecialValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.ILogB(T.Zero), Is.EqualTo(int.MinValue));
            Assert.That(T.ILogB(T.NaN), Is.EqualTo(int.MaxValue));
            Assert.That(T.ILogB(T.PositiveInfinity), Is.EqualTo(int.MaxValue));
            Assert.That(T.ScaleB(T.One, T.ILogB(T.MaxValue)), Is.LessThanOrEqualTo(T.MaxValue));
            Assert.That(T.ScaleB(T.One, T.ILogB(T.MaxValue) + 1), Is.GreaterThan(T.MaxValue));
        }

        [Test]
        public void Test_ScaleB_IsExact([Values(-0.3, 1, 1.5, 7)] double value, [Values(-20, -1, 0, 3, 40)] int n)
        {
            var x = V(value);
            Assert.That(T.ScaleB(x, n), Is.EqualTo(x * T.Exp2(V(n))));
        }

        [Test]
        public void Test_ScaleB_SaturatesAndFlushes()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.ScaleB(T.One, int.MaxValue), Is.EqualTo(T.PositiveInfinity));
            Assert.That(T.ScaleB(T.NegativeOne, int.MaxValue), Is.EqualTo(T.NegativeInfinity));
            Assert.That(T.ScaleB(T.One, int.MinValue), Is.EqualTo(T.Zero));
        }

        [Test]
        public void Test_NegativeZero_IsZero()
        {
            Assert.That(T.NegativeZero, Is.EqualTo(T.Zero));
        }

        #endregion
    }
}
