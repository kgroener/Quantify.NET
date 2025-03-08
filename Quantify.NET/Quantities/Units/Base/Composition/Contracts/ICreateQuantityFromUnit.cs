using Quantify.NET.Quantities.Base.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities.Units.Base.Composition.Contracts
{
    public interface ICreateQuantityFromUnit<TQuantity, TValue> 
        where TQuantity : struct, IQuantity<TValue>
        where TValue : struct, IFloatingPoint<TValue>
    {
        TQuantity OfValue(TValue value);
    }
}
