using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Mathematics;
using System;
using System.Collections.Generic;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Benchmarks.Benchmarks
{
    [MemoryDiagnoser]
    [RankColumn(NumeralSystem.Stars)]
    public class UnitConversionBenchmarks
    {
        private Power _unit;

        [ParamsSource(nameof(Units))]
        public PowerUnit UnitFrom { get; set; }

        public IEnumerable<PowerUnit> Units
        {
            get
            {
                return [
                    PowerUnit.Watt,
                    PowerUnit.Joule.Per.Second,
                    PowerUnit.Horsepower,
                    PowerUnit.Kilo.Gram.Meter.Squared.Per.Second.Cubed,
                    ];
            }
        }

        [Benchmark]
        [ArgumentsSource(nameof(Units))]
        public Power ConvertUnit(PowerUnit unitTo)
        {
            return _unit.ConvertTo(unitTo);
        }

        

        [GlobalSetup]
        public void CreateUnit()
        {
            var rand = new Random();
            _unit = new Power((rand.NextDouble() - 0.5) * 10000, UnitFrom);
        }
    }
}