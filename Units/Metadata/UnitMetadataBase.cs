using Apocalibs.Units.Contracts;
using Apocalibs.Units.Helpers;
using Apocalibs.Units.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;
using System;
using System.Collections.Generic;

namespace Apocalibs.Units.Metadata
{
    internal abstract class UnitMetadataBase<TValueWithUnit, TUnitMetadata> : IUnitMetadata
        where TValueWithUnit : struct, IValueWithUnit<TValueWithUnit, TUnitMetadata>
        where TUnitMetadata : IUnitMetadata, new()
    {
        private readonly Lazy<IReadOnlyDictionary<string, Lazy<UnitDefinition>>> LazyUnits;

        public UnitMetadataBase()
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