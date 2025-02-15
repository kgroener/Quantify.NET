using Quantify.NET.Quantities.Units.Base.Composition;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Contracts
{
    public interface IUnit<TUnit, TQuantity> : IFormattable, IParsable<TUnit>
        where TQuantity : IQuantity<TQuantity, TUnit>,
                          IQuantityMetadata<TQuantity, TUnit>
        where TUnit : IUnit<TUnit, TQuantity>,
                      IUnitMetadata<TUnit>
    {
        bool IsPrefixAllowed { get; }
        string Abbreviation { get; }
        string Name { get; }
        TUnit GetPrefixedUnit(UnitPrefix prefix);
        bool TryGetPrefixedUnit(UnitPrefix prefix, [NotNullWhen(true)] out TUnit prefixedUnit);
    }
}
