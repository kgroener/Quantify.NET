using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Globalization
{
    /// <summary>
    /// Base class for unit name localizers that build names from the structure of a unit (<see cref="IUnit.NameParts"/>),
    /// so prefixed and composite units are localized automatically from their parts.
    /// </summary>
    /// <remarks>
    /// Without overrides this produces the default English names. Override <see cref="TryGetDeclaredName"/> to translate
    /// declared units, <see cref="GetPrefixName"/> to translate prefixes, <see cref="GetConditionsName"/> to translate units at
    /// reference conditions, and the composite hooks
    /// (<see cref="PerWord"/>, <see cref="GetPowerSuffix"/>, <see cref="GetPowerPrefix"/>, <see cref="GetTermName"/> or
    /// <see cref="GetCompositeName"/>) to change the grammar of composed units. See <see cref="DefaultUnitNameLocalizer"/> for an example.
    /// </remarks>
    public abstract class UnitNameLocalizer : IUnitNameLocalizer
    {
        /// <inheritdoc />
        public virtual string GetName(IUnit unit)
        {
            ArgumentNullException.ThrowIfNull(unit);

            return unit.NameParts switch
            {
                SimpleUnitName simple => GetSimpleName(simple),
                PrefixedUnitName prefixed => GetPrefixedName(prefixed),
                CompositeUnitName composite => GetCompositeName(composite),
                ConditionsUnitName conditions => GetConditionsName(conditions),
                _ => unit.Name
            };
        }

        /// <summary>
        /// Gets the name of a declared or custom unit. Uses <see cref="TryGetDeclaredName"/> for declared units and
        /// falls back to the default (English) name.
        /// </summary>
        protected virtual string GetSimpleName(SimpleUnitName name)
        {
            return name.Key is not null && TryGetDeclaredName(name.Key, out var localizedName) ? localizedName : name.Name;
        }

        /// <summary>
        /// Tries to get the localized name of a declared unit.
        /// </summary>
        /// <param name="key">The key of the declared unit, e.g. <c>LengthUnit.Meter</c>. See <see cref="SimpleUnitName.Key"/>.</param>
        /// <param name="name">The localized name.</param>
        /// <returns><see langword="true"/> when a localized name is available.</returns>
        protected virtual bool TryGetDeclaredName(string key, [NotNullWhen(true)] out string? name)
        {
            name = null;
            return false;
        }

        /// <summary>
        /// Gets the name of a prefixed unit, by default the prefix directly followed by the unit name.
        /// </summary>
        protected virtual string GetPrefixedName(PrefixedUnitName name)
        {
            return string.Concat(GetPrefixName(name.Prefix), GetName(name.Unit));
        }

        /// <summary>
        /// Gets the localized name of a metric or binary prefix.
        /// </summary>
        /// <param name="prefix">The English prefix name, e.g. <c>kilo</c> or <c>kibi</c>.</param>
        protected virtual string GetPrefixName(string prefix)
        {
            return prefix;
        }

        /// <summary>
        /// Gets the name of a unit at reference conditions, by default the conditions followed by the unit name, e.g. <c>normal cubic meter</c>.
        /// </summary>
        protected virtual string GetConditionsName(ConditionsUnitName name)
        {
            return string.Concat(name.Conditions, " ", GetName(name.Unit));
        }

        /// <summary>
        /// The word introducing the denominator of a composite unit.
        /// </summary>
        protected virtual string PerWord => "per";

        /// <summary>
        /// Gets the word(s) written after a unit raised to the given (positive) power, e.g. <c>squared</c>.
        /// </summary>
        /// <param name="power">The absolute power, greater than 1.</param>
        protected virtual string GetPowerSuffix(uint power)
        {
            return power switch
            {
                2 => "squared",
                3 => "cubed",
                4 => "to the fourth power",
                5 => "to the fifth power",
                6 => "to the sixth power",
                7 => "to the seventh power",
                _ => string.Create(CultureInfo.InvariantCulture, $"to the power of {power}")
            };
        }

        /// <summary>
        /// Gets the word written before a unit raised to the given (positive) power, e.g. <c>cubic</c>, for terms using
        /// <see cref="UnitNamePowerStyle.Prefix"/>. Return <see langword="null"/> to write the power as suffix instead.
        /// </summary>
        /// <param name="power">The absolute power, greater than 1.</param>
        protected virtual string? GetPowerPrefix(uint power)
        {
            return power switch
            {
                2 => "square",
                3 => "cubic",
                _ => null
            };
        }

        /// <summary>
        /// Gets the name of a composite unit by joining the names of its terms (see <see cref="GetTermName"/>) with spaces,
        /// writing <see cref="PerWord"/> before each denominator group.
        /// </summary>
        protected virtual string GetCompositeName(CompositeUnitName name)
        {
            var builder = new StringBuilder();
            foreach (var term in name.Terms)
            {
                if (term.Power < 0 && term.StartsDenominatorGroup)
                {
                    Append(builder, PerWord);
                }

                Append(builder, GetTermName(term));
            }

            return builder.ToString();

            static void Append(StringBuilder builder, string value)
            {
                if (builder.Length > 0)
                {
                    builder.Append(' ');
                }

                builder.Append(value);
            }
        }

        /// <summary>
        /// Gets the name of a single term of a composite unit including its power, e.g. <c>second squared</c> or <c>cubic meter</c>,
        /// but without <see cref="PerWord"/>.
        /// </summary>
        protected virtual string GetTermName(UnitNameTerm term)
        {
            var power = (uint)Math.Abs(term.Power);
            var unitName = GetName(term.Unit);
            if (power <= 1)
            {
                return unitName;
            }

            if (term.PowerStyle == UnitNamePowerStyle.Prefix && GetPowerPrefix(power) is { } powerPrefix)
            {
                return string.Concat(powerPrefix, " ", unitName);
            }

            return string.Concat(unitName, " ", GetPowerSuffix(power));
        }

        internal string ComposeName(CompositeUnitName name)
        {
            return GetCompositeName(name);
        }
    }
}
