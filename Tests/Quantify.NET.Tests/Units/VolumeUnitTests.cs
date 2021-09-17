using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Quantify.NET.Quantities;
using NUnit.Framework;
using Quantify.NET.Quantities.FluidMechanics;
using Quantify.NET.Quantities.FluidMechanics.Conditions;
using Quantify.NET.Quantities.FluidMechanics.Fluids;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Units
{
    public class VolumeUnitTests : UnitTestsBase
    {
        [Test]
        public void VolumeWithNormalConditions_FromUnitType_CorrectlyFormatted()
        {
            var unit1 =  VolumeUnit<Air, NormalConditions>.Milli.Liter;
            var unit2 =  VolumeUnit<Air, NormalConditions>.Centi.MeterCubed;

            Assert.AreEqual("mln", unit1.ToString());
            Assert.AreEqual("cm^3n", unit2.ToString());
        }

        [Test]
        public void VolumeWithStandardConditions_FromUnitType_CorrectlyFormatted()
        {
            var unit1 =  VolumeUnit<Air, StandardConditions>.Milli.Liter;
            var unit2 =  VolumeUnit<Air, StandardConditions>.Centi.MeterCubed;

            Assert.AreEqual("mls", unit1.ToString());
            Assert.AreEqual("cm^3s", unit2.ToString());
        }

        [TestCaseSource(nameof(GetNormalVolumeUnits))]
        public void ValidateAllUnitsAreValid(VolumeUnit<Air, NormalConditions> unit)
        {
            var volumeFlow = new Volume<Air, NormalConditions>(1, unit);

            Assert.AreEqual($"1 {unit}", volumeFlow.ToString());
        }

        public static IEnumerable<VolumeUnit<Air, NormalConditions>> GetNormalVolumeUnits()
        {
            return GetVolumeUnits<Air, NormalConditions>();
        }

        private static IEnumerable<VolumeUnit<TFluid, TConditions>> GetVolumeUnits<TFluid, TConditions>()
            where TFluid : IFluid, new()
            where TConditions : FluidConditions, new()
        {
            return GetUnits<VolumeUnit<TFluid, TConditions>>();
        }
    }
}
