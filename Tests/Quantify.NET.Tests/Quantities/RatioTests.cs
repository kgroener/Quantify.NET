using System;
using System.Globalization;
using NUnit.Framework;
using Quantify.NET.Extensions.Builders;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Tests.Quantities
{
    public class RatioTests
    {
        private static RatioUnit ToOne => RatioUnit.Parse(":1", CultureInfo.InvariantCulture);

        [Test]
        public void ToOneAlias_OmitsValueSeparator()
        {
            Assert.That(ToOne.OmitValueSeparator, Is.True);
            Assert.That(RatioUnit.Percent.OmitValueSeparator, Is.False);
        }

        [Test]
        public void ToString_UnitOmittingValueSeparator_HasNoSpaceBetweenValueAndUnit()
        {
            var ratio = new Ratio(2, ToOne);

            Assert.That(ratio.ToString(CultureInfo.InvariantCulture), Is.EqualTo("2:1"));
            Assert.That(ratio.ToString("F1", CultureInfo.InvariantCulture), Is.EqualTo("2.0:1"));
        }

        [Test]
        public void TryFormat_UnitOmittingValueSeparator_HasNoSpaceBetweenValueAndUnit()
        {
            var ratio = new Ratio(2, ToOne);
            Span<char> buffer = stackalloc char[16];

            Assert.That(ratio.TryFormat(buffer, out int charsWritten, ReadOnlySpan<char>.Empty, CultureInfo.InvariantCulture), Is.True);
            Assert.That(buffer[..charsWritten].ToString(), Is.EqualTo("2:1"));
        }

        [Test]
        public void ToString_NameFormatOfUnitOmittingValueSeparator_KeepsSpace()
        {
            var ratio = new Ratio(2, ToOne);

            Assert.That(ratio.ToString("|n", CultureInfo.InvariantCulture), Is.EqualTo("2 to 1"));
        }

        [Test]
        public void ToString_RegularUnit_KeepsSpace()
        {
            var ratio = new Ratio(2, RatioUnit.Percent);

            Assert.That(ratio.ToString(CultureInfo.InvariantCulture), Is.EqualTo("2 %"));
        }

        [Test]
        public void Parse_FormattedUnitOmittingValueSeparator_RoundTrips()
        {
            var ratio = new Ratio(2, ToOne);

            var parsed = Ratio.Parse(ratio.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

            Assert.That(parsed.Value, Is.EqualTo(2d));
            Assert.That(parsed.Unit, Is.SameAs(ToOne));
        }
    }
}
