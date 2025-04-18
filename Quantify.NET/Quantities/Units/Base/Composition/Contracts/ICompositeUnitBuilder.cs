namespace Quantify.NET.Quantities.Units.Base.Composition.Contracts
{
    /// <summary>
    /// Represents a builder for a composite unit.
    /// </summary>
    /// <typeparam name="TSelf"></typeparam>
    /// <typeparam name="TUnit1"></typeparam>
    /// <typeparam name="TUnit2"></typeparam>
    public interface ICompositeUnitBuilder<out TSelf, in TUnit1, TUnit2>
        where TSelf : ICompositeUnitBuilder<TSelf, TUnit1, TUnit2>
    {
        /// <summary>
        /// Creates a new instance of the composite unit from the given units.
        /// </summary>
        /// <param name="unit1"></param>
        /// <returns></returns>
        internal static abstract TSelf Create(TUnit1 unit1);

        /// <summary>
        /// Implicitly creates a new instance of the composite unit builder from the given unit.
        /// </summary>
        /// <param name="unit"></param>
        public static abstract implicit operator TSelf(TUnit1 unit);

    }

    /// <summary>
    /// Represents a builder for a composite unit.
    /// </summary>
    /// <typeparam name="TSelf"></typeparam>
    /// <typeparam name="TUnit1"></typeparam>
    /// <typeparam name="TUnit2"></typeparam>
    /// <typeparam name="TUnit3"></typeparam>
    public interface ICompositeUnitBuilder<out TSelf, TUnit1, TUnit2, TUnit3> : 
        ICompositeUnitBuilder<TSelf, IntermediateComposedUnit<TUnit1, TUnit2>, TUnit3>,
        ICompositeUnit<TUnit1, TUnit2>
        where TSelf : ICompositeUnitBuilder<TSelf, TUnit1, TUnit2, TUnit3>
    {

    }

    /// <summary>
    ///     Represents a builder for a composite unit.
    /// </summary>
    /// <typeparam name="TSelf"></typeparam>
    /// <typeparam name="TUnit1"></typeparam>
    /// <typeparam name="TUnit2"></typeparam>
    /// <typeparam name="TUnit3"></typeparam>
    /// <typeparam name="TUnit4"></typeparam>
    public interface ICompositeUnitBuilder<out TSelf, TUnit1, TUnit2, TUnit3, TUnit4> :
        ICompositeUnitBuilder<TSelf, IntermediateComposedUnit<TUnit1, TUnit2, TUnit3>, TUnit4>,
        ICompositeUnit<TUnit1, TUnit2, TUnit3>
        where TSelf : ICompositeUnitBuilder<TSelf, TUnit1, TUnit2, TUnit3, TUnit4>
    {
    }
}
