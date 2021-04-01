using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Apocalibs.Units.Quantities;
using Apocalibs.Units.Quantities.FluidMechanics.Conditions;
using Apocalibs.Units.Quantities.FluidMechanics.Fluids;
using NUnit.Framework;

namespace Apocalibs.Units.Tests.Formatting
{
    public class VolumeFormattingTests
    {
        [TestCase(null, "10 cm^3n")]
        [TestCase("S", "10 cm^3n")]
        [TestCase("s", "10 cm³n")]
        [TestCase("L", "10 centimeter cubed normal")]
        [TestCase("RS", "10 cm^3n")]
        [TestCase("Rs", "10 cm³n")]
        public void VolumeWithNormalConditions_CorrectlyFormatted(string format, string expectedString)
        {
            var volume = new Volume<Air, NormalConditions>(10, (VolumeUnit<Air, NormalConditions>) "cm^3n");

            Assert.AreEqual(expectedString, volume.ToString(format));
        }

        

    }
}
