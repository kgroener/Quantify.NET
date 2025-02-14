using Quantify.NET.Quantities.SI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Contracts
{
    public interface IQuantityDimensions
    {
        public static abstract Dimensions Dimensions { get; }

    }
}
