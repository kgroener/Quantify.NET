using System;
using System.Collections.Generic;
using BenchmarkDotNet.Attributes;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Benchmarks.Benchmarks
{
    /// <summary>
    /// Comparison of quantities with equal and differing units, compared against raw <see cref="double"/> comparison (baseline).
    /// </summary>
    [MemoryDiagnoser]
    public class QuantityComparisonBenchmarks
    {
        private const int COUNT = 256;

        private readonly double[] _leftValues = new double[COUNT];
        private readonly double[] _rightValues = new double[COUNT];
        private readonly Length[] _left = new Length[COUNT];
        private readonly Length[] _right = new Length[COUNT];
        private Length[] _sortSource = [];
        private Length[] _sortBuffer = [];

        [Params(false, true)]
        public bool MixedUnits { get; set; }

        [GlobalSetup]
        public void Setup()
        {
            var random = new Random(42);
            var rightUnit = MixedUnits ? LengthUnit.Foot : LengthUnit.Meter;
            for (var i = 0; i < COUNT; i++)
            {
                _leftValues[i] = random.NextDouble() * 1000;
                _rightValues[i] = random.NextDouble() * 1000;
                _left[i] = Length.Of(_leftValues[i], LengthUnit.Meter);
                _right[i] = Length.Of(_rightValues[i], rightUnit);
            }

            _sortSource = [.. _left, .. _right];
            _sortBuffer = new Length[_sortSource.Length];
        }

        [Benchmark(Baseline = true, OperationsPerInvoke = COUNT)]
        public int LessThan_Double()
        {
            var count = 0;
            for (var i = 0; i < COUNT; i++)
            {
                if (_leftValues[i] < _rightValues[i])
                {
                    count++;
                }
            }

            return count;
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public int LessThan()
        {
            var count = 0;
            for (var i = 0; i < COUNT; i++)
            {
                if (_left[i] < _right[i])
                {
                    count++;
                }
            }

            return count;
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public int Equality()
        {
            var count = 0;
            for (var i = 0; i < COUNT; i++)
            {
                if (_left[i] == _right[i])
                {
                    count++;
                }
            }

            return count;
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public int CompareTo()
        {
            var sum = 0;
            for (var i = 0; i < COUNT; i++)
            {
                sum += _left[i].CompareTo(_right[i]);
            }

            return sum;
        }

        [Benchmark]
        public Length[] Sort()
        {
            Array.Copy(_sortSource, _sortBuffer, _sortSource.Length);
            Array.Sort(_sortBuffer, Comparer<Length>.Default);
            return _sortBuffer;
        }
    }
}
