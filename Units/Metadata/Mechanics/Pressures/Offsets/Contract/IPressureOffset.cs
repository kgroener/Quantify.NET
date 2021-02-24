using Apocalibs.Units.Types.Mechanics.Pressures;

namespace Apocalibs.Units.Metadata.Mechanics.Pressures.Offsets.Contract
{
    public interface IPressureOffset
    {
        string FullName { get; }
        string Postfix { get; }
        Pressure Value { get; }
    }
}