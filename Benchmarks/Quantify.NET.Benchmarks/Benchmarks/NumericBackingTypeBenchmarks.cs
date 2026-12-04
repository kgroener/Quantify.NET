using System;
using System.Numerics;
using BenchmarkDotNet.Attributes;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Benchmarks.Benchmarks
{
    /// <summary>
    /// The same quantity operations backed by different numeric types, showing the cost of extra precision.
    /// </summary>
    [MemoryDiagnoser]
    [GenericTypeArguments(typeof(double))]
    [GenericTypeArguments(typeof(float))]
    [GenericTypeArguments(typeof(Rational64))]
    [GenericTypeArguments(typeof(Rational128))]
    public class NumericBackingTypeBenchmarks<TValue>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        private const int COUNT = 256;

        private readonly Length<TValue>[] _left = new Length<TValue>[COUNT];
        private readonly Length<TValue>[] _rightSameUnit = new Length<TValue>[COUNT];
        private readonly Length<TValue>[] _rightMixedUnit = new Length<TValue>[COUNT];

        [GlobalSetup]
        public void Setup()
        {
            var random = new Random(42);
            for (var i = 0; i < COUNT; i++)
            {
                var left = TValue.CreateSaturating(Math.Round(random.NextDouble() * 1000, 3));
                var right = TValue.CreateSaturating(Math.Round(random.NextDouble() * 1000, 3) + 1);
                _left[i] = Length<TValue>.Of(left, LengthUnit.Meter);
                _rightSameUnit[i] = Length<TValue>.Of(right, LengthUnit.Meter);
                _rightMixedUnit[i] = Length<TValue>.Of(right, LengthUnit.Foot);
            }
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public Length<TValue> Add_SameUnit()
        {
            var result = default(Length<TValue>);
            for (var i = 0; i < COUNT; i++)
            {
                result = _left[i] + _rightSameUnit[i];
            }

            return result;
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public Length<TValue> Add_MixedUnit()
        {
            var result = default(Length<TValue>);
            for (var i = 0; i < COUNT; i++)
            {
                result = _left[i] + _rightMixedUnit[i];
            }

            return result;
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public Length<TValue> ConvertTo()
        {
            var result = default(Length<TValue>);
            for (var i = 0; i < COUNT; i++)
            {
                result = _rightMixedUnit[i].ConvertTo(LengthUnit.Meter);
            }

            return result;
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public Area<TValue> Multiply_ToArea()
        {
            var result = default(Area<TValue>);
            for (var i = 0; i < COUNT; i++)
            {
                result = _left[i] * _rightMixedUnit[i];
            }

            return result;
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public int Compare()
        {
            var count = 0;
            for (var i = 0; i < COUNT; i++)
            {
                if (_left[i] < _rightMixedUnit[i])
                {
                    count++;
                }
            }

            return count;
        }
    }
}
