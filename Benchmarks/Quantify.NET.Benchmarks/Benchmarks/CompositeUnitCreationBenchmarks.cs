using System;
using BenchmarkDotNet.Attributes;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Benchmarks.Benchmarks
{
    /// <summary>
    /// Creation of composite units through the fluent builders and <c>CreateFrom</c>.
    /// These measure the cached path, as composite units are cached after first creation.
    /// See <see cref="ColdStartBenchmarks"/> for first-use costs.
    /// </summary>
    [MemoryDiagnoser]
    public class CompositeUnitCreationBenchmarks
    {
        private const int COUNT = 256;

        private readonly MassUnit[] _masses = new MassUnit[COUNT];
        private readonly VolumeUnit[] _volumes = new VolumeUnit[COUNT];
        private readonly LengthUnit[] _lengths = new LengthUnit[COUNT];
        private readonly TimeUnit[] _times = new TimeUnit[COUNT];

        [GlobalSetup]
        public void Setup()
        {
            var random = new Random(42);
            for (var i = 0; i < COUNT; i++)
            {
                _masses[i] = MassUnit.Units[random.Next(MassUnit.Units.Length)];
                _volumes[i] = VolumeUnit.Units[random.Next(VolumeUnit.Units.Length)];
                _lengths[i] = LengthUnit.Units[random.Next(LengthUnit.Units.Length)];
                _times[i] = TimeUnit.Units[random.Next(TimeUnit.Units.Length)];
            }

            // Warm the caches so only the cached path is measured.
            Fluent_Density();
            Fluent_Power();
            CreateFrom_Density();
            CreateFrom_Pop();
        }

        [Benchmark]
        public DensityUnit Fluent_Density()
        {
            return DensityUnit.Kilo.Gram.Per.Meter.Cubed;
        }

        [Benchmark]
        public PowerUnit Fluent_Power()
        {
            return PowerUnit.Kilo.Gram.Meter.Squared.Per.Second.Cubed;
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public DensityUnit CreateFrom_Density()
        {
            DensityUnit result = null!;
            for (var i = 0; i < COUNT; i++)
            {
                result = DensityUnit.CreateFrom(_masses[i], _volumes[i]);
            }

            return result;
        }

        [Benchmark(OperationsPerInvoke = COUNT)]
        public PopUnit CreateFrom_Pop()
        {
            PopUnit result = null!;
            for (var i = 0; i < COUNT; i++)
            {
                result = PopUnit.CreateFrom(_lengths[i], _times[i]);
            }

            return result;
        }
    }
}
