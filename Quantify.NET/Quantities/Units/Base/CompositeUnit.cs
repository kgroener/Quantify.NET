using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities.Units.Base
{
    public record CompositeUnit<TActualUnit, TQuantity, TUnit1, TPower1, TUnit2, TPower2> : Unit<TActualUnit, TQuantity>
        where TQuantity : Quantity<TQuantity, TActualUnit>,
                      IQuantityMetadata<TQuantity, TActualUnit>
        where TActualUnit : Unit<TActualUnit, TQuantity>,
                      IUnitMetadata<TActualUnit>
    {
        public CompositeUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        protected override TActualUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            throw new NotImplementedException();
        }
    }
}
