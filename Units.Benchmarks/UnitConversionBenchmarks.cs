using Apocalibs.Units.Contracts;
using Apocalibs.Units.Metadata.Contracts;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Mathematics;
using System;
using System.Collections.Generic;

namespace Apocalibs.Units.Benchmarks
{
    [MemoryDiagnoser]
    [RankColumn(NumeralSystem.Stars)]
    public class UnitConversionBenchmarks<TQuantity>
        where TQuantity : IQuantity, new()
    {
        private readonly IQuantityMetadata _metadata;
        private IQuantity _unit;

        public UnitConversionBenchmarks()
        {
            _metadata = (IQuantityMetadata)typeof(TQuantity).GetProperty("Metadata", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic).GetValue(null);
        }

        [ParamsSource(nameof(Units))]
        public string UnitFrom { get; set; }

        public IEnumerable<string> Units
        {
            get
            {
                return _metadata.Units.Keys;
            }
        }

        [Benchmark]
        public void ConvertToSI()
        {
            var to = _unit.AsSI();
        }

        [Benchmark]
        [ArgumentsSource(nameof(Units))]
        public void ConvertUnit(string unitTo)
        {
            var to = _unit.AsUnit(unitTo);
        }

        [GlobalSetup]
        public void CreateUnit()
        {
            var rand = new Random();
            _unit = _metadata.Create((rand.NextDouble() - 0.5) * 10000, UnitFrom);
        }
    }
}