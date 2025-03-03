using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities
{
    public sealed class Energy : Quantity<Energy, EnergyUnit>, IQuantityMetadata<Energy, EnergyUnit>
    {
        public Energy(double value, EnergyUnit unit) : base(value, unit)
        {
        }


        public static Energy Create(double value, EnergyUnit unit)
        {
            return new Energy(value, unit);
        }
    }
}
