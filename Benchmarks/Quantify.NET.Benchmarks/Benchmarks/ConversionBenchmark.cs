using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Mathematics;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities;

namespace Quantify.NET.Benchmarks.Benchmarks
{
    [MemoryDiagnoser]
    public class ConversionBenchmark
    {
        private Pressure _pressure;
        private Force _force;
        private Velocity _velocity;
        private Length _length;

        [Benchmark(Description = "Quantity composed of 4 units")]
        public void ConvertQuantityComposedOf4Units()
        {
            var to = _pressure.AsUnit(PressureUnit.FromUnit("Mg.ft.h^-2.dam^-2"));
        }

        [Benchmark(Description = "Quantity composed of 3 units")]
        public void ConvertQuantityComposedOf3Units()
        {
            var to = _force.AsUnit(ForceUnit.FromUnit("Mg.ft.h^-2"));
        }

        [Benchmark(Description = "Quantity composed of 2 units")]
        public void ConvertQuantityComposedOf2Units()
        {
            var to = _velocity.AsUnit(VelocityUnit.FootPerHour);
        }

        [Benchmark(Baseline = true, Description = "Quantity composed of 1 unit")]
        public void ConvertQuantityComposedOf1Unit()
        {
            var to = _length.AsUnit(LengthUnit.Foot);
        }

        [GlobalSetup]
        public void Create()
        {
            _length = new Length(Math.PI, LengthUnit.Millimeter);
            _velocity = new Velocity(Math.PI, VelocityUnit.MillimeterPerMillisecond);
            _force = new Force(Math.PI, ForceUnit.FromUnit("mg.mm.ms^-2"));
            _pressure = new Pressure(Math.PI, PressureUnit.FromUnit("mg.mm.ms^-2.cm^-2"));
        }
    }
}
