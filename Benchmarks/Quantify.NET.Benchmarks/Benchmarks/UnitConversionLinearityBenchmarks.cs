using System;
using BenchmarkDotNet.Attributes;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base.Composition;

namespace Quantify.NET.Benchmarks.Benchmarks
{
    /// <summary>
    /// Compares conversion cost between two units of the same quantity that share a linear conversion
    /// factor (<see cref="PowerUnit.Watt"/> -&gt; kilowatt) versus a non-linear, logarithmic conversion
    /// (<see cref="PowerUnit.Watt"/> -&gt; <see cref="PowerUnit.DecibelMilliwatt"/>). Linear conversions are
    /// expected to be cheaper, since they only need a cached multiply/divide, while non-linear conversions
    /// evaluate a delegate (e.g. involving <c>Log10</c>/<c>Pow</c>).
    /// </summary>
    [MemoryDiagnoser]
    public class UnitConversionLinearityBenchmarks
    {
        private const int COUNT = 256;

        private static readonly PowerUnit Kilowatt = PowerUnit.Watt.GetPrefixedUnit(MetricUnitPrefix.Kilo);

        private readonly Power[] _watts = new Power[COUNT];

        [GlobalSetup]
        public void Setup()
        {
            var random = new Random(42);
            for (var i = 0; i < COUNT; i++)
            {
                _watts[i] = Power.Of(random.NextDouble() * 1000, PowerUnit.Watt);
            }
        }

        [Benchmark(Baseline = true, OperationsPerInvoke = COUNT)]
        public Power ConvertTo_Linear()
        {
            var result = default(Power);
            for (var i = 0; i < COUNT; i++)
            {
                result = _watts[i].ConvertTo(Kilowatt);
            }

            return result;
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public Power ConvertTo_NonLinear()
        {
            var result = default(Power);
            for (var i = 0; i < COUNT; i++)
            {
                result = _watts[i].ConvertTo(PowerUnit.DecibelMilliwatt);
            }

            return result;
        }
    }
}
