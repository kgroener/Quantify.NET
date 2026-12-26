using Quantify.NET.Parsing;
using System;
using System.Collections.Generic;

namespace Quantify.NET.Quantities.Units.Base
{
    /// <summary>
    /// Remembers which texts could not be parsed as which unit type during one top-level parse on the current thread.
    /// Parsing a composite unit recursively parses every split of the input as every component type, so without it the same
    /// sub-parses are repeated exponentially often for long input that is not a unit (e.g. "custom00252cac7ae44e·s⁶", where the
    /// ASCII notation turns every digit group into an exponent). The failures are forgotten when the outermost parse completes,
    /// so units registered afterwards are taken into account by the next parse.
    /// </summary>
    internal readonly struct UnitParseScope : IDisposable
    {
        [ThreadStatic]
        private static int _depth;

        [ThreadStatic]
        private static Dictionary<(Type UnitType, IFormatProvider? Provider, ParsingOptions Options), HashSet<string>>? _failures;

        /// <summary>
        /// Enters a (possibly nested) parse scope; failures are remembered until the outermost scope is disposed.
        /// </summary>
        public static UnitParseScope Enter()
        {
            _depth++;
            return default;
        }

        public static bool HasFailed(Type unitType, ReadOnlySpan<char> text, IFormatProvider? provider, ParsingOptions options)
        {
            return _failures is { } failures
                && failures.TryGetValue((unitType, provider, options), out HashSet<string>? texts)
                && texts.GetAlternateLookup<ReadOnlySpan<char>>().Contains(text);
        }

        public static void AddFailure(Type unitType, string text, IFormatProvider? provider, ParsingOptions options)
        {
            if (_depth == 0)
            {
                return;
            }

            _failures ??= new();
            if (!_failures.TryGetValue((unitType, provider, options), out HashSet<string>? texts))
            {
                texts = new HashSet<string>(StringComparer.Ordinal);
                _failures.Add((unitType, provider, options), texts);
            }

            texts.Add(text);
        }

        public void Dispose()
        {
            if (--_depth == 0)
            {
                _failures = null;
            }
        }
    }
}
