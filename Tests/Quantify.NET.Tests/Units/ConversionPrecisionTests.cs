using System;
using System.Collections.Generic;
using NUnit.Framework;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Tests.Units
{
    /// <summary>
    /// Verifies that the cached (double-double) conversion path matches the exact rational conversion path.
    /// </summary>
    public class ConversionPrecisionTests
    {
        private static readonly double[] Values =
        [
            0d, 1d, -1d, 0.1d, 1d / 3d, Math.PI, 2.5d, 1234.5678d, -987654.321d, 1e-10d, 6.02214076e23d, 1e-300d, 1e300d,
        ];

        [Test]
        public void Length() => AssertConversionsMatchExact<LengthUnit>();

        [Test]
        public void Mass() => AssertConversionsMatchExact<MassUnit>();

        [Test]
        public void Temperature() => AssertConversionsMatchExact<TemperatureUnit>();

        [Test]
        public void Power() => AssertConversionsMatchExact<PowerUnit>();

        [Test]
        public void Pressure() => AssertConversionsMatchExact<PressureUnit>();

        [Test]
        public void Volume() => AssertConversionsMatchExact<VolumeUnit>();

        [Test]
        public void Energy() => AssertConversionsMatchExact<EnergyUnit>();

        [Test]
        public void Area() => AssertConversionsMatchExact<AreaUnit>();

        [Test]
        public void Density() => AssertConversionsMatchExact<DensityUnit>();

        [Test]
        public void Time() => AssertConversionsMatchExact<TimeUnit>();

        [Test]
        public void OffsetConversionIsCorrectlyRounded()
        {
            // pi hK = 314.15926535897931159979... K = 41.00926535897931159979... degC; nearest double is 41.009265358979313
            var hectoKelvin = TemperatureUnit.Kelvin.GetPrefixedUnit(MetricUnitPrefix.Hecto);
            Assert.That(hectoKelvin.Convert(Math.PI, TemperatureUnit.DegreesCelsius), Is.EqualTo(41.009265358979313));
        }

        [Test]
        public void SameUnitIsIdentity()        {
            foreach (var unit in LengthUnit.RegisteredUnits)
            {
                foreach (var value in Values)
                {
                    Assert.That(unit.Convert(value, unit), Is.EqualTo(value), unit.ToString);
                }
            }
        }

        [Test]
        public void RepeatedConversionsUseConsistentResults()
        {
            var first = LengthUnit.Meter.Convert(Math.PI, LengthUnit.Foot);
            var other = LengthUnit.Meter.Convert(Math.PI, LengthUnit.Inch);
            var second = LengthUnit.Meter.Convert(Math.PI, LengthUnit.Foot);

            Assert.That(second, Is.EqualTo(first));
            Assert.That(other, Is.Not.EqualTo(first));
        }

        [Test]
        public void NonFiniteValuesArePreserved()
        {
            Assert.That(LengthUnit.Meter.Convert(double.PositiveInfinity, LengthUnit.Foot), Is.EqualTo(double.PositiveInfinity));
            Assert.That(LengthUnit.Meter.Convert(double.NegativeInfinity, LengthUnit.Foot), Is.EqualTo(double.NegativeInfinity));
            Assert.That(LengthUnit.Meter.Convert(double.NaN, LengthUnit.Foot), Is.NaN);
            Assert.That(TemperatureUnit.DegreesCelsius.Convert(double.PositiveInfinity, TemperatureUnit.DegreesFahrenheit), Is.EqualTo(double.PositiveInfinity));
        }

        private static void AssertConversionsMatchExact<TUnit>()
            where TUnit : Unit<TUnit>, IUnitMetadata<TUnit>, ICompositeUnit<None, TUnit>
        {
            var failures = new List<string>();
            foreach (var from in TUnit.RegisteredUnits)
            {
                foreach (var to in TUnit.RegisteredUnits)
                {
                    // Non-linear (e.g. logarithmic) conversions always use the exact path
                    if (!from.IsLinearConversion(to))
                    {
                        continue;
                    }

                    foreach (var value in Values)
                    {
                        double exact;
                        try
                        {
                            exact = from.ConvertExact(value, to);
                        }
                        catch (Exception)
                        {
                            continue;
                        }

                        var fast = from.Convert(value, to);
                        if (!IsWithinFewUlps(fast, exact))
                        {
                            failures.Add($"{value} {from} -> {to}: fast={fast:R}, exact={exact:R}");
                        }
                    }
                }
            }

            Assert.That(failures, Is.Empty, string.Join(Environment.NewLine, failures));
        }

        private static bool IsWithinFewUlps(double actual, double expected)
        {
            if (actual.Equals(expected))
            {
                return true;
            }

            if (!double.IsFinite(actual) || !double.IsFinite(expected))
            {
                return false;
            }

            // Results that are tiny relative to the inputs (e.g. offset cancellation) are compared on an absolute scale
            if (Math.Abs(expected) < 1e-9 && Math.Abs(actual - expected) < 1e-12)
            {
                return true;
            }

            // The rational reference itself has limited precision (e.g. it can be 2 ULP off for offset conversions), so allow a few ULP
            var ulp = Math.Max(double.BitIncrement(Math.Abs(expected)) - Math.Abs(expected), double.Epsilon);
            return Math.Abs(actual - expected) <= 4 * ulp;
        }
    }
}
