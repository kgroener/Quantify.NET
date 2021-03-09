using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Quantities.FluidMechanics;

namespace Apocalibs.Units.Metadata.Geometry
{
    internal class VolumeMetadata<TFluidConditions> : QuantityMetadataBase<Volume<TFluidConditions>, VolumeMetadata<TFluidConditions>>
        where TFluidConditions : FluidConditions, new()
    {
        private readonly IUnitFormatExtension _unitFormatter;

        public VolumeMetadata()
        {
            _unitFormatter = new TFluidConditions();
            SI = _unitFormatter.FormatUnit("m^3", UnitMetadataFlags.SI);
        }

        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Length^3
        };

        public override SIDimensions Dimensions => new SIDimensions { Length = 3 };
        public override string SI { get; }

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            var units = Length.Metadata.Units.ToDictionary(
                k => _unitFormatter.FormatUnit($"{k.Key}^3", k.Value.Value.Flags),
                k => new Lazy<UnitDefinition>(() => 
                    new UnitDefinition(
                        _unitFormatter.FormatUnit($"cubic {k.Value.Value.FullName}", k.Value.Value.Flags, "L"),
                        Math.Pow(k.Value.Value.FactorToSI, 3),
                        flags: k.Value.Value.Flags)));

            units.Add(_unitFormatter.FormatUnit("l", UnitMetadataFlags.None), new Lazy<UnitDefinition>(() => 
                new UnitDefinition(_unitFormatter.FormatUnit("liter", UnitMetadataFlags.None, "L"), 1E-3)));
            units.Add(_unitFormatter.FormatUnit("cc", UnitMetadataFlags.None), new Lazy<UnitDefinition>(() => 
                new UnitDefinition(_unitFormatter.FormatUnit("cubic centimeter", UnitMetadataFlags.None, "L"), 1E-6, flags: UnitMetadataFlags.NoPrefixAllowed)));
            units.Add(_unitFormatter.FormatUnit("l", UnitMetadataFlags.AmericanNotation), new Lazy<UnitDefinition>(() => 
                new UnitDefinition(_unitFormatter.FormatUnit("liter", UnitMetadataFlags.AmericanNotation, "L"), 1E-3, flags: UnitMetadataFlags.NoPrefixAllowed | UnitMetadataFlags.AmericanNotation)));
            units.Add(_unitFormatter.FormatUnit("cf", UnitMetadataFlags.AmericanNotation), new Lazy<UnitDefinition>(() => 
                new UnitDefinition(_unitFormatter.FormatUnit("cubic foot", UnitMetadataFlags.AmericanNotation, "L"), 1E-6, flags: UnitMetadataFlags.NoPrefixAllowed | UnitMetadataFlags.AmericanNotation)));

            return units;
        }
    }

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
                    Math.Pow(k.Value.Value.FactorToSI, 3),
                    flags: k.Value.Value.Flags)));

            units.Add("l", new Lazy<UnitDefinition>(() => new UnitDefinition("liter", 1E-3)));
            units.Add("cc", new Lazy<UnitDefinition>(() => new UnitDefinition("cubic centimeter", 1E-6, flags: UnitMetadataFlags.NoPrefixAllowed)));
            units.Add("drop", new Lazy<UnitDefinition>(() => new UnitDefinition("drop", 2E-7, flags: UnitMetadataFlags.NoPrefixAllowed)));
            units.Add("cup", new Lazy<UnitDefinition>(() => new UnitDefinition("cup", 4E-3, flags: UnitMetadataFlags.NoPrefixAllowed)));
            units.Add("tsp", new Lazy<UnitDefinition>(() => new UnitDefinition("teaspoon", 0.5e-5, flags: UnitMetadataFlags.NoPrefixAllowed)));
            units.Add("tbs", new Lazy<UnitDefinition>(() => new UnitDefinition("tablespoon", 1.5e-5, flags: UnitMetadataFlags.NoPrefixAllowed)));
            units.Add("gal (imperial)", new Lazy<UnitDefinition>(() => new UnitDefinition("imperial gallon", 0.00454609, flags: UnitMetadataFlags.Imperial)));
            units.Add("gal (US)", new Lazy<UnitDefinition>(() => new UnitDefinition("US liquid gallon", 0.003785411784, flags: UnitMetadataFlags.Imperial)));
            units.Add("gal (dry)", new Lazy<UnitDefinition>(() => new UnitDefinition("dry gallon", 1 / 227.0, flags: UnitMetadataFlags.Imperial)));
            units.Add("pt (US)", new Lazy<UnitDefinition>(() => new UnitDefinition("US pint", 4.73176473E-4, flags: UnitMetadataFlags.Imperial)));
            units.Add("qt (US)", new Lazy<UnitDefinition>(() => new UnitDefinition("US quart", 9.4635294549184E-4, flags: UnitMetadataFlags.Imperial)));
            units.Add("fl oz", new Lazy<UnitDefinition>(() => new UnitDefinition("ounces", 3E-5, flags: UnitMetadataFlags.Imperial)));
            units.Add("pt (UK)", new Lazy<UnitDefinition>(() => new UnitDefinition("UK pint", 5.6826125E-4, flags: UnitMetadataFlags.Imperial)));
            units.Add("qt (UK)", new Lazy<UnitDefinition>(() => new UnitDefinition("UK quart", 1 / 879.877, flags: UnitMetadataFlags.Imperial)));

            return units;
        }
    }
}