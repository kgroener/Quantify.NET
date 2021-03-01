using System;
using System.Collections.Generic;
using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Metadata.Contracts;
using Apocalibs.Units.Metadata.Models;

namespace Apocalibs.Units.Metadata
{
    internal abstract class QuantityMetadataBase<TValueWithUnit, TUnitMetadata> : IQuantityMetadata
        where TValueWithUnit : struct, IQuantity<TValueWithUnit, TUnitMetadata>
        where TUnitMetadata : IQuantityMetadata, new()
    {
        private readonly Lazy<IReadOnlyDictionary<string, Lazy<UnitDefinition>>> LazyUnits;

        public QuantityMetadataBase()
        {
            LazyUnits = new Lazy<IReadOnlyDictionary<string, Lazy<UnitDefinition>>>(() =>
            {
                var units = ConfigureUnits();

                foreach (var unit in UnitMetadataHelper.GetUnitDefinitions<TValueWithUnit, TUnitMetadata>())
                {
                    units[unit.Key] = unit.Value;
                }

                return units;
            });
        }

        public abstract SIDimensions Dimensions { get; }
        public abstract string SI { get; }

        public IReadOnlyDictionary<string, Lazy<UnitDefinition>> Units => LazyUnits.Value;

        protected abstract Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits();
    }
}