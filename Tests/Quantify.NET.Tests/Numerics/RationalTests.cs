using System;
using System.Globalization;
using System.Numerics;
using NUnit.Framework;
using Quantify.NET.Numerics;

namespace Quantify.NET.Tests.Numerics
{
    public class RationalTests
    {
        [Test]
        public void Test_SizeOf_CorrectSizes()
        {
            using var _ = Assert.EnterMultipleScope();

            unsafe
            {
                Assert.That(sizeof(Rational16), Is.EqualTo(2));
                Assert.That(sizeof(Rational32), Is.EqualTo(4));
                Assert.That(sizeof(Rational64), Is.EqualTo(8));
                Assert.That(sizeof(Rational128), Is.EqualTo(16));
                Assert.That(sizeof(Rational256), Is.EqualTo(32));
            }
        }

        [Test]
        public void Test_Construction_ReducesFraction()
        {
            var value = new Rational32(6, -8);

            Assert.That(value.Numerator, Is.EqualTo((short)-3));
            Assert.That(value.Denominator, Is.EqualTo((short)2));
            Assert.That(value.Exponent, Is.EqualTo(-1));
        }

        [Test]
        public void Test_Default_IsZero()
        {
            Assert.That(Rational32.IsZero(default), Is.True);
            Assert.That(default(Rational32), Is.EqualTo(Rational32.Zero));
        }

        [Test]
        public void Test_Arithmetic_ExactResults()
        {
            var a = new Rational64(1, 3);
            var b = new Rational64(1, 6);

            Assert.That(a + b, Is.EqualTo(new Rational64(1, 2)));
            Assert.That(a - b, Is.EqualTo(new Rational64(1, 6)));
            Assert.That(a * b, Is.EqualTo(new Rational64(1, 18)));
            Assert.That(a / b, Is.EqualTo(new Rational64(2)));
            Assert.That(new Rational64(7, 2) % new Rational64(1), Is.EqualTo(new Rational64(1, 2)));
            Assert.That(-a, Is.EqualTo(new Rational64(-1, 3)));
        }

        [Test]
        public void Test_Arithmetic_ThirdTimesThree_IsExactlyOne()
        {
            var third = Rational128.One / new Rational128(3);

            Assert.That(third * new Rational128(3), Is.EqualTo(Rational128.One));
        }

        [Test]
        public void Test_Arithmetic_Overflow_SaturatesToInfinity()
        {
            using var _ = Assert.EnterMultipleScope();
            Assert.That(Rational16.IsFinite(Rational16.MaxValue - 1), Is.True);
            Assert.That(Rational16.IsPositiveInfinity(Rational16.MaxValue + 1), Is.True);
            Assert.That(Rational16.IsFinite(Rational16.MinValue + 1), Is.True);
            Assert.That(Rational16.IsNegativeInfinity(Rational16.MinValue - 1), Is.True);
        }

        [Test]
        public void Test_Arithmetic_SpecialValues()
        {
            Assert.That(Rational32.IsPositiveInfinity(Rational32.One / Rational32.Zero), Is.True);
            Assert.That(Rational32.IsNegativeInfinity(Rational32.NegativeOne / Rational32.Zero), Is.True);
            Assert.That(Rational32.IsNaN(Rational32.Zero / Rational32.Zero), Is.True);
            Assert.That(Rational32.IsNaN(Rational32.PositiveInfinity - Rational32.PositiveInfinity), Is.True);
            Assert.That(Rational32.NaN == Rational32.NaN, Is.False);
        }

        [Test]
        public void Test_Arithmetic_NonRepresentableResult_IsApproximated()
        {
            // The product is below the smallest representable exponent, so it flushes to zero
            var result = Rational16.Epsilon * Rational16.Epsilon;

            Assert.That(result, Is.EqualTo(Rational16.Zero));
        }

        [Test]
        public void Test_Pi_IsBestApproximation()
        {
            Assert.That(Rational16.Pi.Exponent, Is.EqualTo(1));
            AssertIsBestApproximation(Math.PI, Rational16.Pi.Numerator, Rational16.Pi.Denominator, Rational16.Pi.Exponent, Rational<sbyte>.MaxComponent);
            AssertIsBestApproximation(Math.PI, Rational32.Pi.Numerator, Rational32.Pi.Denominator, Rational32.Pi.Exponent, Rational<short>.MaxComponent);
            Assert.That(Math.Abs((double)Rational128.Pi - Math.PI), Is.LessThan(1e-15));
        }

        [Test]
        public void Test_Approximation_IsBestPossible_Rational16([Values(Math.PI, Math.E, 1.4142135623730951, 0.123456789, -2.718281828, 100.3, 0.001)] double value)
        {
            var approximation = (Rational16)value;

            AssertIsBestApproximation(value, approximation.Numerator, approximation.Denominator, approximation.Exponent, Rational<sbyte>.MaxComponent);
        }

        [Test]
        public void Test_Approximation_IsBestPossible_Rational32([Values(Math.PI, Math.E, 1.4142135623730951, 0.123456789, -2.718281828, 12345.678, 0.00001)] double value)
        {
            var approximation = (Rational32)value;

            AssertIsBestApproximation(value, approximation.Numerator, approximation.Denominator, approximation.Exponent, Rational<short>.MaxComponent);
        }

        [Test]
        public void Test_Sqrt2_Approximation_ImprovesWithBitSize()
        {
            var sqrt2 = Math.Sqrt(2);

            var error16 = Math.Abs((double)(Rational16)sqrt2 - sqrt2);
            var error32 = Math.Abs((double)(Rational32)sqrt2 - sqrt2);
            var error64 = Math.Abs((double)(Rational64)sqrt2 - sqrt2);

            Assert.That(error32, Is.LessThan(error16));
            Assert.That(error64, Is.LessThan(error32));
            Assert.That(error64, Is.LessThan(1e-15));
        }

        [Test]
        public void Test_Conversion_BetweenSizes()
        {
            var value = CreateChecked<Rational64, Rational16>(new Rational16(3, 7));

            Assert.That(value, Is.EqualTo(new Rational64(3, 7)));
        }

        [Test]
        public void Test_Conversion_ToIntegerAndDecimal()
        {
            var value = new Rational32(7, 2);

            Assert.That(int.CreateChecked(value), Is.EqualTo(3));
            Assert.That(decimal.CreateChecked(value), Is.EqualTo(3.5m));
            Assert.That(double.CreateChecked(value), Is.EqualTo(3.5));
            Assert.That(CreateChecked<Rational32, decimal>(3.5m), Is.EqualTo(value));
            Assert.Throws<OverflowException>(() => int.CreateChecked(Rational32.PositiveInfinity));
            Assert.That(int.CreateSaturating(Rational32.PositiveInfinity), Is.EqualTo(int.MaxValue));
        }

        [TestCase(2.5, 2.0, MidpointRounding.ToEven)]
        [TestCase(3.5, 4.0, MidpointRounding.ToEven)]
        [TestCase(2.5, 3.0, MidpointRounding.AwayFromZero)]
        [TestCase(-2.5, -3.0, MidpointRounding.AwayFromZero)]
        [TestCase(-2.5, -2.0, MidpointRounding.ToZero)]
        [TestCase(-2.25, -3.0, MidpointRounding.ToNegativeInfinity)]
        [TestCase(2.25, 3.0, MidpointRounding.ToPositiveInfinity)]
        public void Test_Round(double value, double expected, MidpointRounding mode)
        {
            Assert.That(Rational32.Round((Rational32)value, mode), Is.EqualTo((Rational32)expected));
        }

        [Test]
        public void Test_FloorCeilingTruncate()
        {
            var value = new Rational32(-7, 2);

            Assert.That(Rational32.Floor(value), Is.EqualTo(new Rational32(-4)));
            Assert.That(Rational32.Ceiling(value), Is.EqualTo(new Rational32(-3)));
            Assert.That(Rational32.Truncate(value), Is.EqualTo(new Rational32(-3)));
            Assert.That(Rational32.Round(new Rational32(1, 3), 2), Is.EqualTo(new Rational32(33, 100)));
        }

        [Test]
        public void Test_Comparison()
        {
            Assert.That(new Rational32(1, 3) < new Rational32(1, 2), Is.True);
            Assert.That(Rational32.NegativeInfinity < Rational32.MinValue, Is.True);
            Assert.That(Rational32.PositiveInfinity > Rational32.MaxValue, Is.True);
            Assert.That(Rational32.NaN < Rational32.One, Is.False);
            Assert.That(Max(new Rational32(1, 3), new Rational32(1, 2)), Is.EqualTo(new Rational32(1, 2)));
            Assert.That(Sign(new Rational32(-1, 3)), Is.EqualTo(-1));
        }

        [Test]
        public void Test_Classification()
        {
            Assert.That(Rational32.IsInteger(new Rational32(4, 2)), Is.True);
            Assert.That(Rational32.IsEvenInteger(new Rational32(4, 2)), Is.True);
            Assert.That(Rational32.IsOddInteger(new Rational32(3)), Is.True);
            Assert.That(Rational32.IsInteger(new Rational32(1, 2)), Is.False);
            Assert.That(Rational32.IsFinite(Rational32.PositiveInfinity), Is.False);
            Assert.That(Rational32.IsNegative(new Rational32(-1, 2)), Is.True);
        }

        [TestCase("3/4", 3, 4)]
        [TestCase("-6/8", -3, 4)]
        [TestCase("0.75", 3, 4)]
        [TestCase("-1.5e2", -150, 1)]
        [TestCase("25e-2", 1, 4)]
        public void Test_Parse(string text, int numerator, int denominator)
        {
            var value = Rational64.Parse(text, CultureInfo.InvariantCulture);

            Assert.That(value, Is.EqualTo(new Rational64(numerator, denominator)));
        }

        [Test]
        public void Test_Format_RoundTrips()
        {
            var value = new Rational32(-3, 4);
            var text = value.ToString(null, CultureInfo.InvariantCulture);

            Assert.That(text, Is.EqualTo("-3/4"));
            Assert.That(Rational32.Parse(text, CultureInfo.InvariantCulture), Is.EqualTo(value));
            Assert.That(value.ToString("F2", CultureInfo.InvariantCulture), Is.EqualTo("-0.75"));
        }

        [TestCase(-3, 4, "F2", "-0.75")]
        [TestCase(1, 3, "F30", "0.333333333333333333333333333333")]
        [TestCase(2, 3, "F0", "1")]
        [TestCase(1234567, 2, "N1", "617,283.5")]
        [TestCase(1, 8, "P1", "12.5 %")]
        [TestCase(1, 3, "E3", "3.333E-001")]
        [TestCase(-123456, 1, "e2", "-1.23e+005")]
        [TestCase(1, 3, "G5", "0.33333")]
        [TestCase(1, 4, "G", "0.25")]
        [TestCase(1, 400000000, "G3", "2.5E-09")]
        [TestCase(999999, 1, "G3", "1E+06")]
        public void Test_Format_ArbitraryPrecision(long numerator, long denominator, string format, string expected)
        {
            var value = new Rational128(numerator, denominator);

            Assert.That(value.ToString(format, CultureInfo.InvariantCulture), Is.EqualTo(expected));
        }

        [Test]
        public void Test_Format_Pi_BeyondDoublePrecision()
        {
            Assert.That(Rational128.Pi.ToString("F30", CultureInfo.InvariantCulture), Does.StartWith("3.1415926535897932384626433"));
        }

        [Test]
        public void Test_Rational256_ArithmeticAndPrecision()
        {
            var third = Rational256.One / new Rational256(3);
            Assert.That(third * new Rational256(3), Is.EqualTo(Rational256.One));
            Assert.That(new Rational256(1, 3) + new Rational256(1, 6), Is.EqualTo(new Rational256(1, 2)));
            Assert.That(new Rational256(1, 3) < new Rational256(1, 2), Is.True);
            Assert.That(Rational256.IsPositiveInfinity(Rational256.MaxValue * new Rational256(2)), Is.True);

            // Pi with 127-bit components is accurate to roughly 76 digits
            Assert.That(Rational256.Pi.ToString("F70", CultureInfo.InvariantCulture), Is.EqualTo("3.1415926535897932384626433832795028841971693993751058209749445923078164"));
            Assert.That(Math.Abs((double)Rational256.Pi - Math.PI), Is.LessThan(1e-15));
        }

        [Test]
        public void Test_Rational256_LargeProducts_AreApproximated()
        {
            var big = new Rational256(Int128.MaxValue, Int128.MaxValue - 1);
            var squared = big * big;

            Assert.That(Rational256.IsFinite(squared), Is.True);
            Assert.That((double)squared, Is.EqualTo(1.0).Within(1e-15));
        }

        [Test]
        public void Test_GenericMath_UsableAsFloatingPoint()
        {
            Assert.That(Sum<Rational32>([new Rational32(1, 2), new Rational32(1, 3), new Rational32(1, 6)]), Is.EqualTo(Rational32.One));
            Assert.That(Sum<Rational128>([(Rational128)0.1m, (Rational128)0.2m]), Is.EqualTo((Rational128)0.3m));
        }

        private static T CreateChecked<T, TFrom>(TFrom value)
            where T : INumberBase<T>
            where TFrom : INumberBase<TFrom>
        {
            return T.CreateChecked(value);
        }

        private static T Max<T>(T x, T y)
            where T : INumber<T>
        {
            return T.Max(x, y);
        }

        private static int Sign<T>(T value)
            where T : INumber<T>
        {
            return T.Sign(value);
        }

        private static T Sum<T>(T[] values)
            where T : IFloatingPoint<T>
        {
            var sum = T.Zero;
            foreach (var value in values)
            {
                sum += value;
            }

            return sum;
        }

        private static void AssertIsBestApproximation(double value, BigInteger numerator, BigInteger denominator, int exponent, int max)
        {
            // Compare the significands: value / 2^exponent against numerator / denominator
            var target = ToExactFraction(value, out var targetDenominator);
            if (exponent >= 0)
            {
                targetDenominator <<= exponent;
            }
            else
            {
                target <<= -exponent;
            }

            var error = BigInteger.Abs(target * denominator - numerator * targetDenominator) * 1;

            for (var d = 1; d <= max; d++)
            {
                // closest numerator for this denominator
                var n = BigInteger.Divide(target * d + (target.Sign >= 0 ? targetDenominator / 2 : -targetDenominator / 2), targetDenominator);
                for (var candidate = n - 1; candidate <= n + 1; candidate++)
                {
                    if (BigInteger.Abs(candidate) > max)
                    {
                        continue;
                    }

                    var candidateError = BigInteger.Abs(target * d - candidate * targetDenominator);

                    // compare error / d against error / denominator
                    Assert.That(candidateError * denominator, Is.GreaterThanOrEqualTo(error * d), $"{candidate}/{d} is closer to {value} than {numerator}/{denominator}");
                }
            }
        }

        private static BigInteger ToExactFraction(double value, out BigInteger denominator)
        {
            var bits = BitConverter.DoubleToInt64Bits(value);
            var exponent = (int)((bits >> 52) & 0x7FF) - 1075;
            var mantissa = new BigInteger((bits & 0xFFFFFFFFFFFFFL) | (1L << 52));
            denominator = BigInteger.One << -exponent;
            return bits < 0 ? -mantissa : mantissa;
        }
    }
}
