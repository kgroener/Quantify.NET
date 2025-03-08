using System.Diagnostics.CodeAnalysis;

namespace Quantify.NET.Quantities.Units.Base.Composition.Contracts
{
    public interface ICompositeUnit<TUnit1, TUnit2, TUnit3>
        : ICompositeUnit<IntermediateComposedUnit<TUnit1, TUnit2>, TUnit3>
    {
        public static abstract ICompositeUnit<TUnit1, TUnit2, TUnit3> CreateFrom(TUnit1 unit1, TUnit2 unit2, TUnit3 unit3);

        public bool TryGetComponents([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2, [NotNullWhen(true)] out TUnit3? unit3);
    }

    public interface ICompositeUnit<TUnit1, TUnit2>
    {
        public static abstract ICompositeUnit<TUnit1, TUnit2> CreateFrom(TUnit1 unit1, TUnit2 unit2);

        public bool TryGetComponents([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2);
    }
}
