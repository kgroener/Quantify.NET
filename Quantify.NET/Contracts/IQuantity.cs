using System;

namespace Quantify.NET.Contracts
{
    public interface IQuantity<TSelf, TUnit> : IQuantity, IFormattable
        where TSelf : IQuantity<TSelf, TUnit>, 
                      IQuantityMetadata<TSelf, TUnit>
        where TUnit : IUnit<TUnit, TSelf>, 
                      IUnitMetadata<TUnit>
    {
        new TUnit Unit { get; set; }
    }

    public interface IQuantity
    {
        double Value { get; set; }

        string Unit { get; set; }
    }  
}