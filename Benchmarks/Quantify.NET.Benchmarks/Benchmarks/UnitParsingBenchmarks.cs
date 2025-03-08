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
                yield return [(Func<string, IUnit>)((s) => PowerUnit.Parse(s)), "kg.m².s⁻³"];
                yield return [(Func<string, IUnit>)((s) => PowerUnit.Parse(s)), "J.cs⁻¹"];
                yield return [(Func<string, IUnit>)((s) => FrequencyUnit.Parse(s)), "s⁻¹"];
                yield return [(Func<string, IUnit>)((s) => FrequencyUnit.Parse(s)), "r.m⁻¹"];
                yield return [(Func<string, IUnit>)((s) => FrequencyUnit.Parse(s)), "°.s⁻¹"];
                yield return [(Func<string, IUnit>)((s) => AbsorbedDoseRateUnit.Parse(s)), "Gy.s⁻¹"];
                yield return [(Func<string, IUnit>)((s) => AbsorbedDoseRateUnit.Parse(s)), "Gy.wk⁻¹"];
                yield return [(Func<string, IUnit>)((s) => AngularMomentumUnit.Parse(s)), "dat.Gpc².ns⁻¹"];
            }
        }

        [Benchmark]
        [ArgumentsSource(nameof(UnitParsers))]
        public IUnit ParseUnit(Func<string, IUnit> func, string str)
        {
            return func(str);
        }

        [Benchmark]
        [ArgumentsSource(nameof(UnitParsers))]
        public IUnit ParseCachedUnit(Func<string, IUnit> func, string str)
        {
            return func(str);
        }

        [GlobalSetup(Target = nameof(ParseCachedUnit))]
        public void CacheUnits()
        {
            PowerUnit.Parse("kg.m².s⁻³");
            PowerUnit.Parse("J.cs⁻¹");
            FrequencyUnit.Parse("s⁻¹");
            FrequencyUnit.Parse("r.m⁻¹");
            FrequencyUnit.Parse("°.s⁻¹");
            AbsorbedDoseRateUnit.Parse("Gy.s⁻¹");
            AbsorbedDoseRateUnit.Parse("Gy.wk⁻¹");
            AngularMomentumUnit.Parse("dat.Gpc².ns⁻¹");
        }

    }
}
