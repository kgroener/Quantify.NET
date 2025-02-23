using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Mathematics;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Benchmarks.Benchmarks
{
    [MemoryDiagnoser]
    [RankColumn(NumeralSystem.Stars)]
    public class UnitParsingBenchmarks
    {
        public UnitParsingBenchmarks()
        {
            
        }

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
        public PowerUnit ParseUnit(PowerUnit unitTo)
        {
            return PowerUnit.Parse(unitTo.Abbreviation, null);
        }
    }
}
