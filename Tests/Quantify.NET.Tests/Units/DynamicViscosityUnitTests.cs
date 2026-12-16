using NUnit.Framework;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using System.Globalization;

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

        // Regression: force·time per area units were created as "F·T·L²⁻¹" which never matched the parsed "F·T·L⁻²" form.
        // 1 P = 1 dyn·s/cm² = 0.1 Pa·s (NIST SP 811, Appendix B.8).
        [TestCase("N·s/m²", 1)]
        [TestCase("N·s·m⁻²", 1)]
        [TestCase("N*s/m^2", 1)]
        [TestCase("dyn·s/cm²", 0.1)]
        [TestCase("gf·s/cm²", 98.0665)]
        [TestCase("kgf·s/m²", 9.80665)]
        [TestCase("lbf·s/in²", 6894.757293168361)]
        [TestCase("lbf·s/ft²", 47.88025898033584)]
        [TestCase("mN·s/m²", 0.001)]
        public void DynamicViscosityUnit_ParseForceTimePerArea_HasCorrectFactor(string unit, double expectedPascalSecond)
        {
            var parsed = DynamicViscosityUnit.Parse(unit, CultureInfo.InvariantCulture);

            var inPascalSecond = new DynamicViscosity(1, parsed).ConvertTo(DynamicViscosityUnit.Pascal.Second).Value;

            Assert.That(inPascalSecond, Is.EqualTo(expectedPascalSecond).Within(1e-9).Percent);
        }

        [Test]
        public void DynamicViscosityUnit_CreateFromForceTimeAndSquaredLengthArea_UsesLengthPowerNotation()
        {
            var fromArea = DynamicViscosityUnit.CreateFrom(ForceUnit.Dyne, TimeUnit.Second, AreaUnit.CreateFrom(LengthUnit.Centi.Meter));
            var fromLength = DynamicViscosityUnit.CreateFrom(ForceUnit.Dyne, TimeUnit.Second, LengthUnit.Centi.Meter);

            Assert.That(fromArea.Abbreviation, Is.EqualTo("dyn·s·cm⁻²"));
            Assert.That(fromArea, Is.SameAs(fromLength));
            Assert.That(DynamicViscosityUnit.Parse("dyn·s/cm²", CultureInfo.InvariantCulture), Is.EqualTo(fromArea));
        }

        [Test]
        public void DynamicViscosityUnit_CreateFromForceTimeAndAllAreaUnits_RoundTripsThroughParse()
        {
            Assert.Multiple(() =>
            {
                foreach (var force in ForceUnit.RegisteredUnits)
                {
                    foreach (var area in AreaUnit.RegisteredUnits)
                    {
                        var unit = DynamicViscosityUnit.CreateFrom(force, TimeUnit.Second, area);

                        Assert.That(DynamicViscosityUnit.TryParse(unit.ToString(), CultureInfo.InvariantCulture, out var parsed), Is.True, unit.ToString());
                        Assert.That(parsed, Is.EqualTo(unit), unit.ToString());
                    }
                }
            });
        }

        [Test]
        public void DynamicViscosityUnit_ParsedForceTimePerArea_TryGetComponents_ReturnsForceTimeAndArea()
        {
            var parsed = DynamicViscosityUnit.Parse("gf·s/cm²", CultureInfo.InvariantCulture);

            Assert.That(parsed.TryGetComponents(out ForceUnit? force, out TimeUnit? time, out AreaUnit? area), Is.True);
            Assert.That(force, Is.EqualTo(ForceUnit.GramForce));
            Assert.That(time, Is.EqualTo(TimeUnit.Second));
            Assert.That(area!.Abbreviation, Is.EqualTo("cm²"));
        }

        [Test]
        public void DynamicViscosityUnit_FromGramForcePerSquareCentimeterPressure_UsesForceTimeAndLength()
        {
            var unit = DynamicViscosityUnit.CreateFrom(PressureUnit.Parse("gf/cm²", CultureInfo.InvariantCulture), TimeUnit.Second);

            Assert.That(unit.Abbreviation, Is.EqualTo("gf·s·cm⁻²"));
            Assert.That(DynamicViscosityUnit.Parse(unit.ToString(), CultureInfo.InvariantCulture), Is.EqualTo(unit));
        }
    }
}
