using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Jobs;

namespace Quantify.NET.Benchmarks.Benchmarks
{
    /// <summary>
    /// A benchmark configuration intended for results that are published or otherwise relied upon
    /// (e.g. competitor comparisons). Earlier recorded results in this repository were produced using
    /// ad-hoc <c>--job short</c> / <c>--job dry</c> CLI invocations. Those jobs fix the iteration count
    /// to a very small number (and, for dry runs, skip the pilot stage entirely), which is convenient for
    /// a quick smoke test during development but produces relative errors of tens of percent - too noisy
    /// to trust for a comparison.
    /// </summary>
    /// <remarks>
    /// This configuration only fixes the number of warmup/measured iterations. It deliberately leaves the
    /// invocation count and unroll factor on their defaults, so BenchmarkDotNet's pilot stage still runs
    /// and determines how many invocations are needed per iteration to get a stable, long-enough measurement.
    /// Apply with <c>[Config(typeof(ReliableConfig))]</c> on a benchmark class, and run it without a
    /// <c>--job</c> argument (e.g. <c>dotnet run -c Release -- --filter *CompetitorComparisonBenchmarks*</c>)
    /// so this configuration is not overridden by the CLI.
    /// </remarks>
    public sealed class ReliableConfig : ManualConfig
    {
        public ReliableConfig()
        {
            AddJob(Job.Default
                .WithId("Reliable")
                .WithWarmupCount(5)
                .WithIterationCount(15));
        }
    }
}
