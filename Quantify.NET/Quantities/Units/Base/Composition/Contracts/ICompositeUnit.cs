namespace Quantify.NET.Quantities.Units.Base.Composition.Contracts
{
    public interface ICompositeUnit<TUnit1, TUnit2, in TUnit3>
        : ICompositeUnit<IntermediateComposedUnit<TUnit1, TUnit2>, TUnit3>
    {
        public static abstract ICompositeUnit<TUnit1, TUnit2, TUnit3> Create(TUnit1 unit1, TUnit2 unit2, TUnit3 unit3);
    }

    public interface ICompositeUnit<in TUnit1, in TUnit2>
    {
        public static abstract ICompositeUnit<TUnit1, TUnit2> Create(TUnit1 unit1, TUnit2 unit2);
    }
}
