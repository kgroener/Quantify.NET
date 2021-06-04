using Quantify.NET.Attributes;
using Quantify.NET.Contracts;
using Quantify.NET.Helpers;
using Quantify.NET.Metadata.Contracts;
using Quantify.NET.Metadata.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
// ReSharper disable StaticMemberInGenericType

namespace Quantify.NET.Metadata.Base
{
    internal abstract class QuantityMetadataBase<TQuantity, TUnit, TQuantityMetadata> : IQuantityMetadata
        where TQuantity : struct, IQuantity<TQuantity, TUnit, TQuantityMetadata>
        where TQuantityMetadata : IQuantityMetadata, new()
        where TUnit : struct
    {
        private static readonly Lazy<TQuantityMetadata> LazyInstance = new Lazy<TQuantityMetadata>(() => new TQuantityMetadata());
        private static readonly IUnitFormatExtension[] UnitFormatters;
        private static readonly Lazy<IReadOnlyDictionary<string, Lazy<UnitDefinition>>> LazyUnits;
        private static readonly IReadOnlyDictionary<string, string> FormattedAbbreviationLookup;

        static QuantityMetadataBase()
        {
            var unitDefinitions = typeof(TQuantityMetadata).GetCustomAttributes<UnitDefinitionAttribute>(true).ToArray();

            LazyUnits = CreateUnits(unitDefinitions);

            UnitFormatters = typeof(TQuantityMetadata).GenericTypeArguments
                                            .Where(a => typeof(IUnitFormatExtension).IsAssignableFrom(a) && (a.IsValueType || a.GetConstructor(Type.EmptyTypes) != null))
                                            .Select(a => (IUnitFormatExtension)Activator.CreateInstance(a))
                                            .ToArray();

            FormattedAbbreviationLookup = unitDefinitions.ToDictionary(
                u => u.Abbreviation,
                u => Instance.FormatUnitAbbreviation(u.Abbreviation, u.Flags | (u.AllowPrefixes ? UnitMetadataFlags.None : UnitMetadataFlags.NoPrefixAllowed)));

        }

        public static TQuantityMetadata Instance => LazyInstance.Value;

        public abstract IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions { get; }

        string IQuantityMetadata.SI => SI.ToString();

        public abstract TUnit SI { get; }

        public IReadOnlyDictionary<string, Lazy<UnitDefinition>> Units => LazyUnits.Value;

        public IQuantity Create(double value, string unit)
        {
            return CreateQuantity(value, unit);
        }

        public abstract TQuantity CreateQuantity(double value, string unit);

        public string FormatUnitAbbreviation(string unit, string format = null)
        {
            if (FormattedAbbreviationLookup.TryGetValue(unit, out var formattedUnit))
            {
                return formattedUnit;
            }

            if (!QuantityConversionHelper.TryGetUnitDefinition(unit, this, out var definition))
            {
                throw new ArgumentException();
            }

            return FormatUnitAbbreviation(unit, definition.Flags, format);
        }

        public string FormatUnitAbbreviation(string unit, UnitMetadataFlags flags, string format = null)
        {
            return UnitFormatters.Aggregate(unit, (current, formatter) => formatter.FormatUnitAbbreviation(current, flags, format));
        }

        public string FormatUnitName(string name, UnitMetadataFlags flags, string format = null)
        {
            return UnitFormatters.Aggregate(name, (current, formatter) => formatter.FormatUnitName(current, flags, format));
        }

        private static UnitDefinition CreateUnitDefinition(UnitDefinitionAttribute attribute)
        {
            var prefixAllowedFlag = attribute.AllowPrefixes ? UnitMetadataFlags.None : UnitMetadataFlags.NoPrefixAllowed;

            if (attribute.Abbreviation == Instance.SI)
            {
                return new UnitDefinition(attribute.Name, 1, flags: UnitMetadataFlags.SI | prefixAllowedFlag | attribute.Flags);
            }

            if (attribute.IsConversionToSI)
            {
                var logScale = attribute.LogarithmicScale == 0 ? default(double?) : attribute.LogarithmicScale;
                return new UnitDefinition(attribute.Name, attribute.Factor, attribute.PreOffset, attribute.PostOffset, logScale, prefixAllowedFlag | attribute.Flags);
            }

            if (attribute.IsAlias)
            {
                if (!QuantityConversionHelper.TryGetUnitDefinition(attribute.Alias, QuantityMetadataHelper.GetMetadata<TQuantity, TUnit, TQuantityMetadata>(), out var alias))
                {
                    throw new ArgumentException($"No alias unit found matching '{attribute.Alias}'");
                }

                if (string.IsNullOrWhiteSpace(attribute.Name))
                {
                    return alias;
                }

                return new UnitDefinition(attribute.Name, alias.FactorToSI, alias.PreFactorOffset, alias.PostFactorOffset, alias.LogarithmicScale, prefixAllowedFlag | attribute.Flags);
            }

            var otherUnit = LazyUnits.Value[attribute.UnitTo].Value;

            var f1 = attribute.Factor;
            var a1 = attribute.PreOffset;
            var b1 = attribute.PostOffset;

            var f2 = otherUnit.FactorToSI;
            var a2 = otherUnit.PreFactorOffset;
            var b2 = otherUnit.PostFactorOffset;

            var f = f1 * f2;
            var a = a2;
            var b = ((b2 + a1) * f1) + b1;

            return new UnitDefinition(
                    attribute.Name,
                    f, a, b, null,
                    prefixAllowedFlag);
        }

        private static Lazy<IReadOnlyDictionary<string, Lazy<UnitDefinition>>> CreateUnits(IEnumerable<UnitDefinitionAttribute> unitDefinitions)
        {
            return new Lazy<IReadOnlyDictionary<string, Lazy<UnitDefinition>>>(() =>
            {
                var baseUnitMetadatas = typeof(TQuantityMetadata).GetCustomAttributes<UnitDefinitionFromCompositionAttribute>(true)
                    .Where(a => a.Components.Length == 1 && a.Components[0].Power == 1)
                    .Select(a =>
                        new
                        {
                            a.RequiresReformatOfAbbreviation,
                            Metadata = QuantityMetadataHelper.GetMetadata(a.Components[0].Type)
                        })
                    .Where(a => a.Metadata != null);

                Dictionary<string, Lazy<UnitDefinition>> definitions = new Dictionary<string, Lazy<UnitDefinition>>(
                    unitDefinitions.ToDictionary(
                        (k) => FormattedAbbreviationLookup[k.Abbreviation],
                        (v) => new Lazy<UnitDefinition>(() => CreateUnitDefinition(v))));

                foreach (var metadata in baseUnitMetadatas)
                {
                    foreach (var unit in metadata.Metadata.Units)
                    {
                        var abbreviation = unit.Key;

                        if (metadata.RequiresReformatOfAbbreviation)
                        {
                            abbreviation = Instance.FormatUnitAbbreviation(abbreviation, unit.Value.Value.Flags);
                        }

                        definitions.Add(abbreviation, unit.Value);
                    }
                }

                return definitions;
            });
        }
    }
}