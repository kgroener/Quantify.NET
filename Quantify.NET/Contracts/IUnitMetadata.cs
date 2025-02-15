using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base;
using System;

namespace Quantify.NET.Contracts
{
    public interface IUnitMetadata<TUnit> : IParsable<TUnit>
        where TUnit : IUnitMetadata<TUnit>
    {
        public static abstract TUnit BaseUnit { get; }

        public static abstract TUnit[] Units { get; }

    }
}