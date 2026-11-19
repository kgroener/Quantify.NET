using System.Numerics;
using NUnit.Framework;
using Quantify.NET.Extensions;
using Quantify.NET.Numerics;

namespace Quantify.NET.Tests.Extensions
{
    [TestFixture(typeof(Rational16))]
    [TestFixture(typeof(Rational32))]
    [TestFixture(typeof(Rational64))]
    [TestFixture(typeof(Rational128))]
    [TestFixture(typeof(Rational256))]
    public class IFloatingPointExtensionsRationalTests<T>
        where T : IFloatingPoint<T>, IRationalValue
    {
        private static T Fraction(int numerator, int denominator) => (T)T.Create(numerator, denominator);

        [Test]
        public void Test_IsEqualWithinTolerance_SameValue_ReturnsTrue()
        {
            var a = Fraction(1, 3);
            var b = Fraction(1, 3);

            Assert.That(a.IsEqualWithinTolerance(b), Is.True);
        }

        [Test]
        public void Test_IsEqualWithinTolerance_Zero_ReturnsTrue()
        {
            Assert.That(T.Zero.IsEqualWithinTolerance(T.Zero), Is.True);
        }

        [Test]
        public void Test_IsEqualWithinTolerance_EquivalentComputation_ReturnsTrue()
        {
            var a = Fraction(1, 3) * T.CreateChecked(3);

            Assert.That(a.IsEqualWithinTolerance(T.One), Is.True);
        }

        [TestCase(3, 2, 4, 3)]
        [TestCase(5, 4, 5, 3)]
        [TestCase(1, 1, 5, 4)]
        [TestCase(1, 1, 2, 1)]
        [TestCase(7, 5, 8, 5)]
        [TestCase(-3, 2, -4, 3)]
        [TestCase(-5, 4, -5, 3)]
        [TestCase(100, 3, 101, 3)]
        public void Test_IsEqualWithinTolerance_DifferentValues_ReturnsFalse(int an, int ad, int bn, int bd)
        {
            var a = Fraction(an, ad);
            var b = Fraction(bn, bd);

            using var _ = Assert.EnterMultipleScope();
            Assert.That(a.IsEqualWithinTolerance(b), Is.False, $"{a} should not equal {b}");
            Assert.That(b.IsEqualWithinTolerance(a), Is.False, $"{b} should not equal {a}");
        }

        [Test]
        public void Test_IsEqualWithinTolerance_OppositeSigns_ReturnsFalse()
        {
            var a = Fraction(1, 3);

            Assert.That(a.IsEqualWithinTolerance(-a), Is.False);
        }

        [Test]
        public void Test_IsEqualWithinTolerance_WithinAbsoluteTolerance_ReturnsTrue()
        {
            var a = Fraction(1, 1);
            var b = Fraction(3, 2);

            Assert.That(a.IsEqualWithinTolerance(b, Fraction(1, 1)), Is.True);
        }

        [Test]
        public void Test_IsEqualWithinTolerance_OutsideAbsoluteTolerance_ReturnsFalse()
        {
            var a = Fraction(4, 3);
            var b = Fraction(3, 2);

            Assert.That(a.IsEqualWithinTolerance(b, Fraction(1, 10)), Is.False);
        }

        [Test]
        public void Test_IsEqualWithinTolerance_NaN_ReturnsFalse()
        {
            var nan = T.Zero / T.Zero;

            using var _ = Assert.EnterMultipleScope();
            Assert.That(nan.IsEqualWithinTolerance(nan), Is.False);
            Assert.That(nan.IsEqualWithinTolerance(T.One), Is.False);
        }

        [Test]
        public void Test_IsEqualWithinTolerance_Infinity_ReturnsFalse()
        {
            var infinity = T.One / T.Zero;

            using var _ = Assert.EnterMultipleScope();
            Assert.That(infinity.IsEqualWithinTolerance(infinity), Is.False);
            Assert.That(infinity.IsEqualWithinTolerance(T.One), Is.False);
        }
    }

    public class IFloatingPointExtensionsRational16Tests
    {
        [TestCase(3840, true)] // One step below 3968
        [TestCase(3328, true)] // Five steps below 3968
        [TestCase(3200, false)] // Six steps below 3968
        public void Test_IsEqualWithinTolerance_MaximumExponent_UsesExtendedSignificandSpacing(int value, bool expected)
        {
            var a = (Rational16)Rational16.Create(value, 1);
            var b = Rational16.MaxValue;

            using var _ = Assert.EnterMultipleScope();
            Assert.That(a.IsEqualWithinTolerance(b), Is.EqualTo(expected));
            Assert.That(b.IsEqualWithinTolerance(a), Is.EqualTo(expected));
        }
    }
}
