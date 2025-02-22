using System;
using System.Collections.Generic;

namespace Quantify.NET.Contracts
{
    public interface IUnitMetadata<TUnit> : IParsable<TUnit>
        where TUnit : IUnitMetadata<TUnit>
    {
        /// <summary>
        /// The base unit of the quantity where all (composite) units are in SI unit.
        /// </summary>
        public static abstract TUnit SIBaseUnit { get; }
    }
}