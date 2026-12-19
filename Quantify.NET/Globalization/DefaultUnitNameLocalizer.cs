using System;
using System.Collections.Concurrent;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace Quantify.NET.Globalization
{
    /// <summary>
    /// The default localizer, returning the built-in English unit names, or the localized names for a specific culture. 
    /// </summary>
    public class DefaultUnitNameLocalizer : UnitNameLocalizer
    {
        private static readonly ConcurrentDictionary<string, DefaultUnitNameLocalizer> _localizers = new();

        /// <summary>
        /// Gets the culture-independent <see cref="DefaultUnitNameLocalizer"/>, which uses the default (English) unit names.
        /// </summary>
        public static DefaultUnitNameLocalizer Invariant { get; } = ForCulture(CultureInfo.InvariantCulture);

        /// <summary>
        /// Gets the <see cref="DefaultUnitNameLocalizer"/> for the specified culture, which uses the localized unit names for that culture.
        /// </summary>
        /// <param name="culture">The culture for which to get the localizer.</param>
        /// <returns>The <see cref="DefaultUnitNameLocalizer"/> for the specified culture.</returns>
        public static DefaultUnitNameLocalizer ForCulture(CultureInfo culture)
        {
            ArgumentNullException.ThrowIfNull(culture);

            if (_localizers.TryGetValue(culture.Name, out var localizer))
            {
                return localizer;
            }

            Stack<string> triedCultures = new();
            triedCultures.Push(culture.Name);
            FrozenDictionary<string, string> resources = FrozenDictionary<string, string>.Empty;
            while (!string.IsNullOrEmpty(culture.Name) && !UnitNameResources.TryLoad($"Quantify.NET.Globalization.Resources.{culture.Name}.resources", out resources))
            {
                culture = culture.Parent;

                // If we have already cached this culture, use the cached localizer and cache it for all the cultures we tried
                if (_localizers.TryGetValue(culture.Name, out localizer))
                {
                    while (triedCultures.Count > 0)
                    {
                        _localizers.TryAdd(triedCultures.Pop(), localizer);
                    }

                    return localizer;
                }

                triedCultures.Push(culture.Name);
            }

            // If we have not found a localizer for any of the cultures, create a new one for the most specific culture we could find
            var result = new DefaultUnitNameLocalizer(culture, resources);
            while (triedCultures.Count > 0)
            {
                result = _localizers.GetOrAdd(triedCultures.Pop(), result);
            }

            return result;
        }

        /// <summary>
        /// Creates a new instance of <see cref="DefaultUnitNameLocalizer"/> that loads the resources for the specified resource name.
        /// </summary>
        /// <param name="resource">The manifest resource name, e.g. <c>Quantify.NET.Globalization.Resources.en-US.resources</c>.</param>
        /// <returns>The <see cref="DefaultUnitNameLocalizer"/> for the specified resource.</returns>
        public static DefaultUnitNameLocalizer FromResource(string resource)
        {
            ArgumentNullException.ThrowIfNull(resource);

            return _localizers.GetOrAdd(resource, r => new DefaultUnitNameLocalizer(r));
        }

        /// <summary>
        /// Creates a new instance of <see cref="DefaultUnitNameLocalizer"/> that loads the resources for the specified culture.
        /// </summary>
        /// <param name="culture">The culture for which to load the resources.</param>
        /// <param name="resources">The resources for the specified culture.</param>
        /// <remarks> When the resources for the specified culture are not found, this localizer will fall back to the default (English) names.</remarks>
        private DefaultUnitNameLocalizer(CultureInfo culture, FrozenDictionary<string, string> resources)
            : this(culture.Name, resources)
        {
        }

        /// <summary>
        /// Creates a new instance of <see cref="DefaultUnitNameLocalizer"/> that loads the resources for the specified resource name.
        /// </summary>
        /// <param name="resource">The manifest resource name, e.g. <c>Quantify.NET.Globalization.Resources.en-US.resources</c>.</param>
        private DefaultUnitNameLocalizer(string resource)
            : this(resource, UnitNameResources.Load(resource))
        {
        }

        private DefaultUnitNameLocalizer(string name, FrozenDictionary<string, string> resources)
        {
            Name = name;
            Resources = resources;
            HyphenateCharacterCompounds = Resources.TryGetValue("HyphenateCharacterCompounds", out var hyphenate) ? FrozenSet.ToFrozenSet(hyphenate.Split(';'), StringComparer.Ordinal) : FrozenSet<string>.Empty;
            DefaultCompoundCharacter = Resources.TryGetValue("DefaultCompoundCharacter", out var compoundCharacter) ? compoundCharacter : " ";
            PowerPrefixSeparator = Resources.TryGetValue("PowerPrefixSeparator", out var powerPrefixSeparator) ? powerPrefixSeparator : " ";
            LowercaseCompoundTail = Resources.TryGetValue("LowercaseCompoundTail", out var lowercase) && bool.TryParse(lowercase, out var isLowercase) && isLowercase;
        }

        /// <summary>
        /// Gets the name of the culture or resource for which this localizer was created, e.g. <c>en-US</c> or <c>Quantify.NET.Globalization.Resources.en-US.resources</c>.
        /// </summary>
        public string Name { get; }

        private readonly FrozenDictionary<string, string> Resources;

        /// <summary>
        /// The set of character compounds that should be hyphenated.
        /// </summary>
        private readonly FrozenSet<string> HyphenateCharacterCompounds;

        /// <summary>
        /// The text in between consecutive single-word units in a composite name, e.g. an empty string for <c>newtonmeter</c>.
        /// </summary>
        private readonly string DefaultCompoundCharacter;

        /// <summary>
        /// The text in between a power prefix and the unit name; an empty string compounds them, e.g. <c>Quadratmeter</c>.
        /// </summary>
        private readonly string PowerPrefixSeparator;

        /// <summary>
        /// Whether the first letter of a word appended to a closed compound is lowercased, e.g. <c>Kilo</c> + <c>Meter</c> becomes <c>Kilometer</c>.
        /// </summary>
        private readonly bool LowercaseCompoundTail;

        /// <inheritdoc />
        protected override string PerWord => Resources.TryGetValue("Per", out var name) ? name : base.PerWord;

        /// <inheritdoc />
        protected override bool TryGetDeclaredName(string key, [NotNullWhen(true)] out string? name)
        {
            return Resources.TryGetValue(key, out name);
        }

        /// <inheritdoc />
        protected override string GetPrefixedName(PrefixedUnitName name)
        {
            return Compound(GetPrefixName(name.Prefix), GetName(name.Unit));
        }

        /// <inheritdoc />
        protected override string GetPrefixName(string prefix)
        {
            return Resources.TryGetValue($"Prefix.{prefix}", out var name) ? name : prefix;
        }

        /// <inheritdoc />
        /// <remarks>
        /// Uses the <c>Conditions.{conditions}</c> resource (e.g. <c>Conditions.normal</c>), in which <c>{0}</c> is replaced by the unit name,
        /// e.g. <c>{0} normal</c>. When <c>{0}</c> directly follows a word, the word and unit name are compounded, e.g. <c>Norm{0}</c> for <c>Normkubikmeter</c>.
        /// </remarks>
        protected override string GetConditionsName(ConditionsUnitName name)
        {
            if (!Resources.TryGetValue($"Conditions.{name.Conditions}", out var format))
            {
                return base.GetConditionsName(name);
            }

            var unitName = GetName(name.Unit);
            var index = format.IndexOf("{0}", StringComparison.Ordinal);
            if (index < 0)
            {
                return string.Concat(format, " ", unitName);
            }

            var before = format[..index];
            var after = format[(index + 3)..];
            var head = before.Length > 0 && !char.IsWhiteSpace(before[^1])
                ? Compound(before, unitName)
                : string.Concat(before, unitName);

            return string.Concat(head, after);
        }

        /// <inheritdoc />
        protected override string GetPowerSuffix(uint power)
        {
            if (Resources.Count == 0)
            {
                return base.GetPowerSuffix(power);
            }

            return Resources.TryGetValue($"Power{power}.Suffix", out var name)
                ? name
                : Resources.TryGetValue($"PowerN.Suffix", out var generic)
                    ? string.Format(generic, power)
                    : base.GetPowerSuffix(power);
        }

        /// <inheritdoc />
        protected override string? GetPowerPrefix(uint power)
        {
            if (Resources.Count == 0)
            {
                return base.GetPowerPrefix(power);
            }

            return Resources.TryGetValue($"Power{power}.Prefix", out var name)
                ? name
                : Resources.TryGetValue($"PowerN.Prefix", out var generic)
                    ? string.Format(generic, power)
                    : null;
        }

        /// <inheritdoc />
        protected override string GetTermName(UnitNameTerm term)
        {
            if (Resources.Count == 0)
            {
                return base.GetTermName(term);
            }

            var power = (uint)Math.Abs(term.Power);
            var unitName = GetName(term.Unit);
            if (power <= 1)
            {
                return unitName;
            }

            var unitType = term.Unit.GetType().Name;
            var powerStyle = Resources.TryGetValue($"PowerStyle.{unitType}", out var style) && Enum.TryParse<UnitNamePowerStyle>(style, out var forcedStyle)
                ? forcedStyle
                : term.PowerStyle;

            if (powerStyle == UnitNamePowerStyle.Prefix && GetPowerPrefix(power, unitType) is { } powerPrefix)
            {
                return PowerPrefixSeparator.Length == 0
                    ? Compound(powerPrefix, unitName)
                    : string.Concat(powerPrefix, PowerPrefixSeparator, unitName);
            }

            return string.Concat(unitName, " ", GetPowerSuffix(power, unitType));
        }

        private string GetPowerSuffix(uint power, string unitType)
        {
            return Resources.TryGetValue($"Power{power}.Suffix.{unitType}", out var name) ? name : GetPowerSuffix(power);
        }

        private string? GetPowerPrefix(uint power, string unitType)
        {
            return Resources.TryGetValue($"Power{power}.Prefix.{unitType}", out var name) ? name : GetPowerPrefix(power);
        }

        /// <inheritdoc />
        protected override string GetCompositeName(CompositeUnitName name)
        {
            var builder = new StringBuilder();
            string? previousWord = null;
            foreach (var term in name.Terms)
            {
                if (term.Power < 0 && term.StartsDenominatorGroup)
                {
                    Append(builder, PerWord);
                    previousWord = null;
                }

                var termName = GetTermName(term);
                var isWord = term.Power == 1 && !termName.Contains(' ', StringComparison.Ordinal);
                if (isWord && previousWord is not null)
                {
                    if (IsCompoundClash(previousWord, termName))
                    {
                        builder.Append('-').Append(DefaultCompoundCharacter).Append(termName);
                    }
                    else
                    {
                        builder.Append(DefaultCompoundCharacter).Append(DefaultCompoundCharacter.Length == 0 ? CompoundTail(termName) : termName);
                    }
                }
                else
                {
                    Append(builder, termName);
                }

                previousWord = isWord ? termName : null;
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
        /// Compounds the prefix with the name
        /// </summary>
        /// <param name="prefix"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        protected virtual string Compound(string prefix, string name)
        {
            return IsCompoundClash(prefix, name) ? string.Concat(prefix, "-", name) : string.Concat(prefix, CompoundTail(name));
        }

        /// <summary>
        /// Gets the word as it is written when appended to a closed compound, see <see cref="LowercaseCompoundTail"/>.
        /// </summary>
        private string CompoundTail(string word)
        {
            if (!LowercaseCompoundTail || word.Length == 0 || !char.IsUpper(word[0]))
            {
                return word;
            }

            return string.Create(word.Length, word, static (span, w) =>
            {
                w.AsSpan().CopyTo(span);
                span[0] = char.ToLowerInvariant(w[0]);
            });
        }

        private bool IsCompoundClash(string first, string second)
        {
            if (first.Length == 0 || second.Length == 0)
            {
                return false;
            }

            ReadOnlySpan<char> boundary = [BaseLetter(first[^1]), BaseLetter(second[0])];
            return HyphenateCharacterCompounds.GetAlternateLookup<ReadOnlySpan<char>>().Contains(boundary);

            static char BaseLetter(char c)
            {
                // Removes diacritics, e.g. 'è' becomes 'e'
                var decomposed = c.ToString().Normalize(NormalizationForm.FormD);
                return char.ToLowerInvariant(decomposed[0]);
            }
        }

        /// <inheritdoc />
        public override string ToString() => $"DefaultUnitNameLocalizer({Name})";
    }
}
