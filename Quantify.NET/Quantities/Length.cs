using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    public readonly partial struct Length
    {
        public static Area operator *(Length a, Length b)
        {
            return new Area(a.Value * b.AsUnit((LengthUnit)a.Unit).Value, (AreaUnit) $"{a.Unit}^2");
        }

        public static Velocity operator /(Length l, Time t)
        {
            return new Velocity(l.Value / t.Value, (VelocityUnit)$"{l.Unit}.{t.Unit}^-1");
        }
    }
}