using Quantify.NET.Quantities.SI;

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
