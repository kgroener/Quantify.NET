using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Apocalibs.Units.Quantities;
using Apocalibs.Units.Quantities.FluidMechanics.Conditions;
using Apocalibs.Units.Quantities.FluidMechanics.Fluids;
using NUnit.Framework;

namespace Apocalibs.Units.Tests.Units
{
    public class VolumeUnitTests
    {
        [Test]
        public void VolumeWithNormalConditions_FromUnitType_CorrectlyFormatted()
        {
            var unit1 =  VolumeUnit<Air, NormalConditions>.Milliliter;
            var unit2 =  VolumeUnit<Air, NormalConditions>.CentimeterCubed;

            Assert.AreEqual("mln", unit1.ToString());
            Assert.AreEqual("cm^3n", unit2.ToString());
        }

        [Test]
        public void VolumeWithStandardConditions_FromUnitType_CorrectlyFormatted()
        {
            var unit1 =  VolumeUnit<Air, StandardConditions>.Milliliter;
            var unit2 =  VolumeUnit<Air, StandardConditions>.CentimeterCubed;

            Assert.AreEqual("mls", unit1.ToString());
            Assert.AreEqual("cm^3s", unit2.ToString());
        }
    }
}
