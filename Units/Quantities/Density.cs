using System;
using System.Collections.Generic;
using System.Text;

namespace Apocalibs.Units.Quantities
{
    public partial struct Density
    {
        public static Mass operator *(Density d, Volume v)
        {
            return new Mass(d.AsSI().Value * v.AsSI().Value, (MassUnit) Mass.Metadata.SI);
        }
    }
}
