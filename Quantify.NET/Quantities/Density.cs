using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    public partial struct Density
    {
        public static Mass operator *(Density d, Volume v)
        {
            return new Mass(d.AsSI().Value * v.AsSI().Value, Mass.Metadata.SI);
        }
    }
}
