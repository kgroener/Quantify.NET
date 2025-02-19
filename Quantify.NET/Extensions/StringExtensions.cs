using System.Linq;

namespace Quantify.NET.Extensions
{
    internal static class StringExtensions
    {
        public static string ReplaceSuperscriptNumbers(this string str)
        {
            return new string(str.Select(c => c switch
            {
                '⁰' => '0',
                '¹' => '1',
                '²' => '2',
                '³' => '3',
                '⁴' => '4',
                '⁵' => '5',
                '⁶' => '6',
                '⁷' => '7',
                '⁸' => '8',
                '⁹' => '9',
                '⁻' => '-',
                _ => c
            }).ToArray());
        }

        public static string ConvertToSuperscript(this int value)
        {
            var str = value.ToString();
            return new string(str.Select(c => c switch
            {
                '0' => '⁰',
                '1' => '¹',
                '2' => '²',
                '3' => '³',
                '4' => '⁴',
                '5' => '⁵',
                '6' => '⁶',
                '7' => '⁷',
                '8' => '⁸',
                '9' => '⁹',
                '-' => '⁻',
                _ => c
            }).ToArray());
        }
    }
}
