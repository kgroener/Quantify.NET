using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    [GeneratedQuantity]
    public readonly partial struct Absackle : IQuantity<Absackle, double, AbsackleUnit>
    {
        public void bla()
        {
            var abs = new Absackle(0, AbsackleUnit.SIBaseUnit);
        }
    }
}
