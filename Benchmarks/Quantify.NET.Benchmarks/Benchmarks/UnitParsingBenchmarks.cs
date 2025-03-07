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

        public IEnumerable<object[]> UnitParsers
        {
            get
            {
                yield return [(Func<string, IUnit>)((s) => PowerUnit.Parse(s)), PowerUnit.SIBaseUnit.Abbreviation];
                yield return [(Func<string, IUnit>)((s) => PowerUnit.Parse(s)), PowerUnit.Joule.Per.Centi.Second.Abbreviation];
                yield return [(Func<string, IUnit>)((s) => FrequencyUnit.Parse(s)), FrequencyUnit.SIBaseUnit.Abbreviation];
                yield return [(Func<string, IUnit>)((s) => FrequencyUnit.Parse(s)), FrequencyUnit.Revolution.Per.Minute.Abbreviation];
                yield return [(Func<string, IUnit>)((s) => FrequencyUnit.Parse(s)), FrequencyUnit.Degree.Per.Second.Abbreviation];
                yield return [(Func<string, IUnit>)((s) => AbsorbedDoseRateUnit.Parse(s)), AbsorbedDoseRateUnit.SIBaseUnit.Abbreviation];
                yield return [(Func<string, IUnit>)((s) => AbsorbedDoseRateUnit.Parse(s)), AbsorbedDoseRateUnit.Gray.Per.Week.Abbreviation];
                yield return [(Func<string, IUnit>)((s) => AngularMomentumUnit.Parse(s)), AngularMomentumUnit.Deca.Ton.Giga.Parsec.Squared.Per.Nano.Second.Abbreviation];
            }
        }

        [Benchmark]
        [ArgumentsSource(nameof(UnitParsers))]
        public IUnit ParseUnit(Func<string, IUnit> func, string str)
        {
            return func(str);
        }
    }
}
