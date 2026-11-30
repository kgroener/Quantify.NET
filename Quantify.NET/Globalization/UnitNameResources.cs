using System.Collections;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Resources;

namespace Quantify.NET.Globalization
{
    /// <summary>
    /// Loads localized unit names from resources embedded in this assembly.
    /// </summary>
    /// <remarks>
    /// The names are embedded in the main assembly instead of satellite assemblies, so they are always available,
    /// even when an application only publishes the satellite assemblies of some languages.
    /// </remarks>
    internal static class UnitNameResources
    {
        /// <summary>
        /// Loads the names from a compiled resx file, keyed by <see cref="SimpleUnitName.Key"/>.
        /// </summary>
        /// <param name="resourceName">The manifest resource name, e.g. <c>Quantify.NET.Globalization.Resources.DutchUnitNames.resources</c>.</param>
        public static FrozenDictionary<string, string> Load(string resourceName)
        {
            using var stream = typeof(UnitNameResources).Assembly.GetManifestResourceStream(resourceName)
                ?? throw new MissingManifestResourceException($"The resource '{resourceName}' was not found.");
            using var reader = new ResourceReader(stream);

            var names = new Dictionary<string, string>();
            foreach (DictionaryEntry entry in reader)
            {
                if (entry.Value is string name)
                {
                    names[(string)entry.Key] = name;
                }
            }

            return names.ToFrozenDictionary();
        }

        public static bool TryLoad(string resourceName, out FrozenDictionary<string, string> resources)
        {
            using var stream = typeof(UnitNameResources).Assembly.GetManifestResourceStream(resourceName);
            if (stream is null)
            {
                resources = FrozenDictionary<string, string>.Empty;
                return false;
            }

            using var reader = new ResourceReader(stream);

            var names = new Dictionary<string, string>();
            foreach (DictionaryEntry entry in reader)
            {
                if (entry.Value is string name)
                {
                    names[(string)entry.Key] = name;
                }
            }

            resources = names.ToFrozenDictionary();
            return true;
        }
    }
}
