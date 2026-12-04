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
    /// Formatting of quantities with the documented format specifiers, per unit kind.
    /// </summary>
    [Config(typeof(ReliableConfig))]
    [MemoryDiagnoser]
    [GenericTypeArguments(typeof(Length), typeof(LengthUnit))]
    [GenericTypeArguments(typeof(Density), typeof(DensityUnit))]
    [GenericTypeArguments(typeof(Power), typeof(PowerUnit))]
    public class QuantityFormattingBenchmarks<TQuantity, TUnit>
        where TQuantity : struct, IQuantity<TQuantity, double, TUnit>
        where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
    {
        private const int COUNT = 256;

        private readonly TQuantity[] _quantities = new TQuantity[COUNT];

        [ParamsSource(nameof(Kinds))]
        public UnitKind Kind { get; set; }

        [Params(null, "F1", "{V:F1} {U}", "{V} {U:n}", "F1|af", "|f")]
        public string? Format { get; set; }

        public static UnitKind[] Kinds => BenchmarkUnits.AllKinds;

        [GlobalSetup]
        public void Setup()
        {
            var random = new Random(42);
            var units = BenchmarkUnits.GetRandomUnits<TUnit>(random, COUNT, Kind);
            for (var i = 0; i < COUNT; i++)
            {
                _quantities[i] = TQuantity.Of(random.NextDouble() * 1000, units[i]);
            }
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public int ToStringFormatted()
        {
            var length = 0;
            for (var i = 0; i < COUNT; i++)
            {
                length += _quantities[i].ToString(Format, CultureInfo.InvariantCulture).Length;
            }

            return length;
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public int Interpolated()
        {
            var length = 0;
            for (var i = 0; i < COUNT; i++)
            {
                length += string.Create(CultureInfo.InvariantCulture, $"{_quantities[i]}").Length;
            }

            return length;
        }

        /// <summary>
        /// The zero-allocation <see cref="ISpanFormattable.TryFormat"/> path, formatting directly into a
        /// stack-allocated buffer instead of allocating a <see cref="string"/> as <see cref="ToStringFormatted"/>
        /// and <see cref="Interpolated"/> do. Establishes a baseline for future formatting optimizations.
        /// </summary>
        [Benchmark(OperationsPerInvoke = COUNT)]
        public int TryFormat_Span()
        {
            Span<char> buffer = stackalloc char[64];
            var length = 0;
            for (var i = 0; i < COUNT; i++)
            {
                _quantities[i].TryFormat(buffer, out var written, Format, CultureInfo.InvariantCulture);
                length += written;
            }

            return length;
        }
    }
}
