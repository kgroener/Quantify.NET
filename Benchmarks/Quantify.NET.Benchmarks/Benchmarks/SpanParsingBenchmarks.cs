using System;
using System.Globalization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Benchmarks.Benchmarks
{
    /// <summary>
    /// Compares the string and span parsing APIs on a common declared unit. The span overloads should
    /// preserve throughput while avoiding the temporary string allocations that were previously required.
    /// </summary>
    [Config(typeof(ReliableConfig))]
    [MemoryDiagnoser]
    [GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
    [CategoriesColumn]
    public class SpanParsingBenchmarks
    {
        private const int COUNT = 256;

        private readonly string[] _quantityInputs = new string[COUNT];
        private readonly string[] _unitInputs = new string[COUNT];

        [GlobalSetup]
        public void Setup()
        {
            for (var i = 0; i < COUNT; i++)
            {
                _quantityInputs[i] = $"{i + 0.125} m";
                _unitInputs[i] = "m";
            }
        }

        [BenchmarkCategory("QuantityParse"), Benchmark(Baseline = true, OperationsPerInvoke = COUNT)]
        public Length Quantity_Parse_String()
        {
            var result = default(Length);
            for (var i = 0; i < COUNT; i++)
            {
                result = Length.Parse(_quantityInputs[i], CultureInfo.InvariantCulture);
            }

            return result;
        }

        [BenchmarkCategory("QuantityParse"), Benchmark(OperationsPerInvoke = COUNT)]
        public Length Quantity_Parse_Span()
        {
            var result = default(Length);
            for (var i = 0; i < COUNT; i++)
            {
                result = Length.Parse(_quantityInputs[i].AsSpan(), CultureInfo.InvariantCulture);
            }

            return result;
        }

        [BenchmarkCategory("QuantityTryParse"), Benchmark(Baseline = true, OperationsPerInvoke = COUNT)]
        public int Quantity_TryParse_String()
        {
            var count = 0;
            for (var i = 0; i < COUNT; i++)
            {
                if (Length.TryParse(_quantityInputs[i], CultureInfo.InvariantCulture, out _))
                {
                    count++;
                }
            }

            return count;
        }

        [BenchmarkCategory("QuantityTryParse"), Benchmark(OperationsPerInvoke = COUNT)]
        public int Quantity_TryParse_Span()
        {
            var count = 0;
            for (var i = 0; i < COUNT; i++)
            {
                if (Length.TryParse(_quantityInputs[i].AsSpan(), CultureInfo.InvariantCulture, out _))
                {
                    count++;
                }
            }

            return count;
        }

        [BenchmarkCategory("UnitParse"), Benchmark(Baseline = true, OperationsPerInvoke = COUNT)]
        public LengthUnit Unit_Parse_String()
        {
            var result = LengthUnit.Meter;
            for (var i = 0; i < COUNT; i++)
            {
                result = LengthUnit.Parse(_unitInputs[i], CultureInfo.InvariantCulture);
            }

            return result;
        }

        [BenchmarkCategory("UnitParse"), Benchmark(OperationsPerInvoke = COUNT)]
        public LengthUnit Unit_Parse_Span()
        {
            var result = LengthUnit.Meter;
            for (var i = 0; i < COUNT; i++)
            {
                result = LengthUnit.Parse(_unitInputs[i].AsSpan(), CultureInfo.InvariantCulture);
            }

            return result;
        }

        [BenchmarkCategory("UnitTryParse"), Benchmark(Baseline = true, OperationsPerInvoke = COUNT)]
        public int Unit_TryParse_String()
        {
            var count = 0;
            for (var i = 0; i < COUNT; i++)
            {
                if (LengthUnit.TryParse(_unitInputs[i], CultureInfo.InvariantCulture, out _))
                {
                    count++;
                }
            }

            return count;
        }

        [BenchmarkCategory("UnitTryParse"), Benchmark(OperationsPerInvoke = COUNT)]
        public int Unit_TryParse_Span()
        {
            var count = 0;
            for (var i = 0; i < COUNT; i++)
            {
                if (LengthUnit.TryParse(_unitInputs[i].AsSpan(), CultureInfo.InvariantCulture, out _))
                {
                    count++;
                }
            }

            return count;
        }
    }
}
