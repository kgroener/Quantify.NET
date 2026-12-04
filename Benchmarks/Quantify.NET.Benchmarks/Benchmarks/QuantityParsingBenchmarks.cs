using System;
using System.Globalization;
using BenchmarkDotNet.Attributes;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Benchmarks.Benchmarks
{
    /// <summary>
    /// Parsing of full quantity strings (value and unit), per unit kind and culture.
    /// </summary>
    [MemoryDiagnoser]
    [GenericTypeArguments(typeof(Length), typeof(LengthUnit))]
    [GenericTypeArguments(typeof(Mass), typeof(MassUnit))]
    [GenericTypeArguments(typeof(Density), typeof(DensityUnit))]
    [GenericTypeArguments(typeof(Power), typeof(PowerUnit))]
    public class QuantityParsingBenchmarks<TQuantity, TUnit>
        where TQuantity : struct, IQuantity<TQuantity, double, TUnit>
        where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
    {
        private const int COUNT = 256;

        private readonly string[] _inputs = new string[COUNT];
        private readonly string[] _invalidInputs = new string[COUNT];
        private CultureInfo _culture = CultureInfo.InvariantCulture;

        [ParamsSource(nameof(Kinds))]
        public UnitKind Kind { get; set; }

        [Params("", "nl-NL", "de-DE", "fr-FR")]
        public string Culture { get; set; } = "";

        public static UnitKind[] Kinds => BenchmarkUnits.AllKinds;

        [GlobalSetup]
        public void Setup()
        {
            _culture = CultureInfo.GetCultureInfo(Culture);
            var random = new Random(42);
            var units = BenchmarkUnits.GetRandomUnits<TUnit>(random, COUNT, Kind);
            for (var i = 0; i < COUNT; i++)
            {
                var value = Math.Round(random.NextDouble() * 1000, 3);
                _inputs[i] = $"{value.ToString(_culture)} {units[i].Abbreviation}";
                _invalidInputs[i] = $"{value.ToString(_culture)} not-a-unit-{i}";
            }
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public TQuantity Parse()
        {
            var result = default(TQuantity);
            for (var i = 0; i < COUNT; i++)
            {
                result = TQuantity.Parse(_inputs[i], _culture);
            }

            return result;
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public int TryParse()
        {
            var count = 0;
            for (var i = 0; i < COUNT; i++)
            {
                if (TQuantity.TryParse(_inputs[i], _culture, out _))
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>
        /// The failing path of <see cref="TryParse"/>, i.e. recognizable numeric value followed by an
        /// unknown unit abbreviation. Establishes the cost of rejecting bad input, as opposed to the
        /// happy path measured by <see cref="TryParse"/> above.
        /// </summary>
        [Benchmark(OperationsPerInvoke = COUNT)]
        public int TryParse_Invalid()
        {
            var count = 0;
            for (var i = 0; i < COUNT; i++)
            {
                if (!TQuantity.TryParse(_invalidInputs[i], _culture, out _))
                {
                    count++;
                }
            }

            return count;
        }

        /// <summary>
        /// The cost of the exception-throwing path of <see cref="Parse"/> when given invalid input.
        /// </summary>
        [Benchmark(OperationsPerInvoke = COUNT)]
        public int Parse_Invalid()
        {
            var count = 0;
            for (var i = 0; i < COUNT; i++)
            {
                try
                {
                    TQuantity.Parse(_invalidInputs[i], _culture);
                }
                catch (ArgumentException)
                {
                    count++;
                }
            }

            return count;
        }
    }
}
