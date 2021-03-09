using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.SI
{
    internal class LengthMetadata : QuantityMetadataBase<Length, LengthMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => Array.Empty<Expression<Func<QuantityContainer, double>>>();

        public override SIDimensions Dimensions => new SIDimensions { Length = 1 };
        public override string SI => "m";

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            return new Dictionary<string, Lazy<UnitDefinition>>
            {
                { "m", new Lazy<UnitDefinition>(() => new UnitDefinition("meter",  1, flags: UnitMetadataFlags.SI)) },
                { "Å", new Lazy<UnitDefinition>(() => new UnitDefinition("ångström", 1E-10, flags: UnitMetadataFlags.NoPrefixAllowed)) },
                { "mi", new Lazy<UnitDefinition>(() => new UnitDefinition("mile",1 / 0.00062137119, flags: UnitMetadataFlags.Imperial)) },
                { "fur", new Lazy<UnitDefinition>(() => new UnitDefinition("furlong",1 / 0.004970960, flags: UnitMetadataFlags.Imperial)) },
                { "ch", new Lazy<UnitDefinition>(() => new UnitDefinition("chain",1 / 0.049710, flags: UnitMetadataFlags.Imperial)) },
                { "rd", new Lazy<UnitDefinition>(() => new UnitDefinition("rod", 1 / 198D, flags: UnitMetadataFlags.Imperial)) },
                { "pole", new Lazy<UnitDefinition>(() => new UnitDefinition("pole", 1 / 0.19883878151594686, flags: UnitMetadataFlags.Imperial)) },
                { "perch", new Lazy<UnitDefinition>(() => new UnitDefinition("perch", 1 / 0.19883878151594686, flags: UnitMetadataFlags.Imperial)) },
                { "fathom", new Lazy<UnitDefinition>(() => new UnitDefinition("fathom", 1 / 0.5464480874, flags: UnitMetadataFlags.Imperial)) },
                { "yd", new Lazy<UnitDefinition>(() => new UnitDefinition("yard", 0.9144, flags: UnitMetadataFlags.Imperial)) },
                { "ft", new Lazy<UnitDefinition>(() => new UnitDefinition("foot", 0.3048, flags: UnitMetadataFlags.Imperial)) },
                { "h", new Lazy<UnitDefinition>(() => new UnitDefinition("hand", 1 / 9.842519685, flags: UnitMetadataFlags.Imperial)) },
                { "in", new Lazy<UnitDefinition>(() => new UnitDefinition("inch", 0.0254, flags: UnitMetadataFlags.Imperial)) },
                { "nmi", new Lazy<UnitDefinition>(() => new UnitDefinition("nautical mile", 1 / 0.0005399568035, flags: UnitMetadataFlags.Maritime | UnitMetadataFlags.Imperial)) },
                { "pc", new Lazy<UnitDefinition>(() => new UnitDefinition("parsec", 3.085678e+16, flags: UnitMetadataFlags.NoPrefixAllowed)) },
                { "ly", new Lazy<UnitDefinition>(() => new UnitDefinition("light-year", 9460730472580800, flags: UnitMetadataFlags.NoPrefixAllowed)) },
                { "AU", new Lazy<UnitDefinition>(() => new UnitDefinition("astronomical unit", 149598072995 , flags: UnitMetadataFlags.NoPrefixAllowed)) },
            };
        }
    }
}