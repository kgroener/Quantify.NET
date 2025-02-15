using System.Collections;
using NUnit.Framework;

namespace Quantify.NET.Tests.Units
{
    //public class VolumeFlowUnitTests : UnitTestsBase
    //{
    //    public static IEnumerable GetNormalVolumeFlowUnits()
    //    {
    //        return GetVolumeFlowUnits<Air, NormalConditions>();
    //    }

    //    [TestCaseSource(nameof(GetNormalVolumeFlowUnits))]
    //    public void ValidateAllUnitsAreValid(VolumeFlowUnit<Air, NormalConditions> unit)
    //    {
    //        var volumeFlow = new VolumeFlow<Air, NormalConditions>(1, unit);

    //        Assert.AreEqual($"1 {unit}", volumeFlow.ToString());
    //    }

    //    private static IEnumerable GetVolumeFlowUnits<TFluid, TConditions>()
    //        where TFluid : IFluid, new()
    //        where TConditions : FluidConditions, new()
    //    {
    //        return GetUnitTestCases<VolumeFlowUnit<TFluid, TConditions>>();
    //    }
    //}
}