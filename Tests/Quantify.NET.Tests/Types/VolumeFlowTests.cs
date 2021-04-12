using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.FluidMechanics.Conditions;
using Quantify.NET.Quantities.FluidMechanics.Fluids;

namespace Quantify.NET.Tests.Types
{
    public class VolumeFlowTests
    {
        [Test]
        public void TestVolumeFlowUnit()
        {

            //VolumeFlow<Air, NormalConditions> volumeFlow = new VolumeFlow<Air, NormalConditions>(1, VolumeFlowUnit<Air, NormalConditions>.FromUnit("ln/m"));
            VolumeFlow<Air, NormalConditions> volumeFlow = new VolumeFlow<Air, NormalConditions>(1, VolumeFlowUnit<Air, NormalConditions>.LiterPerMinute);

            MassFlow<Air> massFlow = volumeFlow.AsMassFlow();

            Method1(volumeFlow);
            //Method2(volumeFlow);

            //Method1(massFlow);

            var a = volumeFlow.AsUnit(VolumeFlowUnit<Air, NormalConditions>.CubicCentimeterPerMinute);

            Console.WriteLine(a);
        }

        public void Method2(VolumeFlow<Air, StandardConditions> v)
        {

        }

        public void Method1(VolumeFlow v)
        {

        }
    }
}
