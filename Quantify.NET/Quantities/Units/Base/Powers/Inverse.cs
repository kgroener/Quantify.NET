using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities.Units.Base.Powers
{
    public sealed class Inverse<T> : IUnitPower
        where T : IUnitPower
    {
        public static int Power => -T.Power;
    }

    public sealed class Inverse : IUnitPower
    {
        public static int Power => -1;
    }
}
