using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.Geometry
{
    internal class VolumeMetadata : QuantityMetadataBase<Volume, VolumeMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Length^3
        };

        public override SIDimensions Dimensions => new SIDimensions { Length = 3 };

        public override string SI => "m^3";

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            var units = Length.Metadata.Units.ToDictionary(
                k => $"{k.Key}^3",
                k => new Lazy<UnitDefinition>(() => new UnitDefinition($"cubic {k.Value.Value.FullName}",
                    v => k.Value.Value.ConvertToSI(k.Value.Value.ConvertToSI(k.Value.Value.ConvertToSI(v))),
                    si => k.Value.Value.ConvertFromSI(k.Value.Value.ConvertFromSI(k.Value.Value.ConvertFromSI(si))),
                    k.Value.Value.Flags)));

            units.Add("l", new Lazy<UnitDefinition>(() => new UnitDefinition("liter", v => v / 1000, si => si * 1000)));
            units.Add("cc", new Lazy<UnitDefinition>(() => new UnitDefinition("cubic centimeter", v => v / 1000000, si => si * 1000000, UnitMetadataFlags.NoPrefixAllowed)));
            units.Add("drop", new Lazy<UnitDefinition>(() => new UnitDefinition("drop", v => v / 20000000, si => si * 20000000, UnitMetadataFlags.NoPrefixAllowed)));
            units.Add("cup", new Lazy<UnitDefinition>(() => new UnitDefinition("cup", v => v / 4000, si => si * 4000, UnitMetadataFlags.NoPrefixAllowed)));
            units.Add("tsp", new Lazy<UnitDefinition>(() => new UnitDefinition("teaspoon", v => v * 0.5e-5, si => si / 0.5e-5, UnitMetadataFlags.NoPrefixAllowed)));
            units.Add("tbs", new Lazy<UnitDefinition>(() => new UnitDefinition("tablespoon", v => v * 1.5e-5, si => si / 1.5e-5, UnitMetadataFlags.NoPrefixAllowed)));
            units.Add("gal (imperial)",
                new Lazy<UnitDefinition>(() => new UnitDefinition("imperial gallon", v => v / 219.96924829909, si => si * 219.96924829909, UnitMetadataFlags.Imperial)));
            units.Add("gal (US)",
                new Lazy<UnitDefinition>(() => new UnitDefinition("US liquid gallon", v => v / 264.17205235815, si => si * 264.17205235815, UnitMetadataFlags.Imperial)));
            units.Add("gal (dry)", new Lazy<UnitDefinition>(() => new UnitDefinition("dry gallon", v => v / 227, si => si * 227, UnitMetadataFlags.Imperial)));
            units.Add("pt (US)", new Lazy<UnitDefinition>(() => new UnitDefinition("US pint", v => v / 2113.3764188652, si => si * 2113.3764188652, UnitMetadataFlags.Imperial)));
            units.Add("qt (US)", new Lazy<UnitDefinition>(() => new UnitDefinition("US quart", v => v / 1056.68821, si => si * 1056.68821, UnitMetadataFlags.Imperial)));
            units.Add("fl oz", new Lazy<UnitDefinition>(() => new UnitDefinition("ounces", v => v * 3E-5, si => si / 3E-5, UnitMetadataFlags.Imperial)));
            units.Add("pt (UK)", new Lazy<UnitDefinition>(() => new UnitDefinition("UK pint", v => v / 1759.7539863927, si => si * 1759.7539863927, UnitMetadataFlags.Imperial)));
            units.Add("qt (UK)", new Lazy<UnitDefinition>(() => new UnitDefinition("UK quart", v => v / 879.877, si => si * 879.877, UnitMetadataFlags.Imperial)));

            return units;
        }
    }
}