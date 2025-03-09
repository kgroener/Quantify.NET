using Quantify.NET.Quantities.Base.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities.Units.Base.Composition.Contracts
{
    /// <summary>
    /// Interface for creating a quantity from a unit
    /// </summary>
    /// <typeparam name="TQuantity"></typeparam>
    /// <typeparam name="TValue"></typeparam>
    public interface ICreateQuantityFromUnit<TQuantity, TValue> 
        where TQuantity : struct, IQuantity<TValue>
        where TValue : struct, IFloatingPoint<TValue>
    {
        /// <summary>
        /// Creates a new quantity from the specified unit with the given value
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        TQuantity WithValue(TValue value);
    }
}
