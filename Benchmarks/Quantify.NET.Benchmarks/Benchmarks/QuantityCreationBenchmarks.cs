using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Mathematics;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities;

namespace Quantify.NET.Benchmarks.Benchmarks
{
    [MemoryDiagnoser]
    [RankColumn(NumeralSystem.Stars)]
    public class QuantityCreationBenchmarks
    {
        [Benchmark]
        public ElectricalResistance CreateElectricalResistance()
        {
            return new ElectricalResistance(10, ElectricalResistanceUnit.Ohm);
        }

        [Benchmark]
        public ElectricalConductance CreateElectricalConductance()
        {
            return new ElectricalConductance(5, ElectricalConductanceUnit.Siemens);
        }

        [Benchmark]
        public DynamicViscosity CreateDynamicViscosity()
        {
            return new DynamicViscosity(0.89, DynamicViscosityUnit.Pascal.Second);
        }
    }
}
