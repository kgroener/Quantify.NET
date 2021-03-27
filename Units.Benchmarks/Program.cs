using Apocalibs.Units.Quantities;
using Apocalibs.Units.Quantities.Offsets;
using BenchmarkDotNet.Running;

namespace Apocalibs.Units.Benchmarks
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            BenchmarkRunner.Run<UnitConversionBenchmarks<Time>>();
            BenchmarkRunner.Run<UnitConversionBenchmarks<Pressure>>();
            BenchmarkRunner.Run<UnitConversionBenchmarks<Pressure<Gauge>>>();
        }
    }
}