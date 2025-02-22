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
            var summary = BenchmarkRunner.Run<UnitConversionBenchmarks>();
            //BenchmarkRunner.Run<UnitConversionBenchmarks<Pressure>>();
            //BenchmarkRunner.Run<UnitConversionBenchmarks<Pressure<Gauge>>>();
            Console.ReadKey();
        }
    }
}