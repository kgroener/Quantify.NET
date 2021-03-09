using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Metadata.Contracts;
using Apocalibs.Units.Metadata.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata
{
    internal abstract class QuantityMetadataBase<TValueWithUnit, TQuantityMetadata> : IQuantityMetadata
        where TValueWithUnit : struct, IQuantity<TValueWithUnit, TQuantityMetadata>
        where TQuantityMetadata : IQuantityMetadata, new()
    {
        private readonly Lazy<IReadOnlyDictionary<string, Lazy<UnitDefinition>>> LazyUnits;

        public QuantityMetadataBase()
        {
            LazyUnits = new Lazy<IReadOnlyDictionary<string, Lazy<UnitDefinition>>>(() =>
            {
                var units = ConfigureUnits();

                foreach (var unit in QuantityMetadataHelper.GetUnitDefinitions<TValueWithUnit, TQuantityMetadata>())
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

        protected virtual Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            return new Dictionary<string, Lazy<UnitDefinition>>();
        }
    }
}