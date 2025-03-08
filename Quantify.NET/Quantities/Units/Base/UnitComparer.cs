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
    public class UnitComparer<TUnit, TValue> : IEqualityComparer<TUnit>, IAlternateEqualityComparer<string, TUnit>
        where TUnit : Unit<TUnit, TValue>, IUnitMetadata<TUnit>
        where TValue : struct, IFloatingPoint<TValue>
    {
        public TUnit Create(string alternate)
        {
            return TUnit.Parse(alternate, null);
        }

        public bool Equals(TUnit? x, TUnit? y)
        {
            return x == y;
        }

        public bool Equals(string alternate, TUnit other)
        {
            return other.Abbreviation == alternate || other.Name == alternate;
        }

        public int GetHashCode([DisallowNull] TUnit obj)
        {
            return obj.Abbreviation.GetHashCode();
        }

        public int GetHashCode(string alternate)
        {
            return alternate.GetHashCode();
        }
    }
}
