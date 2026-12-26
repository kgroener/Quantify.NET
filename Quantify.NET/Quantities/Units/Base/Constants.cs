using System;
using System.Linq;
using Quantify.NET.Quantities.Units.Base.Composition;

namespace Quantify.NET.Quantities.Units.Base
{
    internal static class Constants
    {

        public static ReadOnlySpan<char> GetPowerCharacters(bool allowAscii)
        {
            if (allowAscii)
            {
                return PowerCharacters.AsSpan();
            }
            else
            {
                return NonAsciiPowerCharacters.AsSpan();
            }
        }

        public static ReadOnlySpan<char> GetCompositionCharacters(bool allowAscii)
        {
            if (allowAscii)
            {
                return CompositionCharacters.AsSpan();
            }
            else
            {
                return NonAsciiCompositionCharacters.AsSpan();
            }
        }

        public static readonly char[] NonAsciiPowerCharacters = new[] { '⁻', '⁰', '¹', '²', '³', '⁴', '⁵', '⁶', '⁷', '⁸', '⁹' };
        public static readonly char[] AsciiPowerCharacters = new[] { '-', '^', '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };

        private static readonly char[] PowerCharacters = [.. NonAsciiPowerCharacters, .. AsciiPowerCharacters];
        public static readonly char[] NonAsciiCompositionCharacters = new[] { '·', '×' };
        public static readonly char[] AsciiCompositionCharacters = new[] { '.', '*', '/' };
        private static readonly char[] CompositionCharacters = [.. NonAsciiCompositionCharacters, .. AsciiCompositionCharacters];

        public static readonly Type NoneType = typeof(None);

        public static readonly Type[] IntermediateTypes =
        [
            typeof(IntermediateComposedUnit<,>),
            typeof(IntermediateComposedUnit<,,>),
        ];
    }
}
