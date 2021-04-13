using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.FluidMechanics;
using Quantify.NET.Quantities.FluidMechanics.Conditions;
using Quantify.NET.Quantities.FluidMechanics.Fluids;

namespace Quantify.NET.Tests.Types
{
    public class VolumeFlowTests
    {
        [Test]
        public void Convert_VolumeFlow_ExpectedResult()
        {
            VolumeFlow<Air, NormalConditions> volumeFlow = new VolumeFlow<Air, NormalConditions>(1, VolumeFlowUnit<Air, NormalConditions>.LiterPerMinute);

            var a = volumeFlow.AsUnit(VolumeFlowUnit<Air, NormalConditions>.CubicCentimeterPerMinute);

            Assert.AreEqual("1000 sccm", a.ToString());
        }

        



    }
}
