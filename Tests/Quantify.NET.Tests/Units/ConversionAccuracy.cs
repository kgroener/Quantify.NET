using System;
using System.Numerics;

namespace Quantify.NET.Tests.Units
{
    /// <summary>
    ///     Helpers to measure the accuracy of double conversions against an exact (BigInteger based) reference.
    /// </summary>
    internal static class ConversionAccuracy
    {
        private static (BigInteger Mantissa, int Exponent) Decompose(double value)
        {
            var bits = BitConverter.DoubleToInt64Bits(value);
            var exponentBits = (int)((bits >> 52) & 0x7FF);
            var mantissa = bits & 0xFFFFFFFFFFFFFL;
            if (exponentBits == 0)
            {
                exponentBits = 1;
            }
            else
            {
                mantissa |= 1L << 52;
            }

            return (bits < 0 ? -mantissa : mantissa, exponentBits - 1075);
        }

        /// <summary>
        ///     Size of one unit in the last place of <paramref name="value"/>.
        /// </summary>
        public static double Ulp(double value)
        {
            value = Math.Abs(value);
            return Math.BitIncrement(value) - value;
        }

        /// <summary>
        ///     The error of <paramref name="actual"/> relative to the exact result of
        ///     <c>value * fromFactor / toFactor</c> (using the exact binary values of the doubles), expressed in ULPs of the actual value.
        /// </summary>
        public static double ErrorInUlps(double actual, double value, double fromFactor, double toFactor)
        {
            var (ma, ea) = Decompose(actual);
            var (mv, ev) = Decompose(value);
            var (mf, ef) = Decompose(fromFactor);
            var (mt, et) = Decompose(toFactor);

            // exact = (mv * mf / mt) * 2^(ev + ef - et); actual = ma * 2^ea
            // both sides are multiplied by mt to avoid division
            var exactExponent = ev + ef - et;
            var common = Math.Min(ea, exactExponent);

            var scaledActual = (ma * mt) << (ea - common);
            var scaledExact = (mv * mf) << (exactExponent - common);
            var difference = BigInteger.Abs(scaledActual - scaledExact);

            var ulp = BigInteger.Abs(mt) << (ea - common);
            const int shift = 30;
            var ratio = BigInteger.Divide(difference << shift, ulp);
            return (double)ratio / (1L << shift);
        }
    }
}
