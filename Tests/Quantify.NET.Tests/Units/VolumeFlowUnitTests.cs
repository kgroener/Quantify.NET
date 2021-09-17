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
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Units
{
    public class VolumeFlowUnitTests : UnitTestsBase
    {
        [TestCaseSource(nameof(GetNormalVolumeFlowUnits))]
        public void ValidateAllUnitsAreValid(VolumeFlowUnit<Air, NormalConditions> unit)
        {
            var volumeFlow = new VolumeFlow<Air, NormalConditions>(1, unit);

            Assert.AreEqual($"1 {unit}", volumeFlow.ToString());
        }

        public static IEnumerable<VolumeFlowUnit<Air, NormalConditions>> GetNormalVolumeFlowUnits()
        {
            return GetVolumeFlowUnits<Air, NormalConditions>();
        }

        private static IEnumerable<VolumeFlowUnit<TFluid, TConditions>> GetVolumeFlowUnits<TFluid, TConditions>()
            where TFluid : IFluid, new()
            where TConditions : FluidConditions, new()
        {
            return GetUnits<VolumeFlowUnit<TFluid, TConditions>>();
        }
    }
}
