using System.Globalization;
using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Tests.Units
{
    public class IlluminanceUnitTests
    {
        private static readonly IlluminanceUnit LumenPerSquareMeter = IlluminanceUnit.CreateFrom(LuminousFluxUnit.Lumen, LengthUnit.Meter);

        // 1 lx = 1 lm/m², 1 ph = 1 lm/cm² (BIPM SI Brochure 9th ed., Table 4; NIST SP 811, Appendix B.8).
        // 1 lm/ft² = 1 / 0.09290304 lx (exact, 1 ft = 0.3048 m).
        [TestCase("lm/m²", 1)]
        [TestCase("lm/cm²", 10000)]
        [TestCase("lm/mm²", 1000000)]
        [TestCase("lm/km²", 0.000001)]
        [TestCase("klm/m²", 1000)]
        [TestCase("mlm/cm²", 10)]
        [TestCase("lm/ft²", 10.763910416709722)]
        [TestCase("lm/in²", 1550.0031000062)]
        public void IlluminanceUnit_ParseLumenPerArea_HasCorrectFactor(string unit, double expectedLux)
        {
            var parsed = IlluminanceUnit.Parse(unit, CultureInfo.InvariantCulture);

            var inLux = new Illuminance(1, parsed).ConvertTo(IlluminanceUnit.Lux).Value;

            Assert.That(inLux, Is.EqualTo(expectedLux).Within(1e-9).Percent);
        }

        [TestCase("lm/m²")]
        [TestCase("lm/m2")]
        [TestCase("lm/m^2")]
        [TestCase("lm·m⁻²")]
        [TestCase("lm*m^-2")]
        [TestCase("lm.m-2")]
        [TestCase(" lm / m² ")]
        public void IlluminanceUnit_ParseLumenPerSquareMeter_NotationVariants_AreEquivalent(string unit)
        {
            var parsed = IlluminanceUnit.Parse(unit, CultureInfo.InvariantCulture);

            Assert.That(parsed, Is.EqualTo(LumenPerSquareMeter));
            Assert.That(parsed.Abbreviation, Is.EqualTo("lm·m⁻²"));
        }

        [Test]
        public void IlluminanceUnit_CreateFromLumenAndSquaredLengthArea_UsesLengthPowerNotation()
        {
            var fromArea = IlluminanceUnit.CreateFrom(LuminousFluxUnit.Lumen, AreaUnit.CreateFrom(LengthUnit.Centi.Meter));
            var fromLength = IlluminanceUnit.CreateFrom(LuminousFluxUnit.Lumen, LengthUnit.Centi.Meter);

            Assert.That(fromArea.Abbreviation, Is.EqualTo("lm·cm⁻²"));
            Assert.That(fromArea, Is.SameAs(fromLength));
        }

        [Test]
        public void IlluminanceUnit_LumenPerFootSquaredBuilder_EqualsFootCandle()
        {
            var unit = IlluminanceUnit.Lumen.Per.Foot.Squared;

            Assert.That(unit.Abbreviation, Is.EqualTo("lm·ft⁻²"));
            Assert.That(unit, Is.EqualTo(IlluminanceUnit.CreateFrom(LuminousFluxUnit.Lumen, LengthUnit.Foot)));
            Assert.That(new Illuminance(1, unit).ConvertTo(IlluminanceUnit.Lux).Value, Is.EqualTo(10.763910416709722).Within(1e-9).Percent);
        }

        [Test]
        public void IlluminanceUnit_CreateFromLumenAndNonSquaredArea_UsesAreaNotation()
        {
            var unit = IlluminanceUnit.CreateFrom(LuminousFluxUnit.Lumen, AreaUnit.Hectare);

            Assert.That(unit.Abbreviation, Is.EqualTo("lm·ha⁻¹"));
            Assert.That(new Illuminance(1, unit).ConvertTo(IlluminanceUnit.Lux).Value, Is.EqualTo(0.0001).Within(1e-9).Percent);
            Assert.That(IlluminanceUnit.Parse("lm/ha", CultureInfo.InvariantCulture), Is.EqualTo(unit));
        }

        [Test]
        public void IlluminanceUnit_CreateFromLuminousFluxAndAllAreaUnits_RoundTripsThroughParse()
        {
            Assert.Multiple(() =>
            {
                foreach (var luminousFlux in LuminousFluxUnit.RegisteredUnits)
                {
                    foreach (var area in AreaUnit.RegisteredUnits)
                    {
                        var unit = IlluminanceUnit.CreateFrom(luminousFlux, area);

                        Assert.That(IlluminanceUnit.TryParse(unit.ToString(), CultureInfo.InvariantCulture, out var parsed), Is.True, unit.ToString());
                        Assert.That(parsed, Is.EqualTo(unit), unit.ToString());
                    }
                }
            });
        }

        [TestCase("lm/m²", "m²")]
        [TestCase("lm/cm²", "cm²")]
        [TestCase("lm/ft²", "ft²")]
        [TestCase("lm/ha", "ha")]
        public void IlluminanceUnit_ParsedLumenPerArea_TryGetComponents_ReturnsLuminousFluxAndArea(string unit, string expectedArea)
        {
            var parsed = IlluminanceUnit.Parse(unit, CultureInfo.InvariantCulture);

            Assert.That(parsed.TryGetComponents(out LuminousFluxUnit? luminousFlux, out AreaUnit? area), Is.True);
            Assert.That(luminousFlux, Is.EqualTo(LuminousFluxUnit.Lumen));
            Assert.That(area!.Abbreviation, Is.EqualTo(expectedArea));
        }

        [Test]
        public void IlluminanceUnit_LumenPerSquareMeter_IsNotConfusedWithCandelaSteradianPerSquareMeter()
        {
            var lumenBased = IlluminanceUnit.Parse("lm/m²", CultureInfo.InvariantCulture);
            var candelaBased = IlluminanceUnit.Parse("cd·sr/m²", CultureInfo.InvariantCulture);

            Assert.That(lumenBased.Abbreviation, Is.EqualTo("lm·m⁻²"));
            Assert.That(candelaBased.Abbreviation, Is.EqualTo("cd·sr·m⁻²"));
            Assert.That(new Illuminance(1, lumenBased).ConvertTo(candelaBased).Value, Is.EqualTo(1).Within(1e-9).Percent);
        }

        [Test]
        public void IlluminanceUnit_ParsedCandelaSteradianPerArea_StillDecomposesIntoMostGranularComponents()
        {
            // cd·sr is also a valid luminous flux unit, so cd·sr·cm⁻² matches both the (cd, sr, cm) and (lm-like, cm) compositions
            var parsed = IlluminanceUnit.Parse("cd·sr/cm²", CultureInfo.InvariantCulture);

            Assert.That(parsed, Is.EqualTo(IlluminanceUnit.CreateFrom(LuminousIntensityUnit.Candela, SolidAngleUnit.Steradian, LengthUnit.Centi.Meter)));
            Assert.That(parsed.TryGetComponents(out LuminousIntensityUnit? intensity, out SolidAngleUnit? solidAngle, out LengthUnit? length), Is.True);
            Assert.That(intensity, Is.EqualTo(LuminousIntensityUnit.Candela));
            Assert.That(solidAngle, Is.EqualTo(SolidAngleUnit.Steradian));
            Assert.That(length, Is.EqualTo(LengthUnit.Centi.Meter));
        }

        [Test]
        public void IlluminanceUnit_CandelaSteradianFluxPerLength_DecomposesIntoEveryValidComposition()
        {
            var candelaSteradian = LuminousFluxUnit.CreateFrom(LuminousIntensityUnit.Candela, SolidAngleUnit.Steradian);
            var unit = IlluminanceUnit.CreateFrom(candelaSteradian, LengthUnit.Centi.Meter);

            Assert.That(unit.Abbreviation, Is.EqualTo("cd·sr·cm⁻²"));

            // Resolve (and cache) the preferred, most granular interpretation first
            Assert.That(unit.TryGetComponents(out LuminousIntensityUnit? intensity, out SolidAngleUnit? solidAngle, out LengthUnit? length), Is.True);
            Assert.That(intensity, Is.EqualTo(LuminousIntensityUnit.Candela));
            Assert.That(solidAngle, Is.EqualTo(SolidAngleUnit.Steradian));
            Assert.That(length, Is.EqualTo(LengthUnit.Centi.Meter));

            // The luminous flux composition the unit was created from must still be served
            Assert.That(unit.TryGetComponents(out LuminousFluxUnit? luminousFlux, out LengthUnit? fluxLength), Is.True);
            Assert.That(luminousFlux, Is.EqualTo(candelaSteradian));
            Assert.That(fluxLength, Is.EqualTo(LengthUnit.Centi.Meter));

            Assert.That(unit.TryGetComponents(out LuminousFluxUnit? areaFlux, out AreaUnit? area), Is.True);
            Assert.That(areaFlux, Is.EqualTo(candelaSteradian));
            Assert.That(area, Is.EqualTo(AreaUnit.CreateFrom(LengthUnit.Centi.Meter)));

            // The default decomposition is unchanged
            Assert.That(unit.Components, Is.EqualTo(new IUnit[] { LuminousIntensityUnit.Candela, SolidAngleUnit.Steradian, LengthUnit.Centi.Meter }));
        }

        [Test]
        public void Illuminance_ParseQuantity_LumenPerSquareMeter()
        {
            var illuminance = Illuminance.Parse("500 lm/m²", CultureInfo.InvariantCulture);

            Assert.That(illuminance.Value, Is.EqualTo(500));
            Assert.That(illuminance.Unit, Is.EqualTo(LumenPerSquareMeter));
            Assert.That(illuminance.ConvertTo(IlluminanceUnit.Lux).Value, Is.EqualTo(500).Within(1e-9).Percent);
        }

        [Test]
        public void Illuminance_LumenPerSquareCentimeter_EqualsPhot()
        {
            var illuminance = new Illuminance(3, IlluminanceUnit.Parse("lm/cm²", CultureInfo.InvariantCulture));

            Assert.That(illuminance.ConvertTo(IlluminanceUnit.Phot).Value, Is.EqualTo(3).Within(1e-9).Percent);
        }
    }
}
