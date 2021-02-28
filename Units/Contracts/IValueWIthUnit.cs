using Apocalibs.Units.Metadata.Contracts;

namespace Apocalibs.Units.Contracts
{
    internal interface IValueWithUnit<TUnit, TMetadata> : IValueWithUnit
        where TUnit : struct, IValueWithUnit<TUnit, TMetadata>
        where TMetadata : IUnitMetadata, new()
    {
        TUnit AsSI();

        TUnit AsUnit(string unit);
    }

    public interface IValueWithUnit
    {
        string Unit { get; }
        double Value { get; }
    }
}