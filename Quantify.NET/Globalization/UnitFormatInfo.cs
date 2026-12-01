using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;

namespace Quantify.NET.Globalization
{
    /// <summary>
    /// Provides culture-specific information for formatting units, similar to <see cref="NumberFormatInfo"/> for numbers.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Unit formatting resolves the <see cref="UnitFormatInfo"/> from the format provider: a <see cref="UnitFormatInfo"/>
    /// passed directly (or returned by <see cref="IFormatProvider.GetFormat"/>) is used as is. Otherwise the localizer
    /// registered (see <see cref="Register"/>) for the provider's <see cref="CultureInfo"/>, or for the nearest parent
    /// culture, is used (e.g. <c>nl-BE</c> falls back to <c>nl</c>). When no provider is specified, the current culture is used.
    /// </para>
    /// </remarks>
    public sealed class UnitFormatInfo : IFormatProvider
    {
        private static readonly Lock RegistrationLock = new();
        private static volatile Dictionary<string, IUnitNameLocalizer> _registrations = new(StringComparer.OrdinalIgnoreCase)
        {
        };

        /// <summary>
        /// Creates a new <see cref="UnitFormatInfo"/> that formats numbers using <paramref name="culture"/> and unit names using <paramref name="nameLocalizer"/>.
        /// </summary>
        /// <param name="culture">The culture used for everything other than unit names, such as number formatting.</param>
        /// <param name="nameLocalizer">The localizer providing the unit names.</param>
        public UnitFormatInfo(CultureInfo culture, IUnitNameLocalizer nameLocalizer)
        {
            ArgumentNullException.ThrowIfNull(culture);
            ArgumentNullException.ThrowIfNull(nameLocalizer);

            Culture = culture;
            NameLocalizer = nameLocalizer;
        }

        /// <summary>
        /// Gets the culture-independent <see cref="UnitFormatInfo"/>, which uses the default (English) unit names.
        /// </summary>
        public static UnitFormatInfo InvariantInfo { get; } = new(CultureInfo.InvariantCulture, DefaultUnitNameLocalizer.Invariant);

        /// <summary>
        /// Gets the <see cref="UnitFormatInfo"/> for the current culture.
        /// </summary>
        public static UnitFormatInfo CurrentInfo => GetInstance(CultureInfo.CurrentCulture);

        /// <summary>
        /// Gets the culture used for everything other than unit names, such as number formatting.
        /// </summary>
        public CultureInfo Culture { get; }

        /// <summary>
        /// Gets the localizer providing the unit names.
        /// </summary>
        public IUnitNameLocalizer NameLocalizer { get; }

        /// <summary>
        /// Gets the <see cref="UnitFormatInfo"/> associated with the specified format provider.
        /// </summary>
        /// <param name="provider">The format provider, or <see langword="null"/> to use the current culture.</param>
        /// <returns>The <see cref="UnitFormatInfo"/> for the format provider.</returns>
        public static UnitFormatInfo GetInstance(IFormatProvider? provider)
        {
            if (provider is UnitFormatInfo info)
            {
                return info;
            }

            if (provider?.GetFormat(typeof(UnitFormatInfo)) is UnitFormatInfo provided)
            {
                return provided;
            }

            var culture = provider as CultureInfo ?? CultureInfo.CurrentCulture;
            return culture.Name.Length == 0 ? InvariantInfo : new UnitFormatInfo(culture, ResolveNameLocalizer(culture));
        }

        /// <summary>
        /// Registers the localizer to use for unit names when formatting with the specified culture or any of its specific cultures,
        /// replacing any localizer registered for that culture, including built-in ones.
        /// </summary>
        /// <param name="culture">The culture, e.g. <c>nl</c> (also used for <c>nl-NL</c> and <c>nl-BE</c>) or <c>nl-BE</c>.</param>
        /// <param name="nameLocalizer">The localizer providing the unit names.</param>
        /// <exception cref="ArgumentException">When <paramref name="culture"/> is the invariant culture, which always uses the default unit names.</exception>
        public static void Register(CultureInfo culture, IUnitNameLocalizer nameLocalizer)
        {
            ArgumentNullException.ThrowIfNull(culture);
            ArgumentNullException.ThrowIfNull(nameLocalizer);

            if (culture.Name.Length == 0)
            {
                throw new ArgumentException("The invariant culture always uses the default unit names and cannot be localized.", nameof(culture));
            }

            lock (RegistrationLock)
            {
                _registrations = new Dictionary<string, IUnitNameLocalizer>(_registrations, StringComparer.OrdinalIgnoreCase)
                {
                    [culture.Name] = nameLocalizer
                };
            }
        }

        /// <summary>
        /// Removes the localizer registered for the specified culture.
        /// </summary>
        /// <param name="culture">The culture to remove the localizer for.</param>
        /// <returns><see langword="true"/> if a localizer was registered for the culture; otherwise <see langword="false"/>.</returns>
        public static bool Unregister(CultureInfo culture)
        {
            ArgumentNullException.ThrowIfNull(culture);

            lock (RegistrationLock)
            {
                if (!_registrations.ContainsKey(culture.Name))
                {
                    return false;
                }

                var registrations = new Dictionary<string, IUnitNameLocalizer>(_registrations, StringComparer.OrdinalIgnoreCase);
                registrations.Remove(culture.Name);
                _registrations = registrations;
                return true;
            }
        }

        /// <inheritdoc />
        public object? GetFormat(Type? formatType)
        {
            return formatType == typeof(UnitFormatInfo) ? this : Culture.GetFormat(formatType);
        }

        /// <summary>
        /// Gets the name localizer for the format provider without allocating a <see cref="UnitFormatInfo"/>.
        /// </summary>
        internal static IUnitNameLocalizer GetNameLocalizer(IFormatProvider? provider)
        {
            if (provider is UnitFormatInfo info)
            {
                return info.NameLocalizer;
            }

            if (provider?.GetFormat(typeof(UnitFormatInfo)) is UnitFormatInfo provided)
            {
                return provided.NameLocalizer;
            }

            return ResolveNameLocalizer(provider as CultureInfo ?? CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Gets the culture for the format provider without allocating a <see cref="UnitFormatInfo"/>.
        /// </summary>
        internal static CultureInfo GetCulture(IFormatProvider? provider)
        {
            return provider switch
            {
                UnitFormatInfo info => info.Culture,
                CultureInfo culture => culture,
                _ => provider?.GetFormat(typeof(UnitFormatInfo)) is UnitFormatInfo provided ? provided.Culture : CultureInfo.CurrentCulture
            };
        }

        private static IUnitNameLocalizer ResolveNameLocalizer(CultureInfo culture)
        {
            var registrations = _registrations;
            if (registrations.Count > 0)
            {
                for (var current = culture; current.Name.Length > 0; current = current.Parent)
                {
                    if (registrations.TryGetValue(current.Name, out var localizer))
                    {
                        return localizer;
                    }
                }
            }

            return DefaultUnitNameLocalizer.ForCulture(culture);
        }
    }
}
