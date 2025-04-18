using Quantify.NET.Quantities.Units.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="Dimensions"/>.
    /// </summary>
    public static class DimensionExtensions
    {
        /// <summary>
        /// Determines if the dimensions are a base SI unit.
        /// </summary>
        /// <param name="d"></param>
        /// <returns></returns>
        public static bool IsSI(this Dimensions d)
        {
            return (d.Hash & (d.Hash - 1)) == 0;
        }
    }
}
