using System;
using System.Text.Json;
using BenchmarkDotNet.Attributes;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Serialization;

namespace Quantify.NET.Benchmarks.Benchmarks
{
    /// <summary>
    /// System.Text.Json serialization and deserialization of quantities.
    /// </summary>
    [MemoryDiagnoser]
    public class JsonSerializationBenchmarks
    {
        private const int ARRAY_LENGTH = 100;

        private JsonSerializerOptions _options = new();
        private Length _single;
        private Density[] _array = [];
        private string _singleJson = "";
        private string _arrayJson = "";

        [Params(QuantityJsonFormat.Object, QuantityJsonFormat.String)]
        public QuantityJsonFormat Format { get; set; }

        [GlobalSetup]
        public void Setup()
        {
            _options = new JsonSerializerOptions().AddQuantifyConverters(Format);

            var random = new Random(42);
            var units = BenchmarkUnits.GetRandomUnits<DensityUnit>(random, ARRAY_LENGTH);
            _single = Length.Of(Math.PI, LengthUnit.Kilo.Meter);
            _array = new Density[ARRAY_LENGTH];
            for (var i = 0; i < ARRAY_LENGTH; i++)
            {
                _array[i] = Density.Of(random.NextDouble() * 1000, units[i]);
            }

            _singleJson = JsonSerializer.Serialize(_single, _options);
            _arrayJson = JsonSerializer.Serialize(_array, _options);
        }

        [Benchmark]
        public string Serialize_Single()
        {
            return JsonSerializer.Serialize(_single, _options);
        }

        [Benchmark]
        public Length Deserialize_Single()
        {
            return JsonSerializer.Deserialize<Length>(_singleJson, _options);
        }

        [Benchmark]
        public string Serialize_Array()
        {
            return JsonSerializer.Serialize(_array, _options);
        }

        [Benchmark]
        public Density[]? Deserialize_Array()
        {
            return JsonSerializer.Deserialize<Density[]>(_arrayJson, _options);
        }
    }
}
