namespace Apocalibs.Units.Contracts
{
    internal interface IUnitContainer
    {
        TUnit UnitOf<TUnit>() where TUnit : IValueWithUnit;
    }
}