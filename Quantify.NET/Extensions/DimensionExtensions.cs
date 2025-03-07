using Quantify.NET.Quantities.Units.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Extensions
{
    public static class DimensionExtensions
    {
        public static bool IsSI(this Dimensions d)
        {
            return (d.Hash & (d.Hash - 1)) == 0;
        }
    }
}
