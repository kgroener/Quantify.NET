using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Mathematics;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Globalization;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Benchmarks.Benchmarks
{
    [MemoryDiagnoser]
    [RankColumn(NumeralSystem.Stars)]
    [GenericTypeArguments(typeof(MassUnit))]
    [GenericTypeArguments(typeof(PowerUnit))]
    [GenericTypeArguments(typeof(PopUnit))]
    [GenericTypeArguments(typeof(DensityUnit))]
    [GenericTypeArguments(typeof(ElectricPotentialDifferenceUnit))]
    public class UnitParsingBenchmarks<TUnit>
        where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
    {
        private const    int      COUNT        = 256;
        private readonly string[] _unitStrings = new string[COUNT];
        private readonly string[] _invalidUnitStrings = new string[COUNT];

        [ParamsSource(nameof(Kinds))]
        public UnitKind Kind { get; set; }

        public static UnitKind[] Kinds => BenchmarkUnits.AllKinds;

        [GlobalSetup]
        public void Setup()
        {
            var random = new Random(42);
            var randomUnits = BenchmarkUnits.GetRandomUnits<TUnit>(random, COUNT, Kind);
            for (int i = 0; i < COUNT; i++)
            {
                _unitStrings[i] = randomUnits[i].Abbreviation;
                _invalidUnitStrings[i] = $"not-a-unit-{i}";
            }
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public TUnit ParseUnit()
        {
            TUnit unit = null!;
            for (int i = 0; i < COUNT; i++)
            {
                unit = TUnit.Parse(_unitStrings[i], CultureInfo.InvariantCulture);
            }

            return unit;
        }

        /// <summary>
        /// The failing path: an unrecognized abbreviation, measured via <c>TryParse</c> rather than the
        /// exception-throwing <c>Parse</c> used by <see cref="ParseUnit"/>.
        /// </summary>
        [Benchmark(OperationsPerInvoke = COUNT)]
        public int TryParseUnit_Invalid()
        {
            var count = 0;
            for (int i = 0; i < COUNT; i++)
            {
                if (!TUnit.TryParse(_invalidUnitStrings[i], CultureInfo.InvariantCulture, out _))
                {
                    count++;
                }
            }

            return count;
        }
    }
}
