using System;

namespace Quantify.NET.Contracts
{
    public interface IQuantityUnit<TUnit> : IParsable<TUnit>
        where TUnit : IQuantityUnit<TUnit>
    {
        public static abstract TUnit BaseUnit { get; }

        public static abstract TUnit[] Units { get; }
    }
}