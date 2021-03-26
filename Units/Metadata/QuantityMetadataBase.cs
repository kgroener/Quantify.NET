using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Metadata.Contracts;
using Apocalibs.Units.Metadata.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Apocalibs.Units.Metadata
{
    internal abstract class QuantityMetadataBase<TQuantity, TQuantityMetadata> : IQuantityMetadata
        where TQuantity : struct, IQuantity<TQuantity, TQuantityMetadata>
        where TQuantityMetadata : IQuantityMetadata, new()
    {
        private readonly Lazy<IReadOnlyDictionary<string, Lazy<UnitDefinition>>> LazyUnits;

        public QuantityMetadataBase()
        {
            LazyUnits = new Lazy<IReadOnlyDictionary<string, Lazy<UnitDefinition>>>(() =>
            {
                var units = ConfigureUnits();

                foreach (var unit in QuantityMetadataHelper.GetUnitDefinitions<TQuantity, TQuantityMetadata>())
                {
                    units[unit.Key] = unit.Value;
                }

                return units;
            });
        }

        public abstract IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions { get; }
        public abstract SIDimensions Dimensions { get; }
        public abstract string SI { get; }

        public IReadOnlyDictionary<string, Lazy<UnitDefinition>> Units => LazyUnits.Value;

        public string FormatUnit(string unit, UnitDefinition unitDefinition, string format)
        {
            string formattedUnit = unit;
            var quantityType = typeof(TQuantity);
            foreach (var propertyInfo in quantityType.GetProperties(BindingFlags.Public | BindingFlags.Static)
                .Where(p => typeof(IUnitFormatExtension).IsAssignableFrom(p.PropertyType)))
            {
                var value = (IUnitFormatExtension)propertyInfo.GetValue(null);
                formattedUnit = value.FormatUnit(formattedUnit, unitDefinition.Flags, format);
            }

            return formattedUnit;
        }

        protected virtual Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            return new Dictionary<string, Lazy<UnitDefinition>>();
        }
    }
}