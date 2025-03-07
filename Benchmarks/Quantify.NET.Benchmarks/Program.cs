using System;
using Quantify.NET.Quantities;
using BenchmarkDotNet.Running;
using Quantify.NET.Benchmarks.Benchmarks;

namespace Quantify.NET.Benchmarks
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            //BenchmarkRunner.Run<UnitConversionBenchmarks>();
            BenchmarkRunner.Run<UnitParsingBenchmarks>();
            //BenchmarkRunner.Run<UnitConversionBenchmarks<Pressure<Gauge>>>();
            Console.ReadKey();
        }
    }
}