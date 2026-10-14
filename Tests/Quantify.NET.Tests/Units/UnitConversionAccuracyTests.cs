using NUnit.Framework;
using Quantify.NET.Quantities.Units;
using System;

namespace Quantify.NET.Tests.Units
{
    public class UnitConversionAccuracyTests
    {
        // Maximum accepted error in ULPs for non-prefix conversions (two roundings: factor and operation). Prefix-only conversions are tested to 0.5 ULP separately.
        private const double MaxUlps = 1.0;

        private static readonly double[] Values = [1.0, 3.0, 7.0, 0.1, 123.456, 1e-7, 9.87654321e8];

        public static (LengthUnit From, LengthUnit To)[] LengthCases { get; } =
        [
            (LengthUnit.Meter, LengthUnit.Foot),
            (LengthUnit.Foot, LengthUnit.Meter),
            (LengthUnit.Foot, LengthUnit.Inch),
            (LengthUnit.Mile, LengthUnit.Yard),
            (LengthUnit.Inch, LengthUnit.Kilo.Meter),
            (LengthUnit.Angstrom, LengthUnit.Meter),
        ];

        // (from, to, exponent): the exact ratio from/to is 10^exponent
        public static (LengthUnit From, LengthUnit To, int Exponent)[] LengthPrefixCases { get; } =
        [
            (LengthUnit.Kilo.Meter, LengthUnit.Milli.Meter, 6),
            (LengthUnit.Milli.Meter, LengthUnit.Kilo.Meter, -6),
            (LengthUnit.Micro.Meter, LengthUnit.Nano.Meter, 3),
            (LengthUnit.Nano.Meter, LengthUnit.Micro.Meter, -3),
            (LengthUnit.Kilo.Meter, LengthUnit.Meter, 3),
            (LengthUnit.Meter, LengthUnit.Milli.Meter, 3),
        ];

        public static (MassUnit From, MassUnit To, int Exponent)[] MassPrefixCases { get; } =
        [
            (MassUnit.Gram, MassUnit.Milli.Gram, 3),
            (MassUnit.Milli.Gram, MassUnit.Gram, -3),
            (MassUnit.Ton, MassUnit.Gram, 6),
            (MassUnit.Gram, MassUnit.Kilo.Gram, -3),
            (MassUnit.Kilo.Gram, MassUnit.Gram, 3),
        ];

        public static (MassUnit From, MassUnit To)[] MassCases { get; } =
        [
            (MassUnit.Kilo.Gram, MassUnit.Pound),
            (MassUnit.Pound, MassUnit.Kilo.Gram),
            (MassUnit.Pound, MassUnit.Ounce),
        ];

        [TestCaseSource(nameof(LengthPrefixCases))]
        public void LengthPrefixConversion_IsCorrectlyRounded((LengthUnit From, LengthUnit To, int Exponent) testCase)
        {
            AssertPrefixAccurate(testCase.From, testCase.To, testCase.Exponent, (value) => testCase.From.Convert(value, testCase.To));
        }

        [TestCaseSource(nameof(MassPrefixCases))]
        public void MassPrefixConversion_IsCorrectlyRounded((MassUnit From, MassUnit To, int Exponent) testCase)
        {
            AssertPrefixAccurate(testCase.From, testCase.To, testCase.Exponent, (value) => testCase.From.Convert(value, testCase.To));
        }

        private static void AssertPrefixAccurate<TUnit>(TUnit from, TUnit to, int exponent, Func<double, double> convert)
        {
            var power = double.Parse($"1E{Math.Abs(exponent)}", System.Globalization.CultureInfo.InvariantCulture);
            var (fromFactor, toFactor) = exponent >= 0 ? (power, 1.0) : (1.0, power);
            foreach (var value in Values)
            {
                var actual = convert(value);
                var error = ConversionAccuracy.ErrorInUlps(actual, value, fromFactor, toFactor);
                Assert.That(error, Is.LessThanOrEqualTo(0.5), $"{value} {from} -> {to} = {actual:R}");
            }
        }

        [TestCaseSource(nameof(LengthCases))]
        public void LengthConversion_IsAccurate((LengthUnit From, LengthUnit To) testCase)
        {
            AssertAccurate(testCase.From, testCase.To, testCase.From.FactorToBase, testCase.To.FactorToBase,
                (value) => testCase.From.Convert(value, testCase.To));
        }

        [TestCaseSource(nameof(MassCases))]
        public void MassConversion_IsAccurate((MassUnit From, MassUnit To) testCase)
        {
            AssertAccurate(testCase.From, testCase.To, testCase.From.FactorToBase, testCase.To.FactorToBase,
                (value) => testCase.From.Convert(value, testCase.To));
        }

        [TestCaseSource(nameof(LengthCases))]
        public void LengthConversion_RoundTrip_IsClose((LengthUnit From, LengthUnit To) testCase)
        {
            foreach (var value in Values)
            {
                var back = testCase.To.Convert(testCase.From.Convert(value, testCase.To), testCase.From);
                var error = Math.Abs(back - value) / ConversionAccuracy.Ulp(value);
                TestContext.Out.WriteLine($"{value}: {testCase.From} -> {testCase.To} -> back: {error:F2} ULP");
                Assert.That(error, Is.LessThanOrEqualTo(2 * MaxUlps), $"Round trip of {value} {testCase.From} via {testCase.To}");
            }
        }

        private static void AssertAccurate<TUnit>(TUnit from, TUnit to, double fromFactor, double toFactor, Func<double, double> convert)
        {
            foreach (var value in Values)
            {
                var actual = convert(value);
                var error = ConversionAccuracy.ErrorInUlps(actual, value, fromFactor, toFactor);
                TestContext.Out.WriteLine($"{value} {from} -> {to}: {actual:R} ({error:F2} ULP)");
                Assert.That(error, Is.LessThanOrEqualTo(MaxUlps), $"{value} {from} -> {to} = {actual:R}");
            }
        }
    }
}
