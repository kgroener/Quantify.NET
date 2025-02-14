using Quantify.NET.Quantities.Units.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Contracts
{
    public interface IQuantityMetadata<TSelf, TUnit> : IQuantityDimensions, ICreatableQuantity<TSelf, TUnit>, IQuantityUnits<TSelf, TUnit>, IParsable<TSelf>
       where TSelf : IQuantity<TSelf, TUnit>,
                     IQuantityMetadata<TSelf, TUnit>
       where TUnit : IUnit<TUnit, TSelf>,
                     IUnitMetadata<TUnit>
    {

    }
}
