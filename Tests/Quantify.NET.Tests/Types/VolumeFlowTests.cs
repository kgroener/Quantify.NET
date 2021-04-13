using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.FluidMechanics.Fluids;

namespace Quantify.NET.Tests.Types
{
    public class VolumeFlowTests
    {
        [Test]
        public void Convert_VolumeFlow_ExpectedResult()
        {
            NormalVolumeFlow<Air> volumeFlow = new NormalVolumeFlow<Air>(1, NormalVolumeFlowUnit<Air>.LiterPerMinute);

            var a = volumeFlow.AsUnit(NormalVolumeFlowUnit<Air>.CubicCentimeterPerMinute);

            Assert.AreEqual("1000 sccm", a.ToString());
        }
    }
}
