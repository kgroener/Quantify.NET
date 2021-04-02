using Apocalibs.Units.Contracts;

namespace Apocalibs.Units.Quantities.Offsets.Contracts
{
    public interface IPressureOffset : IUnitFormatExtension
    {
        string FullName { get; }
        string Postfix { get; }
        Pressure Value { get; }
    }
}