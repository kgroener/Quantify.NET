using System.Diagnostics.CodeAnalysis;

namespace Quantify.NET.Quantities.Units.Base.Composition.Contracts
{
    /// <summary>
    /// Represents a unit that is composed of other units.
    /// </summary>
    /// <typeparam name="TUnit1"></typeparam>
    /// <typeparam name="TUnit2"></typeparam>
    public interface ICompositeUnit<TUnit1, TUnit2>
    {
        /// <summary>
        /// Creates a new instance of <see cref="ICompositeUnit{TUnit1, TUnit2}"/> from the given units.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <returns></returns>
        internal static abstract ICompositeUnit<TUnit1, TUnit2> CreateFrom(TUnit1 unit1, TUnit2 unit2);

        /// <summary>
        /// Tries to get the components of the composite unit.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <returns></returns>
        public bool TryGetComponents([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2);
    }

    /// <summary>
    /// Represents a unit that is composed of other units.
    /// </summary>
    /// <typeparam name="TUnit1"></typeparam>
    /// <typeparam name="TUnit2"></typeparam>
    /// <typeparam name="TUnit3"></typeparam>
    public interface ICompositeUnit<TUnit1, TUnit2, TUnit3>
        : ICompositeUnit<IntermediateComposedUnit<TUnit1, TUnit2>, TUnit3>
    {
        /// <summary>
        /// Creates a new instance of <see cref="ICompositeUnit{TUnit1, TUnit2, TUnit3}"/> from the given units.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <param name="unit3"></param>
        /// <returns></returns>
        internal static abstract ICompositeUnit<TUnit1, TUnit2, TUnit3> CreateFrom(TUnit1 unit1, TUnit2 unit2, TUnit3 unit3);

        /// <summary>
        /// Tries to get the components of the composite unit.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <param name="unit3"></param>
        /// <returns></returns>
        public bool TryGetComponents([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2, [NotNullWhen(true)] out TUnit3? unit3);
    }

    /// <summary>
    ///     Represents a unit that is composed of other units.
    /// </summary>
    /// <typeparam name="TUnit1"></typeparam>
    /// <typeparam name="TUnit2"></typeparam>
    /// <typeparam name="TUnit3"></typeparam>
    /// <typeparam name="TUnit4"></typeparam>
    public interface ICompositeUnit<TUnit1, TUnit2, TUnit3, TUnit4> :
        //ICompositeUnit<IntermediateComposedUnit<TUnit1, TUnit2>, TUnit3, TUnit4>,
        ICompositeUnit<IntermediateComposedUnit<TUnit1, TUnit2, TUnit3>, TUnit4>
    {
        /// <summary>
        ///     Creates a new instance of <see cref="ICompositeUnit{TUnit1, TUnit2, TUnit3}" /> from the given units.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <param name="unit3"></param>
        /// <param name="unit4"></param>
        /// <returns></returns>
        internal static abstract ICompositeUnit<TUnit1, TUnit2, TUnit3, TUnit4> CreateFrom(TUnit1 unit1, TUnit2 unit2, TUnit3 unit3, TUnit4 unit4);

        /// <summary>
        /// Tries to get the components of the composite unit.
        /// </summary>
        /// <param name="unit1"></param>
        /// <param name="unit2"></param>
        /// <param name="unit3"></param>
        /// <param name="unit4"></param>
        /// <returns></returns>
        public bool TryGetComponents([NotNullWhen(true)] out TUnit1? unit1, [NotNullWhen(true)] out TUnit2? unit2, [NotNullWhen(true)] out TUnit3? unit3, [NotNullWhen(true)] out TUnit4? unit4);
    }
}
