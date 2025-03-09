using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities.Units.Base
{
    /// <summary>
    /// Compares units.
    /// </summary>
    /// <typeparam name="TUnit"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    public class UnitComparer<TUnit, TValue> : IEqualityComparer<TUnit>, IAlternateEqualityComparer<string, TUnit>
        where TUnit : Unit<TUnit, TValue>, IUnitMetadata<TUnit>
        where TValue : struct, IFloatingPoint<TValue>
    {
        /// <inheritdoc/>
        public TUnit Create(string alternate)
        {
            return TUnit.Parse(alternate, null);
        }

        /// <inheritdoc/>
        public bool Equals(TUnit? x, TUnit? y)
        {
            return x == y;
        }

        /// <inheritdoc/>
        public bool Equals(string alternate, TUnit other)
        {
            return other.Abbreviation == alternate || other.Name == alternate;
        }

        /// <inheritdoc/>
        public int GetHashCode([DisallowNull] TUnit obj)
        {
            return obj.Abbreviation.GetHashCode();
        }

        /// <inheritdoc/>
        public int GetHashCode(string alternate)
        {
            return alternate.GetHashCode();
        }
    }
}
