using Quantify.NET.Quantities;
using BenchmarkDotNet.Running;
using Quantify.NET.Quantities.PressureOffsets;

namespace Quantify.NET.Benchmarks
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