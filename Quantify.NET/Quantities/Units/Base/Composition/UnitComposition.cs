using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    /// <summary>
    /// Describes a single component of a <see cref="UnitComposition{TUnit}"/>.
    /// </summary>
    internal sealed class UnitCompositionComponent
    {
        private delegate bool TryParseComponent(string s, IFormatProvider? provider, [NotNullWhen(true)] out IUnit? unit);

        private readonly TryParseComponent _tryParse;
        private readonly Func<IEnumerable<IUnit>> _enumerateUnits;

        private UnitCompositionComponent(Type unitType, bool isNone, TryParseComponent tryParse, Func<IEnumerable<IUnit>> enumerateUnits)
        {
            UnitType = unitType;
            IsNone = isNone;
            _tryParse = tryParse;
            _enumerateUnits = enumerateUnits;
        }

        /// <summary>
        /// Gets the unit type of this component.
        /// </summary>
        public Type UnitType { get; }

        /// <summary>
        /// Gets whether this component is the <see cref="None"/> placeholder for an absent component.
        /// </summary>
        public bool IsNone { get; }

        /// <summary>
        /// Tries to parse a unit of this component's unit type.
        /// </summary>
        public bool TryParse(string s, IFormatProvider? provider, [NotNullWhen(true)] out IUnit? unit)
        {
            return _tryParse(s, provider, out unit);
        }

        /// <summary>
        /// Enumerates all units of this component's unit type.
        /// </summary>
        public IEnumerable<IUnit> EnumerateUnits()
        {
            return _enumerateUnits();
        }

        /// <summary>
        /// Gets the component describing <typeparamref name="TComponent"/>.
        /// </summary>
        public static UnitCompositionComponent Of<TComponent>()
            where TComponent : Unit<TComponent>, IUnitMetadata<TComponent>, ICompositeUnit<None, TComponent>
        {
            return Cache<TComponent>.Instance;
        }

        private static class Cache<TComponent>
            where TComponent : Unit<TComponent>, IUnitMetadata<TComponent>, ICompositeUnit<None, TComponent>
        {
            public static readonly UnitCompositionComponent Instance = new(
                typeof(TComponent),
                typeof(TComponent) == typeof(None),
                static (string s, IFormatProvider? provider, [NotNullWhen(true)] out IUnit? unit) =>
                {
                    if (TComponent.TryParse(s, provider, out TComponent? result))
                    {
                        unit = result;
                        return true;
                    }

                    unit = null;
                    return false;
                },
                typeof(TComponent) == typeof(None)
                    // Single-component compositions (e.g. squared, cubed or reciprocal units) use None as placeholder for the absent component
                    ? static () => [None.Unit]
                    : static () => Unit<TComponent>.EnumerateUnits());
        }
    }

    /// <summary>
    /// Describes a way <typeparamref name="TUnit"/> can be composed from other units, i.e. one of its <c>ICompositeUnit</c> implementations.
    /// </summary>
    /// <typeparam name="TUnit">The composed unit type.</typeparam>
    internal sealed class UnitComposition<TUnit>
    {
        private readonly Func<IUnit[], TUnit> _create;

        internal UnitComposition(UnitCompositionComponent[] components, Func<IUnit[], TUnit> create)
        {
            Components = components;
            _create = create;
        }

        /// <summary>
        /// Gets the components of the composition, in order.
        /// </summary>
        public UnitCompositionComponent[] Components { get; }

        /// <summary>
        /// Creates the composed unit from the given component units.
        /// </summary>
        public TUnit Create(IUnit[] components)
        {
            return _create(components);
        }
    }

    /// <summary>
    /// Factory methods for <see cref="UnitComposition{TUnit}"/>, used by generated unit code.
    /// </summary>
    internal static class UnitComposition
    {
        public static UnitComposition<TUnit> Of<TUnit, TUnit1, TUnit2>()
            where TUnit : ICompositeUnit<TUnit1, TUnit2>
            where TUnit1 : Unit<TUnit1>, IUnitMetadata<TUnit1>, ICompositeUnit<None, TUnit1>
            where TUnit2 : Unit<TUnit2>, IUnitMetadata<TUnit2>, ICompositeUnit<None, TUnit2>
        {
            return new UnitComposition<TUnit>(
                [UnitCompositionComponent.Of<TUnit1>(), UnitCompositionComponent.Of<TUnit2>()],
                static c => (TUnit)TUnit.CreateFrom((TUnit1)c[0], (TUnit2)c[1]));
        }

        public static UnitComposition<TUnit> Of<TUnit, TUnit1, TUnit2, TUnit3>()
            where TUnit : ICompositeUnit<TUnit1, TUnit2, TUnit3>
            where TUnit1 : Unit<TUnit1>, IUnitMetadata<TUnit1>, ICompositeUnit<None, TUnit1>
            where TUnit2 : Unit<TUnit2>, IUnitMetadata<TUnit2>, ICompositeUnit<None, TUnit2>
            where TUnit3 : Unit<TUnit3>, IUnitMetadata<TUnit3>, ICompositeUnit<None, TUnit3>
        {
            return new UnitComposition<TUnit>(
                [UnitCompositionComponent.Of<TUnit1>(), UnitCompositionComponent.Of<TUnit2>(), UnitCompositionComponent.Of<TUnit3>()],
                static c => (TUnit)TUnit.CreateFrom((TUnit1)c[0], (TUnit2)c[1], (TUnit3)c[2]));
        }

        public static UnitComposition<TUnit> Of<TUnit, TUnit1, TUnit2, TUnit3, TUnit4>()
            where TUnit : ICompositeUnit<TUnit1, TUnit2, TUnit3, TUnit4>
            where TUnit1 : Unit<TUnit1>, IUnitMetadata<TUnit1>, ICompositeUnit<None, TUnit1>
            where TUnit2 : Unit<TUnit2>, IUnitMetadata<TUnit2>, ICompositeUnit<None, TUnit2>
            where TUnit3 : Unit<TUnit3>, IUnitMetadata<TUnit3>, ICompositeUnit<None, TUnit3>
            where TUnit4 : Unit<TUnit4>, IUnitMetadata<TUnit4>, ICompositeUnit<None, TUnit4>
        {
            return new UnitComposition<TUnit>(
                [UnitCompositionComponent.Of<TUnit1>(), UnitCompositionComponent.Of<TUnit2>(), UnitCompositionComponent.Of<TUnit3>(), UnitCompositionComponent.Of<TUnit4>()],
                static c => (TUnit)TUnit.CreateFrom((TUnit1)c[0], (TUnit2)c[1], (TUnit3)c[2], (TUnit4)c[3]));
        }
    }
}
