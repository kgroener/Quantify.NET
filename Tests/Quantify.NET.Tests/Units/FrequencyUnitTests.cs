using NUnit.Framework;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Tests.Units
{
    public class FrequencyUnitTests
    {

        [Test]
        public void ParseUnit_CorrectResult()
        {
            var unit = FrequencyUnit.Parse(FrequencyUnit.Per.Second.Abbreviation);

            Assert.That(unit, Is.EqualTo(FrequencyUnit.Per.Second));
        }

        [TestCase("s^-1")]
        [TestCase("s-1")]
        [TestCase("1/s")]
        public void ParseAsciiUnit_CorrectResult(string toParse)
        {
            var unit = FrequencyUnit.Parse(toParse);

            Assert.That(unit, Is.EqualTo(FrequencyUnit.Per.Second));
        }
    }
}
