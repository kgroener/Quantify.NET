using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Quantities.Base
{
    internal static class ArithmeticHelper
    {
        /// <summary>
        /// Converts the given value in the given unit to the SI base unit.
        /// </summary>
        public static double ToSI<TUnit>(this TUnit unit, double value)
            where TUnit : Unit<TUnit, double>, IUnitMetadata<TUnit>, ICompositeUnit<None, TUnit>
        {
            return unit.Convert(value, TUnit.SIBaseUnit);
        }

        /// <summary>
        /// Aligns a kinematic quantity (composed of length and time) with a time quantity, so both use the same time unit.
        /// Falls back to SI base units when the kinematic unit can not be decomposed.
        /// </summary>
        public static (double Value, double Time, LengthUnit LengthUnit, TimeUnit TimeUnit) AlignKinematic<TUnit>(double value, TUnit unit, Time time)
            where TUnit : Unit<TUnit, double>, IUnitMetadata<TUnit>, ICompositeUnit<None, TUnit>, ICompositeUnit<LengthUnit, TimeUnit>
        {
            if (((ICompositeUnit<LengthUnit, TimeUnit>)unit).TryGetComponents(out LengthUnit? lengthUnit, out TimeUnit? timeUnit))
            {
                return (value, time.ConvertTo(timeUnit).Value, lengthUnit, timeUnit);
            }

            return (unit.ToSI(value), time.ConvertTo(TimeUnit.SIBaseUnit).Value, LengthUnit.SIBaseUnit, TimeUnit.SIBaseUnit);
        }

        /// <summary>
        /// Aligns two kinematic quantities (composed of length and time), so both use the same length and time unit.
        /// Falls back to SI base units when the units can not be decomposed.
        /// </summary>
        public static (double Left, double Right, TimeUnit TimeUnit) AlignKinematic<TLeftUnit, TRightUnit>(double left, TLeftUnit leftUnit, double right, TRightUnit rightUnit)
            where TLeftUnit : Unit<TLeftUnit, double>, IUnitMetadata<TLeftUnit>, ICompositeUnit<None, TLeftUnit>, ICompositeUnit<LengthUnit, TimeUnit>
            where TRightUnit : Unit<TRightUnit, double>, IUnitMetadata<TRightUnit>, ICompositeUnit<None, TRightUnit>, ICompositeUnit<LengthUnit, TimeUnit>
        {
            if (((ICompositeUnit<LengthUnit, TimeUnit>)leftUnit).TryGetComponents(out LengthUnit? l1, out TimeUnit? t1) &&
                ((ICompositeUnit<LengthUnit, TimeUnit>)rightUnit).TryGetComponents(out LengthUnit? l2, out TimeUnit? t2) &&
                l1 == l2 && t1 == t2)
            {
                return (left, right, t1);
            }

            return (leftUnit.ToSI(left), rightUnit.ToSI(right), TimeUnit.SIBaseUnit);
        }
    }
}
