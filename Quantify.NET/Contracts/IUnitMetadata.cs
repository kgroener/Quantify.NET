using System;

namespace Quantify.NET.Contracts
{
    public interface IUnitMetadata<TUnit> : IParsable<TUnit>
        where TUnit : IUnitMetadata<TUnit>
    {
        /// <summary>
        /// The base unit of the quantity where all (composite) units are in SI unit. For SI quantities this is the SI base unit.
        /// </summary>
        public static abstract TUnit BaseUnit { get; }

        /// <summary>
        /// Contains all known units of the quantity.
        /// </summary>
        public static abstract TUnit[] Units { get; }

    }
}