using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    // volume fraction phi_i = V_i/V (IUPAC Green Book 3rd ed., section 2.10).
    public class VolumeConcentrationOperatorTests
    {
        [Test]
        public void VolumeFraction_MultipliedByVolume_IsComponentVolume()
        {
            var left = new VolumeConcentration(0.4, VolumeConcentrationUnit.BaseUnit);
            var right = new Volume(0.75, VolumeUnit.BaseUnit);

            OperatorAssert.IsExpected(left * right, 0.3, VolumeUnit.BaseUnit.ToString());
        }
    }
}
