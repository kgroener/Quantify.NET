using Quantify.NET.Quantities.Units.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Contracts
{
    public interface ICreatableQuantity<TSelf, TUnit>
         where TSelf : IQuantity<TSelf, TUnit>,
                       IQuantityMetadata<TSelf, TUnit>
         where TUnit : IUnit<TUnit, TSelf>,
                       IUnitMetadata<TUnit>
    {
        public static abstract TSelf Create(double value, TUnit unit);
    }
}
