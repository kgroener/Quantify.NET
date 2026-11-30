using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Frequency is the number of occurrences of a repeating event per unit of time.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record FrequencyUnit : ICompositeUnit<None, TimeUnit>
    {
        /// <summary>
        /// Starts creating a new frequency unit
        /// </summary>
        public static TimeUnit.CompositeUnitBuilder<None, FrequencyUnit> Per { get; } = TimeUnit.CompositeUnitBuilder<None, FrequencyUnit>.Create(None.SIBaseUnit);

        /// <summary>
        /// The cylce per second unit is a unit of frequency equal to 1 hertz.
        /// </summary>
        public static FrequencyUnit CyclePerSecond { get; } = new("cps", "cycle per second", 1, false);

        /// <summary>
        /// The hertz is the SI unit of frequency, where 1 hertz is equal to 1 occurrence per second.
        /// </summary>
        [Prefixable]
        public static FrequencyUnit Hertz { get; } = new("Hz", "hertz", 1, true);

        /// <summary>
        /// The revolutions per minute unit is a unit of frequency equal to 1/60 hertz.
        /// </summary>
        public static FrequencyUnit RevolutionsPerMinute { get; } = new("rpm", "revolutions per minute", new Rational128(1, 60), false);

        /// <inheritdoc />
        public static FrequencyUnit SIBaseUnit { get; } = Per.Second;
        /// <inheritdoc />
        public static FrequencyUnit BaseUnit { get; } = Hertz;
        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(-1);

        static ICompositeUnit<None, TimeUnit> ICompositeUnit<None, TimeUnit>.CreateFrom(None unit1, TimeUnit unit2)
        {
            return CreateFrom(unit2);
        }

        bool ICompositeUnit<None, TimeUnit>.TryGetComponents([NotNullWhen(true)] out None? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents(out unit1, out unit2);
        }

        /// <inheritdoc />
        public bool TryGetTimeComponent([NotNullWhen(true)] out TimeUnit? time)
        {
            if (TryGetComponents(out None? _, out time))
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// Creates a new frequency unit from the specified time unit.
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static FrequencyUnit CreateFrom(TimeUnit time)
        {
            var abbreviation = $"{time.Abbreviation}⁻¹";
            return GetOrAdd(abbreviation, abr => UnitName.Per(time).Build(unitName => new FrequencyUnit(abr, unitName, 1 / time.FactorToBase, false)));
        }
    }
}