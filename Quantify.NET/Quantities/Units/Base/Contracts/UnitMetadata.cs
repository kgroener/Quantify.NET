using System;
using System.Collections.Generic;

namespace Quantify.NET.Quantities.Units.Base.Contracts
{
    /// <summary>
    /// Provides runtime metadata for a strongly typed unit.
    /// </summary>
    /// <typeparam name="TUnit">The unit type.</typeparam>
    public sealed class UnitMetadata<TUnit> : IUnitMetadata
        where TUnit : class, IUnitMetadata<TUnit>
    {
        private UnitMetadata()
        {
        }

        /// <summary>
        /// Gets the shared metadata instance for <typeparamref name="TUnit"/>.
        /// </summary>
        public static UnitMetadata<TUnit> Instance { get; } = new();

        /// <inheritdoc />
        public Type UnitType => typeof(TUnit);

        /// <inheritdoc />
        public IUnit SIBaseUnit => TUnit.SIBaseUnit;

        /// <inheritdoc />
        public IUnit BaseUnit => TUnit.BaseUnit;

        /// <inheritdoc />
        public IReadOnlyList<IUnit> Units => TUnit.RegisteredUnits;

        /// <inheritdoc />
        public Dimensions Dimensions => TUnit.Dimensions;
    }
}
