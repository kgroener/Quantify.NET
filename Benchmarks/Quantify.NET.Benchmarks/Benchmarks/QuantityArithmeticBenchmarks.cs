using System;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Benchmarks.Benchmarks
{
    /// <summary>
    /// Arithmetic on quantities compared against raw <see cref="double"/> arithmetic (baseline).
    /// </summary>
    [Config(typeof(ReliableConfig))]
    [MemoryDiagnoser]
    [GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
    [CategoriesColumn]
    public class QuantityArithmeticBenchmarks
    {
        private const int COUNT = 256;

        private readonly double[] _leftValues = new double[COUNT];
        private readonly double[] _rightValues = new double[COUNT];
        private readonly Length[] _leftMeters = new Length[COUNT];
        private readonly Length[] _rightMeters = new Length[COUNT];
        private readonly Length[] _rightFeet = new Length[COUNT];
        private readonly Mass[] _masses = new Mass[COUNT];
        private readonly Volume[] _volumes = new Volume[COUNT];

        [GlobalSetup]
        public void Setup()
        {
            var random = new Random(42);
            for (var i = 0; i < COUNT; i++)
            {
                _leftValues[i] = random.NextDouble() * 1000;
                _rightValues[i] = random.NextDouble() * 1000 + 1;
                _leftMeters[i] = Length.Of(_leftValues[i], LengthUnit.Meter);
                _rightMeters[i] = Length.Of(_rightValues[i], LengthUnit.Meter);
                _rightFeet[i] = Length.Of(_rightValues[i], LengthUnit.Foot);
                _masses[i] = Mass.Of(_leftValues[i], MassUnit.Kilo.Gram);
                _volumes[i] = Volume.Of(_rightValues[i], VolumeUnit.Liter);
            }
        }

        [BenchmarkCategory("Add"), Benchmark(Baseline = true, OperationsPerInvoke = COUNT)]
        public double Add_Double()
        {
            var result = 0.0;
            for (var i = 0; i < COUNT; i++)
            {
                result = _leftValues[i] + _rightValues[i];
            }

            return result;
        }

        [BenchmarkCategory("Add"), Benchmark(OperationsPerInvoke = COUNT)]
        public Length Add_SameUnit()
        {
            var result = default(Length);
            for (var i = 0; i < COUNT; i++)
            {
                result = _leftMeters[i] + _rightMeters[i];
            }

            return result;
        }

        [BenchmarkCategory("Add"), Benchmark(OperationsPerInvoke = COUNT)]
        public Length Add_MixedUnit()
        {
            var result = default(Length);
            for (var i = 0; i < COUNT; i++)
            {
                result = _leftMeters[i] + _rightFeet[i];
            }

            return result;
        }

        [BenchmarkCategory("Subtract"), Benchmark(Baseline = true, OperationsPerInvoke = COUNT)]
        public double Subtract_Double()
        {
            var result = 0.0;
            for (var i = 0; i < COUNT; i++)
            {
                result = _leftValues[i] - _rightValues[i];
            }

            return result;
        }

        [BenchmarkCategory("Subtract"), Benchmark(OperationsPerInvoke = COUNT)]
        public Length Subtract_MixedUnit()
        {
            var result = default(Length);
            for (var i = 0; i < COUNT; i++)
            {
                result = _leftMeters[i] - _rightFeet[i];
            }

            return result;
        }

        [BenchmarkCategory("Scalar"), Benchmark(Baseline = true, OperationsPerInvoke = COUNT)]
        public double MultiplyScalar_Double()
        {
            var result = 0.0;
            for (var i = 0; i < COUNT; i++)
            {
                result = _leftValues[i] * _rightValues[i];
            }

            return result;
        }

        [BenchmarkCategory("Scalar"), Benchmark(OperationsPerInvoke = COUNT)]
        public Length MultiplyScalar()
        {
            var result = default(Length);
            for (var i = 0; i < COUNT; i++)
            {
                result = _leftMeters[i] * _rightValues[i];
            }

            return result;
        }

        [BenchmarkCategory("NewQuantity"), Benchmark(Baseline = true, OperationsPerInvoke = COUNT)]
        public double Divide_Double()
        {
            var result = 0.0;
            for (var i = 0; i < COUNT; i++)
            {
                result = _leftValues[i] / _rightValues[i];
            }

            return result;
        }

        [BenchmarkCategory("NewQuantity"), Benchmark(OperationsPerInvoke = COUNT)]
        public Area LengthTimesLength()
        {
            var result = default(Area);
            for (var i = 0; i < COUNT; i++)
            {
                result = _leftMeters[i] * _rightFeet[i];
            }

            return result;
        }

        [BenchmarkCategory("NewQuantity"), Benchmark(OperationsPerInvoke = COUNT)]
        public Density MassDividedByVolume()
        {
            var result = default(Density);
            for (var i = 0; i < COUNT; i++)
            {
                result = _masses[i] / _volumes[i];
            }

            return result;
        }
    }
}
