using System;
using System.Collections.Generic;
using System.Globalization;
using NUnit.Framework;
using Quantify.NET.Exceptions;
using Quantify.NET.Parsing;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Tests.Parsing
{
    /// <summary>
    /// Tests for <see cref="ParsingOptions"/> and the <see cref="AmbiguousUnitResolver"/> used when parsing units and quantities of any quantity type.
    /// cs is both the centisecond (of time and of half-life) and the standard cup (cₛ written with its ASCII postfix).
    /// The ASCII postfix is not accepted by <see cref="ParsingOptions.Strict"/>, so cs is then only ambiguous between the centiseconds.
    /// </summary>
    public class AmbiguousUnitResolverTests
    {
        private const string Ambiguous = "cs";

        private static TimeUnit Centisecond => TimeUnit.Second.GetPrefixedUnit(MetricUnitPrefix.Centi);

        private static VolumeUnit<StandardConditions> StandardCup => VolumeUnit.Cup.Standard();

        [Test]
        public void Unit_TryParse_NoOptions_EqualsPreferMetric()
        {
            var parsedDefault = Unit.TryParse(Ambiguous, CultureInfo.InvariantCulture, out var defaultUnit);
            var parsedNull = Unit.TryParse(Ambiguous, CultureInfo.InvariantCulture, (ParsingOptions)null, out var nullOptionsUnit);
            var parsedPreferMetric = Unit.TryParse(Ambiguous, CultureInfo.InvariantCulture,
                new ParsingOptions { AmbiguousUnitResolver = AmbiguousUnitResolver.PreferMetric }, out var preferMetricUnit);

            Assert.Multiple(() =>
            {
                Assert.That(parsedDefault && parsedNull && parsedPreferMetric, Is.True);
                Assert.That(nullOptionsUnit, Is.SameAs(defaultUnit));
                Assert.That(preferMetricUnit, Is.SameAs(defaultUnit));
                Assert.That(ParsingOptions.Default.AmbiguousUnitResolver, Is.SameAs(AmbiguousUnitResolver.PreferMetric));
            });
        }

        [Test]
        public void Unit_TryParse_Strict_ThrowsWithCandidates()
        {
            var exception = Assert.Throws<AmbiguousUnitException>(() => Unit.TryParse(Ambiguous, CultureInfo.InvariantCulture, ParsingOptions.Strict, out _));

            Assert.Multiple(() =>
            {
                Assert.That(exception!.Candidates, Does.Contain(Centisecond).And.Not.Contain(StandardCup));
                Assert.That(exception.Candidates, Has.All.Property(nameof(IUnit.Abbreviation)).EqualTo(Ambiguous));
                Assert.That(exception.Message, Does.Contain(Centisecond.Name));
            });
        }

        [Test]
        public void Unit_TryParse_StrictResolverWithAsciiSubstitution_ThrowsWithCandidates()
        {
            var options = ParsingOptions.Default with { AmbiguousUnitResolver = AmbiguousUnitResolver.Strict };

            var exception = Assert.Throws<AmbiguousUnitException>(() => Unit.TryParse(Ambiguous, CultureInfo.InvariantCulture, options, out _));

            Assert.That(exception!.Candidates, Does.Contain(Centisecond));
        }

        [Test]
        public void Unit_Parse_Strict_Throws()
        {
            Assert.Throws<AmbiguousUnitException>(() => Unit.Parse(Ambiguous, CultureInfo.InvariantCulture, ParsingOptions.Strict));
        }

        [TestCase("Hz")]
        [TestCase("sccm")]
        public void Unit_Parse_StrictUnambiguous_ReturnsUnit(string s)
        {
            var unit = Unit.Parse(s, CultureInfo.InvariantCulture, ParsingOptions.Strict);

            Assert.That(unit.Abbreviation, Is.EqualTo(s));
        }

        [Test]
        public void Unit_Parse_PreferMetric_ReturnsMetricUnit()
        {
            Assert.Multiple(() =>
            {
                Assert.That(Unit.Parse(Ambiguous, CultureInfo.InvariantCulture, ParsingOptions.PreferMetric), Is.SameAs(Centisecond));
                Assert.That(Unit.Parse(Ambiguous, CultureInfo.InvariantCulture, new ParsingOptions { AmbiguousUnitResolver = AmbiguousUnitResolver.PreferMetric }), Is.SameAs(Centisecond));
            });
        }

        [TestCase("J")]
        [TestCase("s")]
        [TestCase("kg·m·s⁻²")]
        public void Unit_Parse_PreferMetricEquallyMetric_ReturnsFirstMatch(string s)
        {
            var expected = Unit.Parse(s, CultureInfo.InvariantCulture);

            Assert.That(Unit.Parse(s, CultureInfo.InvariantCulture, ParsingOptions.PreferMetric), Is.SameAs(expected));
        }

        [TestCase("")]
        [TestCase("xyz")]
        public void Unit_Parse_InvalidInput_ThrowsArgumentException(string s)
        {
            var exception = Assert.Throws<ArgumentException>(() => Unit.Parse(s, CultureInfo.InvariantCulture, ParsingOptions.Strict));

            Assert.That(exception, Is.Not.InstanceOf<AmbiguousUnitException>());
        }

        [Test]
        public void Quantity_TryParse_Strict_ThrowsWithCandidates()
        {
            var exception = Assert.Throws<AmbiguousUnitException>(() => Quantity.TryParse($"1 {Ambiguous}", CultureInfo.InvariantCulture, ParsingOptions.Strict, out _));

            Assert.That(exception!.Candidates, Does.Contain(Centisecond).And.Not.Contain(StandardCup));
        }

        [Test]
        public void Quantity_Parse_PreferMetric_ReturnsQuantityOfMetricUnit()
        {
            IQuantityWithUnit<double> quantity = Quantity.Parse($"1.5 {Ambiguous}", CultureInfo.InvariantCulture, ParsingOptions.PreferMetric);

            Assert.Multiple(() =>
            {
                Assert.That((object)quantity, Is.TypeOf<Time<double>>());
                Assert.That(quantity.Value, Is.EqualTo(1.5));
                Assert.That(quantity.Unit.Abbreviation, Is.EqualTo(Centisecond.Abbreviation));
            });
        }

        [Test]
        public void Quantity_Parse_StrictUnambiguous_ReturnsQuantity()
        {
            IQuantityWithUnit<double> quantity = Quantity.Parse("2 kg", CultureInfo.InvariantCulture, ParsingOptions.Strict);

            Assert.Multiple(() =>
            {
                Assert.That(quantity.Value, Is.EqualTo(2));
                Assert.That(quantity.Unit.Abbreviation, Is.EqualTo("kg"));
            });
        }

        [TestCase("")]
        [TestCase("1 xyz")]
        public void Quantity_Parse_InvalidInput_ThrowsArgumentException(string s)
        {
            var exception = Assert.Throws<ArgumentException>(() => Quantity.Parse(s, CultureInfo.InvariantCulture, ParsingOptions.Strict));

            Assert.That(exception, Is.Not.InstanceOf<AmbiguousUnitException>());
        }

        [Test]
        public void ParsingOptions_NullResolver_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _ = new ParsingOptions { AmbiguousUnitResolver = null });
        }

        [Test]
        public void ParsingOptions_With_DerivesOptions()
        {
            var options = ParsingOptions.Default with { AmbiguousUnitResolver = AmbiguousUnitResolver.Strict, AllowAsciiSubstitution = false, Mode = ParsingOptions.ParseMode.ByAbbreviation };

            Assert.Multiple(() =>
            {
                Assert.That(options, Is.EqualTo(ParsingOptions.Strict));
                Assert.That(ParsingOptions.Default.AmbiguousUnitResolver, Is.SameAs(AmbiguousUnitResolver.PreferMetric));
            });
        }
    }
}
