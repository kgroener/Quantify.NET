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
            if (args.Length > 0)
            {
                BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
                return;
            }

            BenchmarkRunner.Run<UnitConversionBenchmarks>();
            BenchmarkRunner.Run<UnitParsingBenchmarks>();
            BenchmarkRunner.Run<QuantityCreationBenchmarks>();

            Console.ReadKey();
        }
    }
}