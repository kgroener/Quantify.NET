using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using System.Globalization;

namespace Quantify.NET.Tests.Units
{
    internal class PressureUnitTests
    {
        private static readonly PressureUnit GramForcePerSquareCentimeter = PressureUnit.CreateFrom(ForceUnit.GramForce, LengthUnit.Centi.Meter);

        [TestCase("gf/cm²")]
        [TestCase("ftH2O")]
        [TestCase("inH2O")]
        public void PressureUnit_TryParse_Succeeds(string unit)
        {
            Assert.That(PressureUnit.TryParse(unit, out PressureUnit? pressureUnit), Is.True);
        }

        // Regression: force per area units were created as "F·L²⁻¹" which never matched the parsed "F·L⁻²" form.
        // Reference values: NIST SP 811, Appendix B.8 (1 gf = 9.80665e-3 N, 1 lbf = 4.4482216152605 N, 1 dyn = 1e-5 N).
        [TestCase("gf/cm²", 98.0665)]
        [TestCase("kgf/cm²", 98066.5)]
        [TestCase("kgf/m²", 9.80665)]
        [TestCase("gf/m²", 0.00980665)]
        [TestCase("mgf/mm²", 9.80665)]
        [TestCase("p/cm²", 98.0665)]
        [TestCase("kp/cm²", 98066.5)]
        [TestCase("tf/m²", 9806.65)]
        [TestCase("N/m²", 1)]
        [TestCase("N/cm²", 10000)]
        [TestCase("N/mm²", 1000000)]
        [TestCase("kN/m²", 1000)]
        [TestCase("MN/m²", 1000000)]
        [TestCase("dyn/cm²", 0.1)]
        [TestCase("sn/m²", 1000)]
        [TestCase("lbf/in²", 6894.757293168361)]
        [TestCase("lbf/ft²", 47.88025898033584)]
        [TestCase("kip/in²", 6894757.293168361)]
        [TestCase("pdl/ft²", 1.4881639435695537)]
        public void PressureUnit_ParseForcePerArea_HasCorrectFactor(string unit, double expectedPascal)
        {
            var parsed = PressureUnit.Parse(unit, CultureInfo.InvariantCulture);

            var inPascal = new Pressure(1, parsed).ConvertTo(PressureUnit.Pascal).Value;

            Assert.That(inPascal, Is.EqualTo(expectedPascal).Within(1e-9).Percent);
        }

        [TestCase("gf/cm²")]
        [TestCase("gf/cm2")]
        [TestCase("gf/cm^2")]
        [TestCase("gf·cm⁻²")]
        [TestCase("gf*cm^-2")]
        [TestCase("gf.cm-2")]
        [TestCase(" gf / cm² ")]
        public void PressureUnit_ParseGramForcePerSquareCentimeter_NotationVariants_AreEquivalent(string unit)
        {
            var parsed = PressureUnit.Parse(unit, CultureInfo.InvariantCulture);

            Assert.That(parsed, Is.EqualTo(GramForcePerSquareCentimeter));
            Assert.That(parsed.Abbreviation, Is.EqualTo("gf·cm⁻²"));
        }

        [Test]
        public void PressureUnit_CreateFromForceAndSquaredLengthArea_UsesLengthPowerNotation()
        {
            var fromArea = PressureUnit.CreateFrom(ForceUnit.GramForce, AreaUnit.CreateFrom(LengthUnit.Centi.Meter));
            var fromLength = PressureUnit.CreateFrom(ForceUnit.GramForce, LengthUnit.Centi.Meter);

            Assert.That(fromArea.Abbreviation, Is.EqualTo("gf·cm⁻²"));
            Assert.That(fromArea, Is.SameAs(fromLength));
        }

        [Test]
        public void PressureUnit_BuilderForcePerSquaredLength_MatchesParsedUnit()
        {
            var built = PressureUnit.GramForce.Per.Inch.Squared;

            Assert.That(built.Abbreviation, Is.EqualTo("gf·in⁻²"));
            Assert.That(PressureUnit.Parse("gf/in²", CultureInfo.InvariantCulture), Is.EqualTo(built));
        }

        [Test]
        public void PressureUnit_CreateFromForceAndAllAreaUnits_RoundTripsThroughParse()
        {
            Assert.Multiple(() =>
            {
                foreach (var force in ForceUnit.RegisteredUnits)
                {
                    foreach (var area in AreaUnit.RegisteredUnits)
                    {
                        var unit = PressureUnit.CreateFrom(force, area);

                        Assert.That(PressureUnit.TryParse(unit.ToString(), CultureInfo.InvariantCulture, out var parsed), Is.True, unit.ToString());
                        Assert.That(parsed, Is.EqualTo(unit), unit.ToString());
                    }
                }
            });
        }

        [TestCase("gf/cm²", "gf", "cm²")]
        [TestCase("kgf/cm²", "kgf", "cm²")]
        [TestCase("N/m²", "N", "m²")]
        [TestCase("lbf/in²", "lbf", "in²")]
        public void PressureUnit_ParsedForcePerArea_TryGetComponents_ReturnsForceAndArea(string unit, string expectedForce, string expectedArea)
        {
            var parsed = PressureUnit.Parse(unit, CultureInfo.InvariantCulture);

            Assert.That(parsed.TryGetComponents(out ForceUnit? force, out AreaUnit? area), Is.True);
            Assert.That(force!.Abbreviation, Is.EqualTo(expectedForce));
            Assert.That(area!.Abbreviation, Is.EqualTo(expectedArea));
        }

        [Test]
        public void Pressure_ParseQuantity_GramForcePerSquareCentimeter()
        {
            var pressure = Pressure.Parse("2.5 gf/cm²", CultureInfo.InvariantCulture);

            Assert.That(pressure.Value, Is.EqualTo(2.5));
            Assert.That(pressure.Unit, Is.EqualTo(GramForcePerSquareCentimeter));
            Assert.That(pressure.ConvertTo(PressureUnit.Pascal).Value, Is.EqualTo(245.16625).Within(1e-9).Percent);
        }

        [Test]
        public void Pressure_GramForcePerSquareCentimeter_MultipliedByArea_KeepsForceUnit()
        {
            var pressure = new Pressure(10, PressureUnit.Parse("gf/cm²", CultureInfo.InvariantCulture));
            var area = new Area(3, AreaUnit.CreateFrom(LengthUnit.Centi.Meter));

            var force = area * pressure;

            Assert.That(force.Unit, Is.EqualTo(ForceUnit.GramForce));
            Assert.That(force.Value, Is.EqualTo(30).Within(1e-9).Percent);
        }

        [Test]
        public void Pressure_KilogramForcePerSquareCentimeter_ToCompressibility_UsesForceAndArea()
        {
            var unit = CompressibilityUnit.CreateFrom(PressureUnit.Parse("kgf/cm²", CultureInfo.InvariantCulture));

            Assert.That(unit.Abbreviation, Is.EqualTo("cm²·kgf⁻¹"));
        }

        // Regression: the foot alias "'" was not recognized as part of a unit when decomposing composite abbreviations
        [Test]
        public void Pressure_AllUnitsIncludingAliases_ToCompressibility_RoundTripsThroughParse()
        {
            Assert.Multiple(() =>
            {
                foreach (var pressure in PressureUnit.RegisteredUnits)
                {
                    var unit = CompressibilityUnit.CreateFrom(pressure);

                    Assert.That(CompressibilityUnit.TryParse(unit.Abbreviation, CultureInfo.InvariantCulture, out var parsed), Is.True, unit.Abbreviation);
                    Assert.That(parsed, Is.EqualTo(unit), unit.Abbreviation);
                }
            });
        }

        [Test]
        public void Pressure_FootOfMercury_ToInchOfMercury_ConvertsCorrectly()
        {
            var footOfMercury = new Pressure(1, PressureUnit.FootMercury);
            var inInches = footOfMercury.ConvertTo(PressureUnit.InchMercury);
            Assert.That(inInches.Value, Is.EqualTo(12).Within(1).Ulps);
        }
    }
}
