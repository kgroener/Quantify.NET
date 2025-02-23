using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units.Base.Composition;

namespace Quantify.NET.Quantities.Units.Base.Contracts
{
    public interface IUnit<TUnit, TQuantity> : IUnit, IFormattable, IParsable<TUnit>
        where TQuantity : IQuantity<TQuantity, TUnit>,
                          IQuantityMetadata<TQuantity, TUnit>
        where TUnit : IUnit<TUnit, TQuantity>,
                      IUnitMetadata<TUnit>
    {
        /// <summary>
        /// Returns an alias of this unit.
        /// </summary>
        /// <param name="abbreviation"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        TUnit GetAlias(string abbreviation, string name = null);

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
        bool TryGetPrefixedUnit(MetricUnitPrefix prefix, [NotNullWhen(true)] out TUnit prefixedUnit);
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
