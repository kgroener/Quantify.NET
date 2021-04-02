using Quantify.NET.Contracts;

namespace Quantify.NET.Quantities.Offsets.Contracts
{
    public interface IPressureOffset : IUnitFormatExtension
    {
        string FullName { get; }
        string Postfix { get; }
        Pressure Value { get; }
    }
}