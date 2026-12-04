using System;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Exporters;
using BenchmarkDotNet.Exporters.Json;
using Quantify.NET.Quantities;
using BenchmarkDotNet.Running;
using Quantify.NET.Benchmarks.Benchmarks;

namespace Quantify.NET.Benchmarks
{
    public static class Program
    {
        public static void Main(string[] args)
        {
            var config = DefaultConfig.Instance
                .AddExporter(JsonExporter.Full)
                .AddExporter(MarkdownExporter.GitHub);

            BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args, config);
        }
    }
}