using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Mathematics;
using System;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Benchmarks.Benchmarks
{
    [MemoryDiagnoser]
    [RankColumn(NumeralSystem.Stars)]
    [GenericTypeArguments(typeof(Mass), typeof(MassUnit))]
    [GenericTypeArguments(typeof(Power), typeof(PowerUnit))]
    [GenericTypeArguments(typeof(Pop), typeof(PopUnit))]
    [GenericTypeArguments(typeof(Density), typeof(DensityUnit))]
    [GenericTypeArguments(typeof(ElectricPotentialDifference), typeof(ElectricPotentialDifferenceUnit))]
    public class UnitConversionBenchmarks<TQuantity, TUnit>
        where TQuantity : struct, IQuantity<TQuantity, double, TUnit>
        where TUnit : class, IUnit<TUnit>, IUnitMetadata<TUnit>
    {
        private const int COUNT = 256;
        private TQuantity _quantity = TQuantity.Of(Math.PI, TUnit.BaseUnit);
        private TUnit[] _units = [];

        [ParamsSource(nameof(Kinds))]
        public UnitKind Kind { get; set; }

        public static UnitKind[] Kinds => BenchmarkUnits.AllKinds;

        [GlobalSetup]
        public void Setup()
        {
            _units = BenchmarkUnits.GetRandomUnits<TUnit>(new Random(42), COUNT, Kind);
            _quantity = TQuantity.Of(Math.PI, TUnit.BaseUnit);
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public TQuantity ConvertUnit()
        {
            for (int i = 0; i < COUNT; i++)
            {
                var unitTo = _units[i];
                _quantity = _quantity.ConvertTo(unitTo);
            }

            return _quantity;
        }
    }
}