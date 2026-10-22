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
            }
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public TUnit ParseUnit()
        {
            TUnit unit = null;
            for (int i = 0; i < COUNT; i++)
            {
                unit = TUnit.Parse(_unitStrings[i], CultureInfo.InvariantCulture);
            }

            return unit;
        }
    }
}
