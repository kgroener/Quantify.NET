using System;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Contracts
{
    public interface IQuantity<TSelf, TUnit> : IQuantity, IFormattable
        where TSelf : IQuantity<TSelf, TUnit>, 
                      IQuantityMetadata<TSelf, TUnit>
        where TUnit : Unit<TSelf, TUnit>, 
                      IQuantityUnit<TUnit>
    {
        new TUnit Unit { get; set; }
    }

    public interface IQuantityMetadata<TSelf, TUnit> : IQuantityDimensions, IQuantityCreatable<TSelf, TUnit>, IQuantityUnits<TSelf, TUnit>, IParsable<TSelf>
        where TSelf : IQuantity<TSelf, TUnit>,
                      IQuantityMetadata<TSelf, TUnit>
        where TUnit : Unit<TSelf, TUnit>,
                      IQuantityUnit<TUnit>
    {

    }

    public interface IQuantity
    {
        double Value { get; set; }

        string Unit { get; set; }
    }

    public interface IQuantityDimensions
    {
        public static abstract Dimensions Dimensions { get; }

    }

    public interface IQuantityCreatable<TSelf, TUnit>
        where TSelf : IQuantity<TSelf, TUnit>,
                      IQuantityMetadata<TSelf, TUnit>
        where TUnit : Unit<TSelf, TUnit>,
                      IQuantityUnit<TUnit>
    {
        public static abstract TSelf Create(double value, TUnit unit);
    }
}