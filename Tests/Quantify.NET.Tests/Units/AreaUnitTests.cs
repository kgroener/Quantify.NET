using NUnit.Framework;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Units
{
    public class AreaUnitTests
    {

        [Test]
        public void Hectare_CorrectlyParsed()
        {
            var hectare = AreaUnit.Hectare;
            var hecto_are = AreaUnit.Hecto.Are;

            var parsed = AreaUnit.Parse(hectare.Abbreviation);

            Assert.That(hectare, Is.EqualTo(parsed));
            Assert.That(hecto_are, Is.EqualTo(hectare));
        }

        [TestCase("m^2")]
        [TestCase("m2")]
        public void AsciiSquareMeter_CorrectlyParsed(string toParse)
        {
            var parsed = AreaUnit.Parse(toParse);

            Assert.That(parsed, Is.EqualTo(AreaUnit.Meter.Squared));
        }

        [Test]
        public void Decare_CorrectlyParsed()
        {
            var decare = AreaUnit.Decare;
            var deca_are = AreaUnit.Deca.Are;

            var parsed = AreaUnit.Parse(decare.Abbreviation);

            Assert.That(decare, Is.EqualTo(parsed));
            Assert.That(deca_are, Is.EqualTo(decare));
        }
    }
}
