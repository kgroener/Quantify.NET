using System;
using System.Numerics;
using NUnit.Framework;
using Quantify.NET.Numerics;

namespace Quantify.NET.Tests.Numerics
{
    [TestFixture(typeof(Rational16))]
    [TestFixture(typeof(Rational32))]
    [TestFixture(typeof(Rational64))]
    [TestFixture(typeof(Rational128))]
    [TestFixture(typeof(Rational256))]
    public class RationalMathTests<T>
        where T : IRationalValue, IFloatingPoint<T>, IMinMaxValue<T>, IPowerFunctions<T>, IRootFunctions<T>, ITrigonometricFunctions<T>, IExponentialFunctions<T>, ILogarithmicFunctions<T>
    {
        // The worst case relative error of the closest representable value (about 1 / MaxComponent), limited by the precision of the double reference values
        private static readonly double Tolerance = Math.Max(1e-14, 1.0 /
                                                                   ( typeof(T) == typeof(Rational16) ? (double)Rational<sbyte>.MaxComponent
                                                                   : typeof(T) == typeof(Rational32) ? Rational<short>.MaxComponent
                                                                   : typeof(T) == typeof(Rational64) ? Rational<int>.MaxComponent
                                                                   : Rational<long>.MaxComponent));

        private static T NaN => T.Zero / T.Zero;

        private static T PositiveInfinity => T.One / T.Zero;

        private static T NegativeInfinity => T.NegativeOne / T.Zero;

        private static T V(double value) => T.CreateChecked(value);

        private static double D(T value) => double.CreateChecked(value);

        private static void AssertIsWithinTolerance(T actual, double expected, double errorFactor = 1)
        {
            var value = D(actual);
            Assert.That(value, Is.EqualTo(expected).Within(errorFactor * Tolerance * Math.Max(1, Math.Abs(expected))), $"Expected {expected} but was {value}");
        }

        private static void AssertIsWithinTolerance(T x, Func<T, T> function, Func<double, double> reference)
        {
            AssertIsWithinTolerance(function(x), reference(D(x)));
        }

        #region Logarithmic functions

        [Test]
        public void Test_Log_MatchesMath([Values(0.01, 0.1, 0.5, 0.999, 1.5, 2, 10, 100)] double value)
        {
            AssertIsWithinTolerance(V(value), T.Log, Math.Log);
        }

        [Test]
        public void Test_Log_ExactValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.Log(T.One), Is.EqualTo(T.Zero));
            AssertIsWithinTolerance(T.Log(T.E), 1);
        }

        [Test]
        public void Test_Log_SpecialValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.IsNegativeInfinity(T.Log(T.Zero)), Is.True);
            Assert.That(T.IsPositiveInfinity(T.Log(PositiveInfinity)), Is.True);
            Assert.That(T.IsNaN(T.Log(T.NegativeOne)), Is.True);
            Assert.That(T.IsNaN(T.Log(NaN)), Is.True);
        }

        [Test]
        public void Test_LogWithBase_MatchesMath([Values(0.1, 0.5, 3, 100)] double value, [Values(0.5, 2, 3, 10)] double newBase)
        {
            AssertIsWithinTolerance(T.Log(V(value), V(newBase)), Math.Log(D(V(value)), D(V(newBase))));
        }

        [Test]
        public void Test_LogWithBase_SpecialValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.Log(V(8), V(2)), Is.EqualTo(V(3)));
            Assert.That(T.IsNaN(T.Log(V(2), T.One)), Is.True);
            Assert.That(T.IsNaN(T.Log(V(2), T.Zero)), Is.True);
            Assert.That(T.IsNaN(T.Log(V(2), NaN)), Is.True);
            Assert.That(T.IsNaN(T.Log(V(-2), V(2))), Is.True);
        }

        [Test]
        public void Test_Log2_MatchesMath([Values(0.1, 0.75, 3, 100)] double value)
        {
            AssertIsWithinTolerance(V(value), T.Log2, Math.Log2);
        }

        [Test]
        public void Test_Log2_PowersOfTwo_AreExact([Values(-5, -1, 0, 1, 3, 7)] int power)
        {
            Assert.That(T.Log2(V(Math.Pow(2, power))), Is.EqualTo(V(power)));
        }

        [Test]
        public void Test_Log2_SpecialValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.IsNegativeInfinity(T.Log2(T.Zero)), Is.True);
            Assert.That(T.IsNaN(T.Log2(T.NegativeOne)), Is.True);
        }

        [Test]
        public void Test_Log10_MatchesMath([Values(0.1, 0.75, 3, 200)] double value)
        {
            AssertIsWithinTolerance(V(value), T.Log10, Math.Log10);
        }

        [Test]
        public void Test_Log10_PowersOfTen_AreExact([Values(0, 1, 2)] int power)
        {
            Assert.That(T.Log10(V(Math.Pow(10, power))), Is.EqualTo(V(power)));
        }

        [Test]
        public void Test_Log10_SpecialValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.IsNegativeInfinity(T.Log10(T.Zero)), Is.True);
            Assert.That(T.IsNaN(T.Log10(T.NegativeOne)), Is.True);
        }

        #endregion

        #region Exponential functions

        [Test]
        public void Test_Exp_MatchesMath([Values(-4, -1, -0.5, 0.001, 0.5, 1, 2.5, 5)] double value)
        {
            AssertIsWithinTolerance(V(value), T.Exp, Math.Exp);
        }

        [Test]
        public void Test_Exp_SpecialValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.Exp(T.Zero), Is.EqualTo(T.One));
            Assert.That(T.IsPositiveInfinity(T.Exp(T.MaxValue)), Is.True);
            Assert.That(T.Exp(T.MinValue), Is.EqualTo(T.Zero));
            Assert.That(T.IsPositiveInfinity(T.Exp(PositiveInfinity)), Is.True);
            Assert.That(T.Exp(NegativeInfinity), Is.EqualTo(T.Zero));
            Assert.That(T.IsNaN(T.Exp(NaN)), Is.True);
        }

        [Test]
        public void Test_Exp_InverseOfLog([Values(0.25, 3, 50)] double value)
        {
            // The rounding error of the logarithm is amplified by its magnitude
            AssertIsWithinTolerance(T.Exp(T.Log(V(value))), D(V(value)), 1 + Math.Abs(Math.Log(value)));
        }

        [Test]
        public void Test_Exp2_MatchesMath([Values(-3.5, -0.25, 0.5, 1.5, 6.3)] double value)
        {
            AssertIsWithinTolerance(V(value), T.Exp2, x => Math.Pow(2, x));
        }

        [Test]
        public void Test_Exp2_Integers_AreExact([Values(-5, -1, 0, 1, 3, 7)] int power)
        {
            Assert.That(T.Exp2(V(power)), Is.EqualTo(V(Math.Pow(2, power))));
        }

        [Test]
        public void Test_Exp2_SpecialValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.IsPositiveInfinity(T.Exp2(T.MaxValue)), Is.True);
            Assert.That(T.Exp2(T.MinValue), Is.EqualTo(T.Zero));
            Assert.That(T.IsNaN(T.Exp2(NaN)), Is.True);
        }

        [Test]
        public void Test_Exp10_MatchesMath([Values(-1.5, -0.25, 0.5, 1.3, 2.2)] double value)
        {
            AssertIsWithinTolerance(V(value), T.Exp10, x => Math.Pow(10, x));
        }

        [Test]
        public void Test_Exp10_Integers_AreExact([Values(-1, 0, 1, 2)] int power)
        {
            var expected = power < 0 ? T.One / V(Math.Pow(10, -power)) : V(Math.Pow(10, power));
            Assert.That(T.Exp10(V(power)), Is.EqualTo(expected));
        }

        [Test]
        public void Test_Exp10_SpecialValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.IsPositiveInfinity(T.Exp10(T.MaxValue)), Is.True);
            Assert.That(T.Exp10(T.MinValue), Is.EqualTo(T.Zero));
            Assert.That(T.IsNaN(T.Exp10(NaN)), Is.True);
        }

        #endregion

        #region Trigonometric functions

        [Test]
        public void Test_Sin_MatchesMath([Values(-3, -0.5, 0.01, 0.5, 1, 2, 3, 10, 200)] double value)
        {
            AssertIsWithinTolerance(V(value), T.Sin, Math.Sin);
        }

        [Test]
        public void Test_Cos_MatchesMath([Values(-3, -0.5, 0.01, 0.5, 1, 2, 3, 10, 200)] double value)
        {
            AssertIsWithinTolerance(V(value), T.Cos, Math.Cos);
        }

        [Test]
        public void Test_Tan_MatchesMath([Values(-1.2, -0.5, 0.01, 0.5, 1, 2, 3, 10)] double value)
        {
            AssertIsWithinTolerance(V(value), T.Tan, Math.Tan);
        }

        [Test]
        public void Test_SinCos_MatchesSinAndCos([Values(-2, 0.3, 1, 5)] double value)
        {
            var x = V(value);
            var (sin, cos) = T.SinCos(x);

            using var _ = Assert.EnterMultipleScope();
            Assert.That(sin, Is.EqualTo(T.Sin(x)));
            Assert.That(cos, Is.EqualTo(T.Cos(x)));
        }

        [Test]
        public void Test_Trigonometric_ExactValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.Sin(T.Zero), Is.EqualTo(T.Zero));
            Assert.That(T.Cos(T.Zero), Is.EqualTo(T.One));
            Assert.That(T.Tan(T.Zero), Is.EqualTo(T.Zero));
        }

        [Test]
        public void Test_Trigonometric_SpecialValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.IsNaN(T.Sin(PositiveInfinity)), Is.True);
            Assert.That(T.IsNaN(T.Cos(NegativeInfinity)), Is.True);
            Assert.That(T.IsNaN(T.Tan(NaN)), Is.True);
            Assert.That(T.IsNaN(T.SinCos(PositiveInfinity).Sin), Is.True);
            Assert.That(T.IsNaN(T.SinPi(PositiveInfinity)), Is.True);
            Assert.That(T.IsNaN(T.CosPi(NaN)), Is.True);
            Assert.That(T.IsNaN(T.TanPi(NegativeInfinity)), Is.True);
        }

        [Test]
        public void Test_SinPi_MatchesMath([Values(-0.75, 0.1, 0.3, 1.25, 7.6)] double value)
        {
            AssertIsWithinTolerance(V(value), T.SinPi, x => Math.Sin(Math.PI * x));
        }

        [Test]
        public void Test_CosPi_MatchesMath([Values(-0.75, 0.1, 0.3, 1.25, 7.6)] double value)
        {
            AssertIsWithinTolerance(V(value), T.CosPi, x => Math.Cos(Math.PI * x));
        }

        [Test]
        public void Test_TanPi_MatchesMath([Values(-0.4, 0.1, 0.3, 1.2)] double value)
        {
            AssertIsWithinTolerance(V(value), T.TanPi, x => Math.Tan(Math.PI * x));
        }

        [Test]
        public void Test_PiFunctions_ExactValues()
        {
            var half = V(0.5);

            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.SinPi(half), Is.EqualTo(T.One));
            Assert.That(T.CosPi(half), Is.EqualTo(T.Zero));
            Assert.That(T.SinPi(T.One), Is.EqualTo(T.Zero));
            Assert.That(T.CosPi(T.One), Is.EqualTo(T.NegativeOne));
            Assert.That(T.SinPi(V(-1.5)), Is.EqualTo(T.One));
            Assert.That(T.CosPi(V(100)), Is.EqualTo(T.One));
            Assert.That(T.TanPi(V(0.25)), Is.EqualTo(T.One));
            Assert.That(T.TanPi(T.One), Is.EqualTo(T.Zero));
            Assert.That(T.SinCosPi(half), Is.EqualTo((T.One, T.Zero)));
        }

        [Test]
        public void Test_Asin_MatchesMath([Values(-1, -0.5, 0.01, 0.3, 0.9, 0.999)] double value)
        {
            AssertIsWithinTolerance(V(value), T.Asin, Math.Asin);
        }

        [Test]
        public void Test_Acos_MatchesMath([Values(-1, -0.5, 0.01, 0.3, 0.9, 0.999)] double value)
        {
            AssertIsWithinTolerance(V(value), T.Acos, Math.Acos);
        }

        [Test]
        public void Test_Atan_MatchesMath([Values(-100, -1, -0.5, 0.01, 0.3, 2, 50)] double value)
        {
            AssertIsWithinTolerance(V(value), T.Atan, Math.Atan);
        }

        [Test]
        public void Test_AsinPi_MatchesMath([Values(-0.5, 0.01, 0.3, 0.9)] double value)
        {
            AssertIsWithinTolerance(V(value), T.AsinPi, x => Math.Asin(x) / Math.PI);
        }

        [Test]
        public void Test_AcosPi_MatchesMath([Values(-0.9, 0.01, 0.3, 0.9)] double value)
        {
            AssertIsWithinTolerance(V(value), T.AcosPi, x => Math.Acos(x) / Math.PI);
        }

        [Test]
        public void Test_AtanPi_MatchesMath([Values(-100, -0.5, 0.01, 0.3, 2)] double value)
        {
            AssertIsWithinTolerance(V(value), T.AtanPi, x => Math.Atan(x) / Math.PI);
        }

        [Test]
        public void Test_InverseTrigonometric_ExactValues()
        {
            var half = V(0.5);

            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.Asin(T.Zero), Is.EqualTo(T.Zero));
            Assert.That(T.Acos(T.One), Is.EqualTo(T.Zero));
            Assert.That(T.Atan(T.Zero), Is.EqualTo(T.Zero));
            Assert.That(T.Acos(T.NegativeOne), Is.EqualTo(T.Pi));
            Assert.That(T.AsinPi(T.One), Is.EqualTo(half));
            Assert.That(T.AsinPi(half), Is.EqualTo(T.One / V(6)));
            Assert.That(T.AcosPi(T.NegativeOne), Is.EqualTo(T.One));
            Assert.That(T.AcosPi(half), Is.EqualTo(T.One / V(3)));
            Assert.That(T.AtanPi(T.One), Is.EqualTo(V(0.25)));
            Assert.That(T.AtanPi(PositiveInfinity), Is.EqualTo(half));
            Assert.That(T.AtanPi(NegativeInfinity), Is.EqualTo(-half));
        }

        [Test]
        public void Test_InverseTrigonometric_SpecialValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.IsNaN(T.Asin(V(1.5))), Is.True);
            Assert.That(T.IsNaN(T.Acos(V(-1.5))), Is.True);
            Assert.That(T.IsNaN(T.AsinPi(PositiveInfinity)), Is.True);
            Assert.That(T.IsNaN(T.AcosPi(NaN)), Is.True);
            Assert.That(T.IsNaN(T.Atan(NaN)), Is.True);
            AssertIsWithinTolerance(T.Atan(PositiveInfinity), Math.PI / 2);
            AssertIsWithinTolerance(T.Atan(NegativeInfinity), -Math.PI / 2);
        }

        #endregion

        #region Power and root functions

        [Test]
        public void Test_Sqrt_MatchesMath([Values(0.01, 0.3, 2, 3, 10, 200)] double value)
        {
            AssertIsWithinTolerance(V(value), T.Sqrt, Math.Sqrt);
        }

        [Test]
        public void Test_Sqrt_ExactValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.Sqrt(V(4)), Is.EqualTo(V(2)));
            Assert.That(T.Sqrt(V(0.25)), Is.EqualTo(V(0.5)));
            Assert.That(T.Sqrt(V(2.25)), Is.EqualTo(V(1.5)));
            Assert.That(T.Sqrt(V(128)), Is.EqualTo(T.Sqrt(V(2)) * V(8)));
            Assert.That(T.Sqrt(T.Zero), Is.EqualTo(T.Zero));
        }

        [Test]
        public void Test_Sqrt_SpecialValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.IsNaN(T.Sqrt(T.NegativeOne)), Is.True);
            Assert.That(T.IsNaN(T.Sqrt(NegativeInfinity)), Is.True);
            Assert.That(T.IsPositiveInfinity(T.Sqrt(PositiveInfinity)), Is.True);
            Assert.That(T.IsNaN(T.Sqrt(NaN)), Is.True);
        }

        [Test]
        public void Test_Cbrt_MatchesMath([Values(-10, -0.3, 0.01, 2, 3, 200)] double value)
        {
            AssertIsWithinTolerance(V(value), T.Cbrt, Math.Cbrt);
        }

        [Test]
        public void Test_Cbrt_ExactValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.Cbrt(V(-27)), Is.EqualTo(V(-3)));
            Assert.That(T.Cbrt(V(0.125)), Is.EqualTo(V(0.5)));
            Assert.That(T.Cbrt(T.Zero), Is.EqualTo(T.Zero));
            Assert.That(T.IsNegativeInfinity(T.Cbrt(NegativeInfinity)), Is.True);
            Assert.That(T.IsNaN(T.Cbrt(NaN)), Is.True);
        }

        [Test]
        public void Test_RootN_MatchesMath([Values(0.01, 3, 200)] double value, [Values(-3, -1, 2, 4, 5, 100)] int n)
        {
            AssertIsWithinTolerance(T.RootN(V(value), n), Math.Pow(D(V(value)), 1.0 / n));
        }

        [Test]
        public void Test_RootN_ExactValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.RootN(V(32), 5), Is.EqualTo(V(2)));
            Assert.That(T.RootN(V(-8), 3), Is.EqualTo(V(-2)));
            Assert.That(T.RootN(V(16), -4), Is.EqualTo(V(0.5)));
            Assert.That(T.RootN(V(3), 1), Is.EqualTo(V(3)));
        }

        [Test]
        public void Test_RootN_SpecialValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.IsNaN(T.RootN(V(-8), 2)), Is.True);
            Assert.That(T.IsNaN(T.RootN(V(8), 0)), Is.True);
            Assert.That(T.IsNaN(T.RootN(NaN, 3)), Is.True);
            Assert.That(T.RootN(T.Zero, 3), Is.EqualTo(T.Zero));
            Assert.That(T.IsPositiveInfinity(T.RootN(T.Zero, -3)), Is.True);
            Assert.That(T.IsPositiveInfinity(T.RootN(PositiveInfinity, 3)), Is.True);
            Assert.That(T.RootN(PositiveInfinity, -3), Is.EqualTo(T.Zero));
        }

        [Test]
        public void Test_Hypot_MatchesMath([Values(-3, 0.01, 1, 7.5)] double x, [Values(-2, 0.3, 1, 10)] double y)
        {
            AssertIsWithinTolerance(T.Hypot(V(x), V(y)), Math.Sqrt((D(V(x)) * D(V(x))) + (D(V(y)) * D(V(y)))));
        }

        [Test]
        public void Test_Hypot_ExactValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.Hypot(V(3), V(4)), Is.EqualTo(V(5)));
            Assert.That(T.Hypot(V(-5), V(12)), Is.EqualTo(V(13)));
            Assert.That(T.Hypot(T.Zero, V(-3)), Is.EqualTo(V(3)));
        }

        [Test]
        public void Test_Hypot_SpecialValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.IsPositiveInfinity(T.Hypot(NegativeInfinity, NaN)), Is.True);
            Assert.That(T.IsPositiveInfinity(T.Hypot(T.One, PositiveInfinity)), Is.True);
            Assert.That(T.IsNaN(T.Hypot(T.One, NaN)), Is.True);
        }

        [Test]
        public void Test_Pow_MatchesMath([Values(0.1, 0.5, 1.5, 3, 10)] double x, [Values(-2.5, -1, 0.5, 1.7, 2)] double y)
        {
            AssertIsWithinTolerance(T.Pow(V(x), V(y)), Math.Pow(D(V(x)), D(V(y))));
        }

        [Test]
        public void Test_Pow_ExactValues()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.Pow(V(2), V(3)), Is.EqualTo(V(8)));
            Assert.That(T.Pow(V(-2), V(3)), Is.EqualTo(V(-8)));
            Assert.That(T.Pow(V(-2), V(-2)), Is.EqualTo(V(0.25)));
            Assert.That(T.Pow(V(1.5), V(2)), Is.EqualTo(V(2.25)));
            Assert.That(T.Pow(V(4), V(0.5)), Is.EqualTo(V(2)));
            Assert.That(T.Pow(V(7), T.Zero), Is.EqualTo(T.One));
            Assert.That(T.Pow(T.One, V(123)), Is.EqualTo(T.One));
        }

        [Test]
        public void Test_Pow_SpecialValues()
        {
            var half = V(0.5);
            var two = V(2);
            var three = V(3);

            using var _ = Assert.EnterMultipleScope();
            Assert.That(T.Pow(NaN, T.Zero), Is.EqualTo(T.One));
            Assert.That(T.Pow(T.One, NaN), Is.EqualTo(T.One));
            Assert.That(T.IsNaN(T.Pow(NaN, two)), Is.True);
            Assert.That(T.IsNaN(T.Pow(two, NaN)), Is.True);
            Assert.That(T.IsNaN(T.Pow(-two, half)), Is.True);
            Assert.That(T.Pow(T.Zero, two), Is.EqualTo(T.Zero));
            Assert.That(T.IsPositiveInfinity(T.Pow(T.Zero, -two)), Is.True);
            Assert.That(T.IsPositiveInfinity(T.Pow(PositiveInfinity, two)), Is.True);
            Assert.That(T.Pow(PositiveInfinity, -two), Is.EqualTo(T.Zero));
            Assert.That(T.IsNegativeInfinity(T.Pow(NegativeInfinity, three)), Is.True);
            Assert.That(T.IsPositiveInfinity(T.Pow(NegativeInfinity, two)), Is.True);
            Assert.That(T.Pow(T.NegativeOne, PositiveInfinity), Is.EqualTo(T.One));
            Assert.That(T.IsPositiveInfinity(T.Pow(two, PositiveInfinity)), Is.True);
            Assert.That(T.Pow(two, NegativeInfinity), Is.EqualTo(T.Zero));
            Assert.That(T.Pow(half, PositiveInfinity), Is.EqualTo(T.Zero));
            Assert.That(T.IsPositiveInfinity(T.Pow(half, NegativeInfinity)), Is.True);
            Assert.That(T.IsPositiveInfinity(T.Pow(two, T.MaxValue)), Is.True);
            Assert.That(T.Pow(two, T.MinValue), Is.EqualTo(T.Zero));
            Assert.That(T.IsPositiveInfinity(T.Pow(T.MaxValue, two)), Is.True);
        }

        #endregion
    }
}
