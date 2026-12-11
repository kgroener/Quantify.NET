using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Text;

namespace Quantify.NET.Tests.Units
{
    internal class PressureUnitTests
    {

        [TestCase("gf/cm²")]
        [TestCase("ftH2O")]
        [TestCase("inH2O")]
        public void PressureUnit_TryParse_Succeeds(string unit)
        {
            Assert.That(PressureUnit.TryParse(unit, out PressureUnit? pressureUnit), Is.True);
        }
    }
}
