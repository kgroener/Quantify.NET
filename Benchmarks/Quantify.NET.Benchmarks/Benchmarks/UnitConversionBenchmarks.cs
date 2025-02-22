using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Mathematics;
using System;
using System.Collections.Generic;
using Quantify.NET.Contracts;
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
        public string UnitFrom { get; set; }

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
        public Power ConvertToSI()
        {
            return _unit.ConvertToBaseUnit();
        }

        [Benchmark]
        [ArgumentsSource(nameof(Units))]
        public Power ConvertUnit(PowerUnit unitTo)
        {
            return _unit.ConvertTo(unitTo);
        }

        [Benchmark]
        [ArgumentsSource(nameof(Units))]
        public PowerUnit ParseUnit(PowerUnit unitTo)
        {
            return PowerUnit.Parse(unitTo.Abbreviation, null);
        }

        [GlobalSetup]
        public void CreateUnit()
        {
            var rand = new Random();
            _unit = new Power((rand.NextDouble() - 0.5) * 10000, PowerUnit.Parse(UnitFrom, null));
        }
    }
}