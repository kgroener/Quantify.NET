using NUnit.Framework;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Units
{
    internal class DynamicViscosityUnitTests
    {
        [TestCase("P")]
        [TestCase("cP")]
        public void DynamicViscosityUnit_TryParse_Succeeds(string unit)
        {
            Assert.That(DynamicViscosityUnit.TryParse(unit, out DynamicViscosityUnit? dynamicViscosityUnit), Is.True);
        }
    }
}
