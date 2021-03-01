using Apocalibs.Units.Quantities.Mechanics.Pressures;

namespace Apocalibs.Units.Metadata.Mechanics.Pressures.Offsets.Contract
{
    public interface IPressureOffset
    {
        string FullName { get; }
        string Postfix { get; }
        Pressure Value { get; }
    }
}