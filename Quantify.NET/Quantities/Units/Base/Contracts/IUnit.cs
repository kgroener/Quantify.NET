using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

namespace Quantify.NET.Quantities.Units.Base.Contracts
{
    public interface IUnit<TUnit> : IUnit, IFormattable, IParsable<TUnit>
        where TUnit : IUnit<TUnit>,
                      IUnitMetadata<TUnit>
    {
        /// <summary>
        /// Returns an alias of this unit.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        TUnit GetAlias(string abbreviation, string? name = null);

        /// <summary>
        /// Returns a prefixed unit of this unit.
        /// </summary>
        /// <param name="prefix"></param>
        /// <returns></returns>
        TUnit GetPrefixedUnit(MetricUnitPrefix prefix);

        /// <summary>
        ///     Tries to get a prefixed unit of this unit.
        /// </summary>
        /// <param name="prefix">the prefix to use</param>
        /// <param name="prefixedUnit">the prefixed unit if successful</param>
        /// <returns>true if succeeded and false if the prefix is not supported for this unit.</returns>
        bool TryGetPrefixedUnit(MetricUnitPrefix prefix, [NotNullWhen(true)] out TUnit? prefixedUnit);

        /// <summary>
        ///     Returns the delta unit variant of this unit
        /// </summary>
        /// <typeparam name="TDelta"></typeparam>
        /// <param name="unit"></param>
        /// <returns></returns>
        TDelta AsDelta<TDelta>()
            where TDelta : IDeltaUnit<TDelta, TUnit>, IUnit<TDelta>, IUnitMetadata<TDelta>;
    }

    public interface IUnit
    {
        /// <summary>
        /// The abbreviation or symbol of the unit.
        /// </summary>
        string Abbreviation { get; }

        /// <summary>
        /// The name of the unit.
        /// </summary>
        string Name { get; }
    }
}
