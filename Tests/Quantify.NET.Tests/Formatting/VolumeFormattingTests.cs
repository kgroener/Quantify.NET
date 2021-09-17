using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quantify.NET.Quantities;
using NUnit.Framework;
using Quantify.NET.Quantities.FluidMechanics.Conditions;
using Quantify.NET.Quantities.FluidMechanics.Fluids;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Formatting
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
