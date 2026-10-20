using System;
using System.Globalization;
using System.Numerics;
using BenchmarkDotNet.Attributes;
using Quantify.NET.Numerics;

namespace Quantify.NET.Benchmarks.Benchmarks
{
    [MemoryDiagnoser]
    //[GenericTypeArguments(typeof(Half))]
    //[GenericTypeArguments(typeof(float))]
    //[GenericTypeArguments(typeof(double))]
    //[GenericTypeArguments(typeof(decimal))]
    [GenericTypeArguments(typeof(Rational16))]
    [GenericTypeArguments(typeof(Rational32))]
    [GenericTypeArguments(typeof(Rational64))]
    [GenericTypeArguments(typeof(Rational128))]
    [GenericTypeArguments(typeof(Rational256))]
    public class NumericTypeBenchmarks<T>
        where T : IFloatingPoint<T>, IMinMaxValue<T>
    {
        private const int COUNT = 256;

        private readonly T[] _left = new T[COUNT];
        private readonly T[] _right = new T[COUNT];
        private readonly double[] _doubles = new double[COUNT];

        [GlobalSetup]
        public void Setup()
        {
            var random = new Random(42);
            for (var i = 0; i < COUNT; i++)
            {
                var max = double.CreateTruncating(T.MaxValue);
                if (double.IsInfinity(max))
                {
                    max = double.MaxValue;
                }

                // Generate random doubles in the range [0, max/2] to avoid overflow in operations
                _doubles[i] = (random.NextDouble() / 2) * max;
                _left[i] = T.CreateSaturating(_doubles[i]);
                _right[i] = T.CreateSaturating(random.NextDouble() * 2);
            }
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public T Add()
        {
            var sum = T.Zero;
            for (var i = 0; i < COUNT; i++)
            {
                sum = _left[i] + _right[i];
            }

            return sum;
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public T Multiply()
        {
            var result = T.Zero;
            for (var i = 0; i < COUNT; i++)
            {
                result = _left[i] * _right[i];
            }

            return result;
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public T Divide()
        {
            var result = T.Zero;
            for (var i = 0; i < COUNT; i++)
            {
                result = _left[i] / _right[i];
            }

            return result;
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public int Compare()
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
        public T FromDouble()
        {
            var result = T.Zero;
            for (var i = 0; i < COUNT; i++)
            {
                result = T.CreateSaturating(_doubles[i]);
            }

            return result;
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public double ToDouble()
        {
            var result = 0.0;
            for (var i = 0; i < COUNT; i++)
            {
                result += double.CreateSaturating(_left[i]);
            }

            return result;
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public int Format()
        {
            var length = 0;
            for (var i = 0; i < COUNT; i++)
            {
                length += _left[i].ToString("G15", CultureInfo.InvariantCulture).Length;
            }

            return length;
        }
    }
}
