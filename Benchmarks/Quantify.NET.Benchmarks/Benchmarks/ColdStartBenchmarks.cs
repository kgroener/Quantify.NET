using System.Globalization;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Engines;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Benchmarks.Benchmarks
{
    /// <summary>
    /// First-use costs (static initialization and lazy caches). Every launch is a new process,
    /// so each measured invocation hits cold caches.
    /// </summary>
    [SimpleJob(RunStrategy.ColdStart, launchCount: 15, warmupCount: 0, iterationCount: 1)]
    public class ColdStartBenchmarks
    {
        [Benchmark]
        public int Units_Length()
        {
            return LengthUnit.RegisteredUnits.Count;
        }

        [Benchmark]
        public int Units_Power()
        {
            return PowerUnit.RegisteredUnits.Count;
        }

        [Benchmark]
        public PowerUnit ParseUnit_Composite()
        {
            return PowerUnit.Parse("kg·m²·s⁻³", CultureInfo.InvariantCulture);
        }

        [Benchmark]
        public Length ParseQuantity()
        {
            return Length.Parse("5 km", CultureInfo.InvariantCulture);
        }

        [Benchmark]
        public DensityUnit FluentCompositeUnit()
        {
            return DensityUnit.Kilo.Gram.Per.Meter.Cubed;
        }

        [Benchmark]
        public Length ConvertTo()
        {
            return Length.Of(5, LengthUnit.Meter).ConvertTo(LengthUnit.Foot);
        }

        /// <summary>
        /// Includes loading the embedded German unit name resources on first use.
        /// </summary>
        [Benchmark]
        public string FormatLocalizedName()
        {
            return Length.Of(5, LengthUnit.Kilo.Meter).ToString("|n", CultureInfo.GetCultureInfo("de-DE"));
        }
    }
}
