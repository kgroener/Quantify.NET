using System;
using System.Collections;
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
        public static IEnumerable GetNormalVolumeFlowUnits()
        {
            return GetVolumeFlowUnits<Air, NormalConditions>();
        }

        [TestCaseSource(nameof(GetNormalVolumeFlowUnits))]
        public void ValidateAllUnitsAreValid(VolumeFlowUnit<Air, NormalConditions> unit)
        {
            var volumeFlow = new VolumeFlow<Air, NormalConditions>(1, unit);

            Assert.AreEqual($"1 {unit}", volumeFlow.ToString());
        }

        private static IEnumerable GetVolumeFlowUnits<TFluid, TConditions>()
            where TFluid : IFluid, new()
            where TConditions : FluidConditions, new()
        {
            return GetUnitTestCases<VolumeFlowUnit<TFluid, TConditions>>();
        }
    }
}