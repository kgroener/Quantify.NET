using System;
using Quantify.NET.Quantities;
using BenchmarkDotNet.Running;
using Quantify.NET.Benchmarks.Benchmarks;
using Quantify.NET.Quantities.PressureOffsets;

namespace Quantify.NET.Benchmarks
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            var summary = BenchmarkRunner.Run<ConversionBenchmark>();
            //BenchmarkRunner.Run<UnitConversionBenchmarks<Pressure>>();
            //BenchmarkRunner.Run<UnitConversionBenchmarks<Pressure<Gauge>>>();
            Console.ReadKey();
        }
    }
}