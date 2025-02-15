using System;

namespace Quantify.NET.Contracts
{
    public interface IQuantity<TSelf, TUnit> : IQuantity, IFormattable
        where TSelf : IQuantity<TSelf, TUnit>, 
                      IQuantityMetadata<TSelf, TUnit>
        where TUnit : IUnit<TUnit, TSelf>, 
                      IUnitMetadata<TUnit>
    {
        /// <summary>
        /// The unit of the quantity
        /// </summary>
        new TUnit Unit { get; set; }
    }

    public interface IQuantity
    {
        /// <summary>
        /// The value of the quantity
        /// </summary>
        double Value { get; set; }

        /// <summary>
        /// The unit of the quantity
        /// </summary>
        string Unit { get; set; }
    }  
}