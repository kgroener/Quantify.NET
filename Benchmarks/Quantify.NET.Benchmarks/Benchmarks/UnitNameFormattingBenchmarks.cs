using System;
using System.Globalization;
using BenchmarkDotNet.Attributes;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Benchmarks.Benchmarks
{
    /// <summary>
    /// Formatting of full (localized) unit names with the <c>n</c> format, per unit kind and culture.
    /// The invariant culture returns the stored English name, other cultures build the name from
    /// <see cref="Quantities.Units.Base.Contracts.IUnit.NameParts"/> using their built-in resources.
    /// </summary>
    [Config(typeof(ReliableConfig))]
    [MemoryDiagnoser]
    public class UnitNameFormattingBenchmarks
    {
        private const int COUNT = 256;

        private readonly Power[] _quantities = new Power[COUNT];
        private readonly PowerUnit[] _units = new PowerUnit[COUNT];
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
            var units = BenchmarkUnits.GetRandomUnits<PowerUnit>(random, COUNT, Kind);
            for (var i = 0; i < COUNT; i++)
            {
                _units[i] = units[i];
                _quantities[i] = Power.Of(random.NextDouble() * 1000, units[i]);
            }
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public int Unit_ToString_Name()
        {
            var length = 0;
            for (var i = 0; i < COUNT; i++)
            {
                length += _units[i].ToString("n", _culture).Length;
            }

            return length;
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public int Quantity_ToString_Name()
        {
            var length = 0;
            for (var i = 0; i < COUNT; i++)
            {
                length += _quantities[i].ToString("|n", _culture).Length;
            }

            return length;
        }
    }
}
