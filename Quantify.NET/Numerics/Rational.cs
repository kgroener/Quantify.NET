using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;
// ReSharper disable StaticMemberInGenericType

namespace Quantify.NET.Numerics
{
    /// <summary>
    ///     Gives access to the exact value (numerator / denominator * 2^exponent) of a rational number, independent of its integer sizes
    /// </summary>
    internal interface IRationalValue
    {
        BigInteger NumeratorValue { get; }

        BigInteger DenominatorValue { get; }

        int Exponent { get; }
    }

    internal enum RationalConversionMode
    {
        Checked,
        Saturating,
        Truncating,
    }

    /// <summary>
    ///     Represents a number as a reduced fraction of two <typeparamref name="TInt"/> values, scaled by a binary exponent:
    ///     value = numerator / denominator * 2^exponent.
    /// </summary>
    /// <remarks>
    ///     <para>
    ///         Finite non-zero values are kept in a canonical form where |numerator / denominator| lies in [1, 2), similar to the
    ///         significand of a floating point number. The fraction is the closest one (with numerator and denominator at most
    ///         <c>MaxComponent</c>) to the exact value, giving maximum relative precision over the whole exponent range.
    ///     </para>
    ///     <para>
    ///         Values with an exponent above <c>MaxExponent</c> saturate to positive or negative infinity, values with an exponent
    ///         below <c>MinExponent</c> flush to zero.
    ///     </para>
    ///     <para>
    ///         Special values are encoded with a denominator of zero: 1/0 is positive infinity, -1/0 is negative infinity
    ///         and 0/0 is NaN. The default value is zero.
    ///     </para>
    /// </remarks>
    /// <typeparam name="TInt">The signed integer type used for the numerator and denominator</typeparam>
    public readonly struct Rational<TInt>
        : IFloatingPoint<Rational<TInt>>, IMinMaxValue<Rational<TInt>>, IRationalValue,
        IPowerFunctions<Rational<TInt>>, IRootFunctions<Rational<TInt>>, ITrigonometricFunctions<Rational<TInt>>, IExponentialFunctions<Rational<TInt>>, ILogarithmicFunctions<Rational<TInt>>
        where TInt : struct, IBinaryInteger<TInt>, ISignedNumber<TInt>, IMinMaxValue<TInt>
    {
        // The bit width of a single component (numerator or denominator)
        private static readonly int ComponentBitWidth = int.CreateChecked(TInt.PopCount(TInt.AllBitsSet));

        // Number of exponent bits packed into the numerator and denominator
        private static readonly int ExponentBits = ComponentBitWidth switch
        {
            8 => 4,
            16 => 6,
            32 => 8,
            64 => 11,
            _ => 15,
        };

        // Magnitude bits of each component: the numerator also holds the sign bit, both hold part of the exponent
        private static readonly int ComponentMagnitudeBits = ((2 * ComponentBitWidth) - 1 - ExponentBits) / 2;

        // Exponent bits stored above the magnitude in the numerator (below the sign bit) and in the denominator
        private static readonly int DenominatorExponentBits = ComponentBitWidth - ComponentMagnitudeBits;
        private static readonly int NumeratorExponentBits = ExponentBits - DenominatorExponentBits;

        private static readonly UInt128 WidthMask = ComponentBitWidth == 128 ? UInt128.MaxValue : (UInt128.One << ComponentBitWidth) - UInt128.One;
        private static readonly UInt128 MagnitudeMask = (UInt128.One << ComponentMagnitudeBits) - UInt128.One;

        // Stored (denominator - 1) value reserved for special values (infinity and NaN)
        private static readonly UInt128 SpecialDenominator = MagnitudeMask;

        private static readonly UInt128 MaxU = MagnitudeMask;
        private static readonly BigInteger Max = MaxU;

        // Int128 fast paths need products of two components to fit in an Int128, which only holds for components of at most 64 bits
        private static readonly bool IsWide = ComponentMagnitudeBits > 63;

        // The minimum exponent value for finite numbers. The exponent is stored with a bias of -MinExponent, so the stored exponent is always non-negative.
        private static readonly int MinExponent = -(1 << (ExponentBits - 1));

        // The maximum exponent value for finite numbers. The exponent is stored with a bias of -MinExponent, so the stored exponent is always non-negative.
        private static readonly int MaxExponent = (1 << (ExponentBits - 1)) - 1;

        // When exponents differ by more than this, the smaller operand of an addition is below the resolution of the larger one
        private static readonly int NegligibleShift = (2 * ComponentMagnitudeBits) + 4;

        // The default number of significant digits to use when formatting a rational number, based on the number of bits in the components
        private static readonly int DefaultSignificantDigits = (int)Math.Ceiling(2 * ComponentMagnitudeBits * 0.30103) + 1;

        // Layout (most to least significant bit):
        //   numerator:   [sign][exponent high bits][|numerator|]
        //   denominator: [exponent low bits][denominator - 1]
        // The exponent is stored with a bias of -MinExponent. All bits zero is 0/1 * 2^MinExponent, which is zero.
        // A stored (denominator - 1) with all magnitude bits set encodes a denominator of zero (infinity or NaN).
        private readonly TInt _numeratorBits;
        private readonly TInt _denominatorBits;

        private Rational(TInt numerator, TInt denominator, int exponent, bool _)
        {
            var negative = numerator < TInt.Zero;
            var magnitude = UInt128.CreateTruncating(TInt.Abs(numerator)) & MagnitudeMask;
            var storedDenominator = denominator == TInt.Zero ? SpecialDenominator : UInt128.CreateTruncating(denominator) - UInt128.One;

            // Zero and special values always use a zero stored exponent so equal values have equal bits
            var biased = numerator == TInt.Zero || denominator == TInt.Zero ? UInt128.Zero : (uint)(exponent - MinExponent);
            var high = biased >> DenominatorExponentBits;
            var low = biased & ((UInt128.One << DenominatorExponentBits) - UInt128.One);

            var n = (negative ? UInt128.One << (ComponentBitWidth - 1) : UInt128.Zero) | (high << ComponentMagnitudeBits) | magnitude;
            var d = (low << ComponentMagnitudeBits) | storedDenominator;

            _numeratorBits = TInt.CreateTruncating(n & WidthMask);
            _denominatorBits = TInt.CreateTruncating(d & WidthMask);
        }

        /// <summary>
        ///     Creates a new rational number representing <paramref name="value"/>
        /// </summary>
        /// <param name="value">The integer value</param>
        public Rational(TInt value)
        {
            this = Create(BigInteger.CreateChecked(value), BigInteger.One, 0);
        }

        /// <summary>
        ///     Creates a new rational number representing <paramref name="numerator"/> / <paramref name="denominator"/>
        /// </summary>
        /// <param name="numerator">The numerator</param>
        /// <param name="denominator">The denominator</param>
        public Rational(TInt numerator, TInt denominator)
        {
            this = Create(BigInteger.CreateChecked(numerator), BigInteger.CreateChecked(denominator), 0);
        }

        /// <summary>
        ///     Creates a new rational number representing <paramref name="numerator"/> / <paramref name="denominator"/> * 2^<paramref name="exponent"/>
        /// </summary>
        /// <param name="numerator">The numerator</param>
        /// <param name="denominator">The denominator</param>
        /// <param name="exponent">The binary exponent</param>
        public Rational(TInt numerator, TInt denominator, int exponent)
        {
            this = Create(BigInteger.CreateChecked(numerator), BigInteger.CreateChecked(denominator), exponent);
        }

        
        private UInt128 RawNumerator => UInt128.CreateTruncating(_numeratorBits) & WidthMask;

        private UInt128 RawDenominator => UInt128.CreateTruncating(_denominatorBits) & WidthMask;

        /// <summary>
        ///     The numerator of the canonical fraction (|numerator / denominator| is in [1, 2) for finite non-zero values)
        /// </summary>
        public TInt Numerator 
        {
            get
            {
                var raw = RawNumerator;
                var magnitude = TInt.CreateTruncating(raw & MagnitudeMask);
                return (raw >> (ComponentBitWidth - 1)) != UInt128.Zero ? -magnitude : magnitude;
            }
        }

        /// <summary>
        ///     The (non-negative) denominator of the canonical fraction. Zero for infinity and NaN.
        /// </summary>
        public TInt Denominator
        {
            get
            {
                var stored = RawDenominator & MagnitudeMask;
                return stored == SpecialDenominator ? TInt.Zero : TInt.CreateTruncating(stored + UInt128.One);
            }
        }

        /// <summary>
        ///     The binary exponent: value = numerator / denominator * 2^exponent
        /// </summary>
        public int Exponent
        {
            get
            {
                var raw = RawDenominator & MagnitudeMask;
                if ((RawNumerator & MagnitudeMask) == UInt128.Zero || raw == SpecialDenominator)
                {
                    return 0;
                }

                var high = (RawNumerator >> ComponentMagnitudeBits) & ((UInt128.One << NumeratorExponentBits) - UInt128.One);
                var low = RawDenominator >> ComponentMagnitudeBits;
                return (int)(uint)((high << DenominatorExponentBits) | low) + MinExponent;
            }
        }

        BigInteger IRationalValue.NumeratorValue => N;

        BigInteger IRationalValue.DenominatorValue => D;

        private BigInteger N => BigInteger.CreateChecked(Numerator);

        private BigInteger D => BigInteger.CreateChecked(Denominator);

        private Int128 N128 => Int128.CreateTruncating(Numerator);

        private Int128 D128 => Int128.CreateTruncating(Denominator);

        private bool IsFiniteValue => Denominator != TInt.Zero;

        #region Constants

        /// <summary>Gets the value 0</summary>
        public static Rational<TInt> Zero => default;

        /// <summary>Gets the value 1</summary>
        public static Rational<TInt> One => new(TInt.One, TInt.One, 0, true);

        /// <summary>Gets the value -1</summary>
        public static Rational<TInt> NegativeOne => new(TInt.NegativeOne, TInt.One, 0, true);

        /// <summary>Gets the value not-a-number (0/0)</summary>
        public static Rational<TInt> NaN => new(TInt.Zero, TInt.Zero, 0, true);

        /// <summary>Gets positive infinity (1/0)</summary>
        public static Rational<TInt> PositiveInfinity => new(TInt.One, TInt.Zero, 0, true);

        /// <summary>Gets negative infinity (-1/0)</summary>
        public static Rational<TInt> NegativeInfinity => new(TInt.NegativeOne, TInt.Zero, 0, true);

        /// <summary>Gets the largest finite value (the largest fraction below 2, times 2^MaxExponent)</summary>
        public static Rational<TInt> MaxValue => new(TInt.CreateTruncating(MaxU), TInt.One, MaxExponent, true);

        /// <summary>Gets the smallest finite value</summary>
        public static Rational<TInt> MinValue => -MaxValue;

        /// <summary>Gets the smallest positive value (2^MinExponent)</summary>
        public static Rational<TInt> Epsilon => new(TInt.One, TInt.One, MinExponent, true);

        /// <summary>Gets the largest numerator or denominator magnitude of the significand fraction</summary>
        public static TInt MaxComponent => TInt.CreateTruncating(MaxU);

        /// <summary>Gets the closest representable approximation of pi</summary>
        public static Rational<TInt> Pi { get; } = ParseConstant("3.1415926535897932384626433832795028841971693993751058209749445923078164062862089986280348253421170679");

        /// <summary>Gets the closest representable approximation of e</summary>
        public static Rational<TInt> E { get; } = ParseConstant("2.7182818284590452353602874713526624977572470936999595749669676277240766303535475945713821785251664274");

        /// <summary>Gets the closest representable approximation of tau (2 * pi)</summary>
        public static Rational<TInt> Tau { get; } = ParseConstant("6.2831853071795864769252867665590057683943387987502116419498891846156328125724179972560696506842341358");

        static int INumberBase<Rational<TInt>>.Radix => 2;

        static Rational<TInt> IAdditiveIdentity<Rational<TInt>, Rational<TInt>>.AdditiveIdentity => Zero;

        static Rational<TInt> IMultiplicativeIdentity<Rational<TInt>, Rational<TInt>>.MultiplicativeIdentity => One;

        #endregion

        #region Creation and approximation

        /// <summary>
        ///     Creates the closest representable value for <paramref name="numerator"/> / <paramref name="denominator"/> * 2^<paramref name="exponent"/>
        /// </summary>
        internal static Rational<TInt> Create(BigInteger numerator, BigInteger denominator, long exponent)
        {
            if (denominator.IsZero)
            {
                return numerator.Sign switch
                {
                    > 0 => PositiveInfinity,
                    < 0 => NegativeInfinity,
                    _ => NaN,
                };
            }

            if (numerator.IsZero)
            {
                return Zero;
            }

            if (denominator.Sign < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            var negative = numerator.Sign < 0;
            var p = BigInteger.Abs(numerator);
            var q = denominator;

            if (p.GetBitLength() <= 127 && q.GetBitLength() <= 127)
            {
                return Create(negative, (UInt128)p, (UInt128)q, exponent);
            }

            // Scale so that p / q lies in [1, 2)
            var shift = p.GetBitLength() - q.GetBitLength();
            if (shift >= 0 ? p < (q << (int)shift) : (p << (int)-shift) < q)
            {
                shift--;
            }

            if (shift >= 0)
            {
                q <<= (int)shift;
            }
            else
            {
                p <<= (int)-shift;
            }

            exponent += shift;

            if (exponent > MaxExponent)
            {
                return CreateAboveMaxExponent(negative, p, q, exponent);
            }

            if (exponent < MinExponent - 1)
            {
                return Zero;
            }

            var gcd = BigInteger.GreatestCommonDivisor(p, q);
            if (!gcd.IsOne)
            {
                p /= gcd;
                q /= gcd;
            }

            if (p <= Max && q <= Max)
            {
                return FinalizeCreate(negative, (UInt128)p, (UInt128)q, exponent);
            }

            var (h, k) = Approximate(p, q);
            return FinalizeCreate(negative, (UInt128)h, (UInt128)k, exponent);
        }

        private static Rational<TInt> Create(Int128 numerator, Int128 denominator, long exponent)
        {
            if (denominator == Int128.Zero)
            {
                return numerator > Int128.Zero ? PositiveInfinity : numerator < Int128.Zero ? NegativeInfinity : NaN;
            }

            if (numerator == Int128.Zero)
            {
                return Zero;
            }

            if (denominator < Int128.Zero)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            var negative = numerator < Int128.Zero;
            return Create(negative, (UInt128)(negative ? -numerator : numerator), (UInt128)denominator, exponent);
        }

        /// <summary>
        ///     Allocation free creation for non-zero magnitudes of at most 127 bits
        /// </summary>
        private static Rational<TInt> Create(bool negative, UInt128 p, UInt128 q, long exponent)
        {
            // Scale so that p / q lies in [1, 2)
            var shift = (int)UInt128.LeadingZeroCount(q) - (int)UInt128.LeadingZeroCount(p);
            if (shift >= 0 ? p < (q << shift) : (p << -shift) < q)
            {
                shift--;
            }

            if (shift >= 0)
            {
                q <<= shift;
            }
            else
            {
                p <<= -shift;
            }

            exponent += shift;

            if (exponent > MaxExponent)
            {
                return CreateAboveMaxExponent(negative, p, q, exponent);
            }

            var gcd = GreatestCommonDivisor(p, q);
            if (gcd != UInt128.One)
            {
                p /= gcd;
                q /= gcd;
            }

            if (p <= MaxU && q <= MaxU)
            {
                return FinalizeCreate(negative, p, q, exponent);
            }

            var (h, k) = Approximate(p, q);
            return FinalizeCreate(negative, h, k, exponent);
        }

        /// <summary>
        ///     Handles p / q in [1, 2) with an exponent above MaxExponent: the excess exponent is moved into the
        ///     numerator so values up to MaxValue (MaxU / 1 * 2^MaxExponent) stay finite; anything larger saturates.
        /// </summary>
        private static Rational<TInt> CreateAboveMaxExponent(bool negative, BigInteger p, BigInteger q, long exponent)
        {
            var excess = exponent - MaxExponent;
            if (excess >= ComponentMagnitudeBits)
            {
                // value >= 2^ComponentMagnitudeBits > MaxU
                return negative ? NegativeInfinity : PositiveInfinity;
            }

            p <<= (int)excess;
            if (p > Max * q)
            {
                return negative ? NegativeInfinity : PositiveInfinity;
            }

            var gcd = BigInteger.GreatestCommonDivisor(p, q);
            if (!gcd.IsOne)
            {
                p /= gcd;
                q /= gcd;
            }

            if (p > Max || q > Max)
            {
                (p, q) = Approximate(p, q);
            }

            // Construct directly: FinalizeCreate would renormalize values >= 2 and overflow the exponent
            var n = TInt.CreateTruncating((UInt128)p);
            return new(negative ? -n : n, TInt.CreateTruncating((UInt128)q), MaxExponent, true);
        }

        private static Rational<TInt> FinalizeCreate(bool negative, UInt128 numerator, UInt128 denominator, long exponent)
        {
            // The best approximation of a value just below 2 can be exactly 2/1
            if (numerator == denominator * 2)
            {
                numerator = UInt128.One;
                denominator = UInt128.One;
                exponent++;
            }

            if (exponent > MaxExponent)
            {
                return negative ? NegativeInfinity : PositiveInfinity;
            }

            if (exponent < MinExponent)
            {
                return Zero;
            }

            var n = TInt.CreateTruncating(numerator);
            return new(negative ? -n : n, TInt.CreateTruncating(denominator), (int)exponent, true);
        }

        private static UInt128 GreatestCommonDivisor(UInt128 a, UInt128 b)
        {
            if (a == UInt128.Zero)
            {
                return b;
            }

            if (b == UInt128.Zero)
            {
                return a;
            }

            // Binary GCD (Stein's algorithm), avoids the expensive 128-bit division
            var shift = (int)UInt128.TrailingZeroCount(a | b);
            a >>= (int)UInt128.TrailingZeroCount(a);
            do
            {
                b >>= (int)UInt128.TrailingZeroCount(b);
                if (a > b)
                {
                    (a, b) = (b, a);
                }

                b -= a;
            }
            while (b != UInt128.Zero);

            return a << shift;
        }

        /// <summary>
        ///     Finds the best rational approximation of p/q (with p/q in [1, 2)) for which numerator and denominator are at most
        ///     <c>TInt.MaxValue</c>, using the convergents and semi-convergents of the continued fraction expansion of p/q.
        /// </summary>
        private static (UInt128 Numerator, UInt128 Denominator) Approximate(UInt128 p, UInt128 q)
        {
            var max = MaxU;
            var x = p;
            var y = q;

            UInt128 h2 = UInt128.Zero, h1 = UInt128.One;
            UInt128 k2 = UInt128.One, k1 = UInt128.Zero;

            while (true)
            {
                var (a, remainder) = UInt128.DivRem(x, y);

                var hOverflow = h1 != UInt128.Zero && a > (max - h2) / h1;
                var kOverflow = k1 != UInt128.Zero && a > (max - k2) / k1;

                if (hOverflow || kOverflow)
                {
                    var t = UInt128.Min(h1 == UInt128.Zero ? max : (max - h2) / h1, (max - k2) / k1);

                    // A semi-convergent with t > a/2 is always closer than the previous convergent, t < a/2 never is
                    var halfA = a / 2;
                    var useSemi = t != UInt128.Zero && (t > halfA || (t == halfA && UInt128.IsEvenInteger(a)
                        && IsCloser(p, q, h2 + (t * h1), k2 + (t * k1), h1, k1)));

                    return useSemi ? (h2 + (t * h1), k2 + (t * k1)) : (h1, k1);
                }

                var h = (a * h1) + h2;
                var k = (a * k1) + k2;

                if (remainder == UInt128.Zero)
                {
                    return (h, k);
                }

                h2 = h1;
                h1 = h;
                k2 = k1;
                k1 = k;
                x = y;
                y = remainder;
            }
        }

        /// <inheritdoc cref="Approximate(UInt128, UInt128)"/>
        private static (BigInteger Numerator, BigInteger Denominator) Approximate(BigInteger p, BigInteger q)
        {
            var x = p;
            var y = q;

            BigInteger h2 = BigInteger.Zero, h1 = BigInteger.One;
            BigInteger k2 = BigInteger.One, k1 = BigInteger.Zero;

            while (true)
            {
                var a = BigInteger.DivRem(x, y, out var remainder);
                var h = (a * h1) + h2;
                var k = (a * k1) + k2;

                if (h > Max || k > Max)
                {
                    var t = BigInteger.Min(h1.IsZero ? Max : (Max - h2) / h1, (Max - k2) / k1);
                    if (t.Sign > 0)
                    {
                        var semiH = h2 + (t * h1);
                        var semiK = k2 + (t * k1);
                        if (IsCloser(p, q, semiH, semiK, h1, k1))
                        {
                            return (semiH, semiK);
                        }
                    }

                    return (h1, k1);
                }

                if (remainder.IsZero)
                {
                    return (h, k);
                }

                h2 = h1;
                h1 = h;
                k2 = k1;
                k1 = k;
                x = y;
                y = remainder;
            }
        }

        /// <summary>
        ///     Allocation free variant of <see cref="IsCloser(BigInteger, BigInteger, BigInteger, BigInteger, BigInteger, BigInteger)"/> for
        ///     (semi-)convergents of p/q, for which |p * k - h * q| never exceeds q
        /// </summary>
        private static bool IsCloser(UInt128 p, UInt128 q, UInt128 h1, UInt128 k1, UInt128 h2, UInt128 k2)
        {
            var error1 = UInt256.Multiply(AbsDifference(UInt256.Multiply(p, k1), UInt256.Multiply(h1, q)).Lo, k2);
            var error2 = UInt256.Multiply(AbsDifference(UInt256.Multiply(p, k2), UInt256.Multiply(h2, q)).Lo, k1);
            return error1 < error2;
        }

        private static UInt256 AbsDifference(UInt256 a, UInt256 b) => a >= b ? a - b : b - a;

        /// <summary>
        ///     Allocation free creation for non-zero magnitudes of at most 255 bits
        /// </summary>
        private static Rational<TInt> Create(bool negative, UInt256 p, UInt256 q, long exponent)
        {
            if (q.IsZero)
            {
                return p.IsZero ? NaN : negative ? NegativeInfinity : PositiveInfinity;
            }

            if (p.IsZero)
            {
                return Zero;
            }

            if (p.Hi == UInt128.Zero && q.Hi == UInt128.Zero && p.Lo <= (UInt128)Int128.MaxValue && q.Lo <= (UInt128)Int128.MaxValue)
            {
                return Create(negative, p.Lo, q.Lo, exponent);
            }

            // Scale so that p / q lies in [1, 2), keeping both below 2^256
            var shift = p.BitLength - q.BitLength;
            if (shift >= 0 ? p < (q << shift) : (p << -shift) < q)
            {
                shift--;
            }

            if ((shift >= 0 ? q.BitLength + shift : p.BitLength - shift) > 255)
            {
                return Create(negative ? -(BigInteger)p : (BigInteger)p, (BigInteger)q, exponent);
            }

            if (shift >= 0)
            {
                q <<= shift;
            }
            else
            {
                p <<= -shift;
            }

            exponent += shift;

            if (exponent > MaxExponent)
            {
                return CreateAboveMaxExponent(negative, (BigInteger)p, (BigInteger)q, exponent);
            }

            if (exponent < MinExponent - 1)
            {
                return Zero;
            }

            var gcd = UInt256.GreatestCommonDivisor(p, q);
            if (!gcd.IsOne)
            {
                p = UInt256.DivRem(p, gcd, out _);
                q = UInt256.DivRem(q, gcd, out _);
            }

            if (p.Hi == UInt128.Zero && q.Hi == UInt128.Zero && p.Lo <= MaxU && q.Lo <= MaxU)
            {
                return FinalizeCreate(negative, p.Lo, q.Lo, exponent);
            }

            var (h, k) = Approximate(p, q);
            return FinalizeCreate(negative, h, k, exponent);
        }

        /// <inheritdoc cref="Approximate(UInt128, UInt128)"/>
        private static (UInt128 Numerator, UInt128 Denominator) Approximate(UInt256 p, UInt256 q)
        {
            var max = MaxU;
            var x = p;
            var y = q;

            UInt128 h2 = UInt128.Zero, h1 = UInt128.One;
            UInt128 k2 = UInt128.One, k1 = UInt128.Zero;

            while (true)
            {
                var a = UInt256.DivRem(x, y, out var remainder);

                var hOverflow = h1 != UInt128.Zero && a > (UInt256)((max - h2) / h1);
                var kOverflow = k1 != UInt128.Zero && a > (UInt256)((max - k2) / k1);

                if (hOverflow || kOverflow)
                {
                    var t = UInt128.Min(h1 == UInt128.Zero ? max : (max - h2) / h1, (max - k2) / k1);
                    var halfA = a >> 1;
                    var useSemi = t != UInt128.Zero && ((UInt256)t > halfA || ((UInt256)t == halfA && (a.Lo & UInt128.One) == UInt128.Zero
                        && IsCloser((BigInteger)p, (BigInteger)q, h2 + (t * h1), k2 + (t * k1), h1, k1)));

                    return useSemi ? (h2 + (t * h1), k2 + (t * k1)) : (h1, k1);
                }

                var h = (a.Lo * h1) + h2;
                var k = (a.Lo * k1) + k2;

                if (remainder.IsZero)
                {
                    return (h, k);
                }

                h2 = h1;
                h1 = h;
                k2 = k1;
                k1 = k;
                x = y;
                y = remainder;
            }
        }

        private static bool IsCloser(BigInteger p, BigInteger q, BigInteger h1, BigInteger k1, BigInteger h2, BigInteger k2)
        {
            var error1 = BigInteger.Abs((p * k1) - (h1 * q)) * k2;
            var error2 = BigInteger.Abs((p * k2) - (h2 * q)) * k1;
            return error1 < error2;
        }

        private static Rational<TInt> FromDouble(double value)
        {
            if (double.IsNaN(value))
            {
                return NaN;
            }

            if (double.IsInfinity(value))
            {
                return value > 0 ? PositiveInfinity : NegativeInfinity;
            }

            switch (value)
            {
                case double.Pi:
                    return Pi;
                case double.E:
                    return E;
                case double.Tau:
                    return Tau;
            }

            var bits = BitConverter.DoubleToInt64Bits(value);
            var negative = bits < 0;
            var exponent = (int)((bits >> 52) & 0x7FF);
            var mantissa = bits & 0xFFFFFFFFFFFFFL;

            if (exponent == 0)
            {
                exponent = 1;
            }
            else
            {
                mantissa |= 1L << 52;
            }

            if (mantissa == 0)
            {
                return Zero;
            }

            return Create(negative, (ulong)mantissa, UInt128.One, exponent - 1075);
        }

        private static Rational<TInt> FromDecimal(decimal value)
        {
            Span<int> bits = stackalloc int[4];
            decimal.GetBits(value, bits);

            var numerator = ((UInt128)(uint)bits[2] << 64) | ((UInt128)(uint)bits[1] << 32) | (uint)bits[0];
            var scale = (bits[3] >> 16) & 0xFF;
            if (numerator == UInt128.Zero)
            {
                return Zero;
            }

            return Create(bits[3] < 0, numerator, UInt128.CreateTruncating(Pow10(scale)), 0);
        }

        /// <summary>
        ///     Gets the exact value as a (not necessarily reduced) fraction. Only valid for finite values.
        /// </summary>
        private static UInt128 Pow10(int power)
        {
            var result = UInt128.One;
            for (var i = 0; i < power; i++)
            {
                result *= 10;
            }

            return result;
        }

        private UInt128 MagnitudeU => RawNumerator & MagnitudeMask;

        private UInt128 DenominatorU => (RawDenominator & MagnitudeMask) + UInt128.One;

        private bool IsNegativeBit => (RawNumerator >> (ComponentBitWidth - 1)) != UInt128.Zero;

        /// <summary>
        ///     Gets the exact value as sign and magnitude fraction when it fits in <see cref="RationalFormatter.MaxFastBits"/> bits. Only valid for finite values.
        /// </summary>
        private bool TryToExact(out bool negative, out UInt256 numerator, out UInt256 denominator)
        {
            negative = IsNegativeBit;
            numerator = MagnitudeU;
            denominator = DenominatorU;
            var exponent = Exponent;
            if (numerator.IsZero)
            {
                return true;
            }

            if (exponent >= 0)
            {
                if (numerator.BitLength + exponent > RationalFormatter.MaxFastBits)
                {
                    return false;
                }

                numerator <<= exponent;
            }
            else
            {
                if (denominator.BitLength - exponent > RationalFormatter.MaxFastBits)
                {
                    return false;
                }

                denominator <<= -exponent;
            }

            return true;
        }

        private void ToExact(out BigInteger numerator, out BigInteger denominator)
        {
            numerator = N;
            denominator = D;
            var exponent = Exponent;
            if (exponent >= 0)
            {
                numerator <<= exponent;
            }
            else
            {
                denominator <<= -exponent;
            }
        }

        private double ToDouble()
        {
            if (this == Pi)
            {
                return double.Pi;
            }

            if (this == E)
            {
                return double.E;
            }

            if (this == Tau)
            {
                return double.Tau;
            }

            var fraction = double.CreateChecked(Numerator) / double.CreateChecked(Denominator);
            return IsFiniteValue ? Math.ScaleB(fraction, Exponent) : fraction;
        }

        private static Rational<TInt> ParseConstant(string value)
        {
            if (!TryParseDecimal(value, NumberStyles.Float, NumberFormatInfo.InvariantInfo, out var numerator, out var denominator))
            {
                throw new InvalidOperationException($"Invalid constant '{value}'");
            }

            return Create(numerator, denominator, 0);
        }

        #endregion

        #region Conversion operators

        /// <summary>Converts an integer to a rational number</summary>
        public static implicit operator Rational<TInt>(TInt value) => new(value);

        /// <summary>Converts a double to the closest representable rational number</summary>
        public static explicit operator Rational<TInt>(double value) => FromDouble(value);

        /// <summary>Converts a decimal to the closest representable rational number</summary>
        public static explicit operator Rational<TInt>(decimal value) => FromDecimal(value);

        /// <summary>Converts a rational number to a double</summary>
        public static explicit operator double(Rational<TInt> value) => value.ToDouble();

        /// <summary>Converts a rational number to a float</summary>
        public static explicit operator float(Rational<TInt> value) => (float)value.ToDouble();

        /// <summary>Converts a rational number to the closest decimal</summary>
        public static explicit operator decimal(Rational<TInt> value)
        {
            if (!value.IsFiniteValue)
            {
                throw new OverflowException();
            }

            value.ToExact(out var p, out var q);
            var negative = p.Sign < 0;
            p = BigInteger.Abs(p);

            var limit = BigInteger.One << 96;
            if (p / q >= limit)
            {
                throw new OverflowException();
            }

            for (var scale = 28; scale >= 0; scale--)
            {
                var scaled = ((p * BigInteger.Pow(10, scale) * 2) + q) / (q * 2);
                if (scaled < limit)
                {
                    var lo = (int)(uint)(scaled & uint.MaxValue);
                    var mid = (int)(uint)((scaled >> 32) & uint.MaxValue);
                    var hi = (int)(uint)(scaled >> 64);
                    return new decimal(lo, mid, hi, negative, (byte)scale);
                }
            }

            throw new OverflowException();
        }

        #endregion

        #region Arithmetic operators

        /// <inheritdoc/>
        public static Rational<TInt> operator +(Rational<TInt> value) => value;

        /// <inheritdoc/>
        public static Rational<TInt> operator -(Rational<TInt> value) => new(-value.Numerator, value.Denominator, value.Exponent, true);

        /// <inheritdoc/>
        public static Rational<TInt> operator +(Rational<TInt> left, Rational<TInt> right)
        {
            if (!left.IsFiniteValue || !right.IsFiniteValue)
            {
                return FromDouble(left.ToDouble() + right.ToDouble());
            }

            if (IsZero(left))
            {
                return right;
            }

            if (IsZero(right))
            {
                return left;
            }

            if (left.Exponent < right.Exponent)
            {
                (left, right) = (right, left);
            }

            var shift = left.Exponent - right.Exponent;
            if (shift > NegligibleShift)
            {
                return left;
            }

            // left * 2^shift + right, both scaled to the exponent of right
            if (!IsWide && (2 * ComponentMagnitudeBits) + shift + 1 <= 127)
            {
                return Create(
                    ((left.N128 * right.D128) << shift) + (right.N128 * left.D128),
                    left.D128 * right.D128,
                    right.Exponent);
            }

            if ((2 * ComponentMagnitudeBits) + shift + 1 <= 255)
            {
                var a = UInt256.Multiply(left.MagnitudeU, right.DenominatorU) << shift;
                var b = UInt256.Multiply(right.MagnitudeU, left.DenominatorU);
                var denominator = UInt256.Multiply(left.DenominatorU, right.DenominatorU);
                var leftNegative = left.IsNegativeBit;

                if (leftNegative == right.IsNegativeBit)
                {
                    return Create(leftNegative, a + b, denominator, right.Exponent);
                }

                return a >= b
                    ? Create(leftNegative, a - b, denominator, right.Exponent)
                    : Create(!leftNegative, b - a, denominator, right.Exponent);
            }

            return Create(
                ((left.N * right.D) << shift) + (right.N * left.D),
                left.D * right.D,
                right.Exponent);
        }

        /// <inheritdoc/>
        public static Rational<TInt> operator -(Rational<TInt> left, Rational<TInt> right) => left + -right;

        /// <inheritdoc/>
        public static Rational<TInt> operator *(Rational<TInt> left, Rational<TInt> right)
        {
            if (!left.IsFiniteValue || !right.IsFiniteValue)
            {
                return FromDouble(left.ToDouble() * right.ToDouble());
            }

            long exponent = left.Exponent + right.Exponent;
            return IsWide
                ? Create(left.IsNegativeBit != right.IsNegativeBit, UInt256.Multiply(left.MagnitudeU, right.MagnitudeU), UInt256.Multiply(left.DenominatorU, right.DenominatorU), exponent)
                : Create(left.N128 * right.N128, left.D128 * right.D128, exponent);
        }

        /// <inheritdoc/>
        public static Rational<TInt> operator /(Rational<TInt> left, Rational<TInt> right)
        {
            if (!left.IsFiniteValue || !right.IsFiniteValue)
            {
                return FromDouble(left.ToDouble() / right.ToDouble());
            }

            long exponent = left.Exponent - right.Exponent;
            return IsWide
                ? Create(left.IsNegativeBit != right.IsNegativeBit, UInt256.Multiply(left.MagnitudeU, right.DenominatorU), UInt256.Multiply(left.DenominatorU, right.MagnitudeU), exponent)
                : Create(left.N128 * right.D128, left.D128 * right.N128, exponent);
        }

        /// <inheritdoc/>
        public static Rational<TInt> operator %(Rational<TInt> left, Rational<TInt> right)
        {
            if (IsNaN(left) || IsNaN(right) || IsInfinity(left) || IsZero(right))
            {
                return NaN;
            }

            if (IsInfinity(right))
            {
                return left;
            }

            left.ToExact(out var p1, out var q1);
            right.ToExact(out var p2, out var q2);
            return Create(BigInteger.Remainder(p1 * q2, p2 * q1), q1 * q2, 0);
        }

        /// <inheritdoc/>
        public static Rational<TInt> operator ++(Rational<TInt> value) => value + One;

        /// <inheritdoc/>
        public static Rational<TInt> operator --(Rational<TInt> value) => value - One;

        #endregion

        #region Comparison

        /// <inheritdoc/>
        public static bool operator ==(Rational<TInt> left, Rational<TInt> right) => !IsNaN(left) && left.Equals(right);

        /// <inheritdoc/>
        public static bool operator !=(Rational<TInt> left, Rational<TInt> right) => !(left == right);

        /// <inheritdoc/>
        public static bool operator <(Rational<TInt> left, Rational<TInt> right) => !IsNaN(left) && !IsNaN(right) && left.CompareTo(right) < 0;

        /// <inheritdoc/>
        public static bool operator >(Rational<TInt> left, Rational<TInt> right) => !IsNaN(left) && !IsNaN(right) && left.CompareTo(right) > 0;

        /// <inheritdoc/>
        public static bool operator <=(Rational<TInt> left, Rational<TInt> right) => !IsNaN(left) && !IsNaN(right) && left.CompareTo(right) <= 0;

        /// <inheritdoc/>
        public static bool operator >=(Rational<TInt> left, Rational<TInt> right) => !IsNaN(left) && !IsNaN(right) && left.CompareTo(right) >= 0;

        /// <inheritdoc/>
        public int CompareTo(Rational<TInt> other)
        {
            if (IsNaN(this))
            {
                return IsNaN(other) ? 0 : -1;
            }

            if (IsNaN(other))
            {
                return 1;
            }

            var sign = TInt.Sign(Numerator);
            var otherSign = TInt.Sign(other.Numerator);
            if (sign != otherSign)
            {
                return sign.CompareTo(otherSign);
            }

            if (sign == 0)
            {
                return 0;
            }

            return sign * CompareMagnitude(other);
        }

        private int CompareMagnitude(Rational<TInt> other)
        {
            if (!IsFiniteValue || !other.IsFiniteValue)
            {
                return IsFiniteValue.CompareTo(other.IsFiniteValue) * -1;
            }

            // Canonical fractions lie in [1, 2), so the exponent decides unless equal
            var exponentCompare = Exponent.CompareTo(other.Exponent);
            if (exponentCompare != 0)
            {
                return exponentCompare;
            }

            return IsWide
                ? UInt256.Multiply(MagnitudeU, other.DenominatorU).CompareTo(UInt256.Multiply(other.MagnitudeU, DenominatorU))
                : Int128.Abs(N128 * other.D128).CompareTo(Int128.Abs(other.N128 * D128));
        }

        /// <inheritdoc/>
        public int CompareTo(object? obj)
        {
            return obj switch
            {
                null => 1,
                Rational<TInt> other => CompareTo(other),
                _ => throw new ArgumentException($"Object must be of type {nameof(Rational<TInt>)}", nameof(obj)),
            };
        }

        /// <inheritdoc/>
        public bool Equals(Rational<TInt> other) => _numeratorBits == other._numeratorBits && _denominatorBits == other._denominatorBits;

        /// <inheritdoc/>
        public override bool Equals([NotNullWhen(true)] object? obj) => obj is Rational<TInt> other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => HashCode.Combine(_numeratorBits, _denominatorBits);

        #endregion

        #region Number classification

        /// <inheritdoc/>
        public static Rational<TInt> Abs(Rational<TInt> value) => new(TInt.Abs(value.Numerator), value.Denominator, value.Exponent, true);

        /// <inheritdoc/>
        public static bool IsCanonical(Rational<TInt> value) => true;

        /// <inheritdoc/>
        public static bool IsComplexNumber(Rational<TInt> value) => false;

        /// <inheritdoc/>
        public static bool IsEvenInteger(Rational<TInt> value) => IsInteger(value) && (value.Numerator == TInt.Zero || value.IntegerTrailingExponent() >= 1);

        /// <inheritdoc/>
        public static bool IsFinite(Rational<TInt> value) => value.IsFiniteValue;

        /// <inheritdoc/>
        public static bool IsImaginaryNumber(Rational<TInt> value) => false;

        /// <inheritdoc/>
        public static bool IsInfinity(Rational<TInt> value) => !value.IsFiniteValue && value.Numerator != TInt.Zero;

        /// <inheritdoc/>
        public static bool IsInteger(Rational<TInt> value)
        {
            if (!value.IsFiniteValue)
            {
                return false;
            }

            // numerator / 2^t * 2^exponent is an integer when the (reduced) denominator is a power of two not exceeding 2^exponent
            return value.Numerator == TInt.Zero || (TInt.IsPow2(value.Denominator) && value.IntegerTrailingExponent() >= 0);
        }

        /// <inheritdoc/>
        public static bool IsNaN(Rational<TInt> value) => !value.IsFiniteValue && value.Numerator == TInt.Zero;

        /// <inheritdoc/>
        public static bool IsNegative(Rational<TInt> value) => value.Numerator < TInt.Zero;

        /// <inheritdoc/>
        public static bool IsNegativeInfinity(Rational<TInt> value) => !value.IsFiniteValue && value.Numerator < TInt.Zero;

        /// <inheritdoc/>
        public static bool IsNormal(Rational<TInt> value) => value.IsFiniteValue && value.Numerator != TInt.Zero;

        /// <inheritdoc/>
        public static bool IsOddInteger(Rational<TInt> value) => IsInteger(value) && value.Numerator != TInt.Zero && value.IntegerTrailingExponent() == 0;

        /// <inheritdoc/>
        public static bool IsPositive(Rational<TInt> value) => !IsNaN(value) && value.Numerator >= TInt.Zero;

        /// <inheritdoc/>
        public static bool IsPositiveInfinity(Rational<TInt> value) => !value.IsFiniteValue && value.Numerator > TInt.Zero;

        /// <inheritdoc/>
        public static bool IsRealNumber(Rational<TInt> value) => !IsNaN(value);

        /// <inheritdoc/>
        public static bool IsSubnormal(Rational<TInt> value) => false;

        /// <inheritdoc/>
        public static bool IsZero(Rational<TInt> value) => value.IsFiniteValue && value.Numerator == TInt.Zero;

        /// <summary>
        ///     For values with a power of two denominator 2^t: the exponent of the trailing power of two of the integer value (exponent - t)
        /// </summary>
        private int IntegerTrailingExponent() => Exponent - int.CreateTruncating(TInt.Log2(Denominator));

        /// <inheritdoc/>
        public static Rational<TInt> MaxMagnitude(Rational<TInt> x, Rational<TInt> y)
        {
            if (IsNaN(x) || IsNaN(y))
            {
                return NaN;
            }

            var compare = x.CompareMagnitude(y);
            return compare > 0 || (compare == 0 && !IsNegative(x)) ? x : y;
        }

        /// <inheritdoc/>
        public static Rational<TInt> MaxMagnitudeNumber(Rational<TInt> x, Rational<TInt> y)
        {
            if (IsNaN(x))
            {
                return y;
            }

            return IsNaN(y) ? x : MaxMagnitude(x, y);
        }

        /// <inheritdoc/>
        public static Rational<TInt> MinMagnitude(Rational<TInt> x, Rational<TInt> y)
        {
            if (IsNaN(x) || IsNaN(y))
            {
                return NaN;
            }

            var compare = x.CompareMagnitude(y);
            return compare < 0 || (compare == 0 && IsNegative(x)) ? x : y;
        }

        /// <inheritdoc/>
        public static Rational<TInt> MinMagnitudeNumber(Rational<TInt> x, Rational<TInt> y)
        {
            if (IsNaN(x))
            {
                return y;
            }

            return IsNaN(y) ? x : MinMagnitude(x, y);
        }

        #endregion

        #region Rounding

        /// <inheritdoc/>
        public static Rational<TInt> Round(Rational<TInt> x, int digits, MidpointRounding mode)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(digits);

            if (!x.IsFiniteValue || IsZero(x))
            {
                return x;
            }

            x.ToExact(out var p, out var q);
            var scale = BigInteger.Pow(10, digits);
            return Create(RoundDivide(p * scale, q, mode), scale, 0);
        }

        /// <inheritdoc/>
        public static Rational<TInt> Round(Rational<TInt> x) => Round(x, 0, MidpointRounding.ToEven);

        /// <inheritdoc/>
        public static Rational<TInt> Round(Rational<TInt> x, int digits) => Round(x, digits, MidpointRounding.ToEven);

        /// <inheritdoc/>
        public static Rational<TInt> Round(Rational<TInt> x, MidpointRounding mode) => Round(x, 0, mode);

        /// <inheritdoc/>
        public static Rational<TInt> Ceiling(Rational<TInt> x) => Round(x, 0, MidpointRounding.ToPositiveInfinity);

        /// <inheritdoc/>
        public static Rational<TInt> Floor(Rational<TInt> x) => Round(x, 0, MidpointRounding.ToNegativeInfinity);

        /// <inheritdoc/>
        public static Rational<TInt> Truncate(Rational<TInt> x) => Round(x, 0, MidpointRounding.ToZero);

        private static BigInteger RoundDivide(BigInteger p, BigInteger q, MidpointRounding mode)
        {
            var quotient = BigInteger.DivRem(p, q, out var remainder);
            if (remainder.IsZero)
            {
                return quotient;
            }

            var sign = p.Sign;
            switch (mode)
            {
                case MidpointRounding.ToZero:
                    return quotient;
                case MidpointRounding.ToNegativeInfinity:
                    return sign < 0 ? quotient - 1 : quotient;
                case MidpointRounding.ToPositiveInfinity:
                    return sign > 0 ? quotient + 1 : quotient;
                case MidpointRounding.AwayFromZero:
                case MidpointRounding.ToEven:
                    var compare = (BigInteger.Abs(remainder) * 2).CompareTo(q);
                    if (compare < 0)
                    {
                        return quotient;
                    }

                    if (compare > 0 || mode == MidpointRounding.AwayFromZero || !quotient.IsEven)
                    {
                        return quotient + sign;
                    }

                    return quotient;
                default:
                    throw new ArgumentOutOfRangeException(nameof(mode));
            }
        }

        #endregion

        #region IFloatingPoint exponent / significand

        int IFloatingPoint<Rational<TInt>>.GetExponentByteCount() => sizeof(int);

        int IFloatingPoint<Rational<TInt>>.GetExponentShortestBitLength() => ((IBinaryInteger<int>)Exponent).GetShortestBitLength();

        int IFloatingPoint<Rational<TInt>>.GetSignificandBitLength() => Numerator.GetByteCount() * 8;

        int IFloatingPoint<Rational<TInt>>.GetSignificandByteCount() => Numerator.GetByteCount();

        bool IFloatingPoint<Rational<TInt>>.TryWriteExponentBigEndian(Span<byte> destination, out int bytesWritten) => ((IBinaryInteger<int>)Exponent).TryWriteBigEndian(destination, out bytesWritten);

        bool IFloatingPoint<Rational<TInt>>.TryWriteExponentLittleEndian(Span<byte> destination, out int bytesWritten) => ((IBinaryInteger<int>)Exponent).TryWriteLittleEndian(destination, out bytesWritten);

        bool IFloatingPoint<Rational<TInt>>.TryWriteSignificandBigEndian(Span<byte> destination, out int bytesWritten) => Numerator.TryWriteBigEndian(destination, out bytesWritten);

        bool IFloatingPoint<Rational<TInt>>.TryWriteSignificandLittleEndian(Span<byte> destination, out int bytesWritten) => Numerator.TryWriteLittleEndian(destination, out bytesWritten);

        #endregion

        #region Generic conversion

        static bool INumberBase<Rational<TInt>>.TryConvertFromChecked<TOther>(TOther value, out Rational<TInt> result) => TryConvertFrom(value, out result);

        static bool INumberBase<Rational<TInt>>.TryConvertFromSaturating<TOther>(TOther value, out Rational<TInt> result) => TryConvertFrom(value, out result);

        static bool INumberBase<Rational<TInt>>.TryConvertFromTruncating<TOther>(TOther value, out Rational<TInt> result) => TryConvertFrom(value, out result);

        static bool INumberBase<Rational<TInt>>.TryConvertToChecked<TOther>(Rational<TInt> value, [MaybeNullWhen(false)] out TOther result) => value.TryConvertTo(RationalConversionMode.Checked, out result);

        static bool INumberBase<Rational<TInt>>.TryConvertToSaturating<TOther>(Rational<TInt> value, [MaybeNullWhen(false)] out TOther result) => value.TryConvertTo(RationalConversionMode.Saturating, out result);

        static bool INumberBase<Rational<TInt>>.TryConvertToTruncating<TOther>(Rational<TInt> value, [MaybeNullWhen(false)] out TOther result) => value.TryConvertTo(RationalConversionMode.Truncating, out result);

        internal static bool TryConvertFrom<TOther>(TOther value, out Rational<TInt> result)
            where TOther : INumberBase<TOther>
        {
            switch (value)
            {
                case IRationalValue rational:
                    result = Create(rational.NumeratorValue, rational.DenominatorValue, rational.DenominatorValue.IsZero ? 0 : rational.Exponent);
                    return true;
                case double d:
                    result = FromDouble(d);
                    return true;
                case float f:
                    result = FromDouble(f);
                    return true;
                case Half h:
                    result = FromDouble((double)h);
                    return true;
                case decimal m:
                    result = FromDecimal(m);
                    return true;
            }

            if (IsIntegerType<TOther>())
            {
                result = Create(BigInteger.CreateChecked(value), BigInteger.One, 0);
                return true;
            }

            result = default;
            return false;
        }

        internal bool TryConvertTo<TOther>(RationalConversionMode mode, [MaybeNullWhen(false)] out TOther result)
            where TOther : INumberBase<TOther>
        {
            if (typeof(TOther) == typeof(double))
            {
                result = (TOther)(object)ToDouble();
                return true;
            }

            if (typeof(TOther) == typeof(float))
            {
                result = (TOther)(object)(float)ToDouble();
                return true;
            }

            if (typeof(TOther) == typeof(Half))
            {
                result = (TOther)(object)(Half)ToDouble();
                return true;
            }

            if (typeof(TOther) == typeof(decimal))
            {
                if (mode != RationalConversionMode.Checked && (!IsFiniteValue || Math.Abs(ToDouble()) >= (double)decimal.MaxValue))
                {
                    result = (TOther)(object)(Numerator > TInt.Zero ? decimal.MaxValue : Numerator < TInt.Zero ? decimal.MinValue : decimal.Zero);
                    return true;
                }

                result = (TOther)(object)(decimal)this;
                return true;
            }

            if (IsIntegerType<TOther>())
            {
                if (!IsFiniteValue)
                {
                    result = mode switch
                    {
                        RationalConversionMode.Checked => TOther.CreateChecked(ToDouble()),
                        RationalConversionMode.Saturating => TOther.CreateSaturating(ToDouble()),
                        _ => TOther.CreateTruncating(ToDouble()),
                    };
                    return true;
                }

                ToExact(out var p, out var q);
                var truncated = BigInteger.Divide(p, q);
                result = mode switch
                {
                    RationalConversionMode.Checked => TOther.CreateChecked(truncated),
                    RationalConversionMode.Saturating => TOther.CreateSaturating(truncated),
                    _ => TOther.CreateTruncating(truncated),
                };
                return true;
            }

            result = default;
            return false;
        }

        private static bool IsIntegerType<TOther>()
        {
            return typeof(TOther) == typeof(sbyte)
                || typeof(TOther) == typeof(byte)
                || typeof(TOther) == typeof(short)
                || typeof(TOther) == typeof(ushort)
                || typeof(TOther) == typeof(int)
                || typeof(TOther) == typeof(uint)
                || typeof(TOther) == typeof(long)
                || typeof(TOther) == typeof(ulong)
                || typeof(TOther) == typeof(nint)
                || typeof(TOther) == typeof(nuint)
                || typeof(TOther) == typeof(Int128)
                || typeof(TOther) == typeof(UInt128)
                || typeof(TOther) == typeof(BigInteger)
                || typeof(TOther) == typeof(char);
        }

        #endregion

        #region Parsing

        /// <summary>
        ///     Parses a fraction ("n/d") or a decimal number ("1.25e-3") into the closest representable rational number
        /// </summary>
        public static Rational<TInt> Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider)
        {
            return TryParse(s, style, provider, out var result) ? result : throw new FormatException($"Invalid rational number '{s}'");
        }

        /// <inheritdoc cref="Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational<TInt> Parse(string s, NumberStyles style, IFormatProvider? provider)
        {
            ArgumentNullException.ThrowIfNull(s);
            return Parse(s.AsSpan(), style, provider);
        }

        /// <inheritdoc cref="Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational<TInt> Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => Parse(s, NumberStyles.Float, provider);

        /// <inheritdoc cref="Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational<TInt> Parse(string s, IFormatProvider? provider) => Parse(s, NumberStyles.Float, provider);

        /// <summary>
        ///     Tries to parse a fraction ("n/d") or a decimal number ("1.25e-3") into the closest representable rational number
        /// </summary>
        public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out Rational<TInt> result)
        {
            var info = NumberFormatInfo.GetInstance(provider);
            s = s.Trim();
            result = default;

            if (s.IsEmpty)
            {
                return false;
            }

            if (s.Equals(info.NaNSymbol, StringComparison.OrdinalIgnoreCase))
            {
                result = NaN;
                return true;
            }

            if (s.Equals(info.PositiveInfinitySymbol, StringComparison.OrdinalIgnoreCase))
            {
                result = PositiveInfinity;
                return true;
            }

            if (s.Equals(info.NegativeInfinitySymbol, StringComparison.OrdinalIgnoreCase))
            {
                result = NegativeInfinity;
                return true;
            }

            var slash = s.IndexOf('/');
            if (slash >= 0)
            {
                var integerStyle = style & (NumberStyles.Integer | NumberStyles.AllowThousands);
                if (!BigInteger.TryParse(s[..slash].Trim(), integerStyle, info, out var numerator)
                    || !BigInteger.TryParse(s[(slash + 1)..].Trim(), integerStyle, info, out var denominator))
                {
                    return false;
                }

                result = Create(numerator, denominator, 0);
                return true;
            }

            if (!TryParseDecimal(s, style, info, out var p, out var q))
            {
                return false;
            }

            result = Create(p, q, 0);
            return true;
        }

        /// <inheritdoc cref="TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, out Rational<TInt> result)
        {
            if (s is null)
            {
                result = default;
                return false;
            }

            return TryParse(s.AsSpan(), style, provider, out result);
        }

        /// <inheritdoc cref="TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Rational<TInt> result) => TryParse(s, NumberStyles.Float, provider, out result);

        /// <inheritdoc cref="TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Rational<TInt> result) => TryParse(s, NumberStyles.Float, provider, out result);

        private static bool TryParseDecimal(ReadOnlySpan<char> s, NumberStyles style, NumberFormatInfo info, out BigInteger numerator, out BigInteger denominator)
        {
            // 2^32767 is about 10^9864, anything beyond is out of range for every exponent type
            const int MAX_EXPONENT = 10000;

            numerator = BigInteger.Zero;
            denominator = BigInteger.One;

            var index = 0;
            var negative = false;
            if (s.StartsWith(info.NegativeSign, StringComparison.Ordinal))
            {
                negative = true;
                index = info.NegativeSign.Length;
            }
            else if (s.StartsWith(info.PositiveSign, StringComparison.Ordinal))
            {
                index = info.PositiveSign.Length;
            }

            var decimalSeparator = info.NumberDecimalSeparator;
            var groupSeparator = info.NumberGroupSeparator;
            var allowThousands = (style & NumberStyles.AllowThousands) != 0 && groupSeparator.Length > 0;
            var anyDigit = false;
            var afterPoint = false;
            var scale = 0;

            while (index < s.Length)
            {
                var c = s[index];
                if (char.IsAsciiDigit(c))
                {
                    numerator = (numerator * 10) + (c - '0');
                    if (afterPoint)
                    {
                        scale++;
                    }

                    anyDigit = true;
                    index++;
                }
                else if (!afterPoint && s[index..].StartsWith(decimalSeparator, StringComparison.Ordinal))
                {
                    afterPoint = true;
                    index += decimalSeparator.Length;
                }
                else if (!afterPoint && allowThousands && s[index..].StartsWith(groupSeparator, StringComparison.Ordinal))
                {
                    index += groupSeparator.Length;
                }
                else
                {
                    break;
                }
            }

            if (!anyDigit)
            {
                return false;
            }

            var exponent = 0;
            if (index < s.Length && (s[index] == 'e' || s[index] == 'E'))
            {
                if (!int.TryParse(s[(index + 1)..], NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out exponent))
                {
                    return false;
                }

                index = s.Length;
            }

            if (index != s.Length)
            {
                return false;
            }

            var power = (long)exponent - scale;
            if (numerator.IsZero)
            {
                return true;
            }

            if (power > MAX_EXPONENT)
            {
                denominator = BigInteger.Zero;
            }
            else if (power < -MAX_EXPONENT - scale)
            {
                numerator = BigInteger.Zero;
                return true;
            }
            else if (power >= 0)
            {
                numerator *= BigInteger.Pow(10, (int)power);
            }
            else
            {
                denominator = BigInteger.Pow(10, (int)-power);
            }

            if (negative)
            {
                numerator = -numerator;
            }

            return true;
        }

        #endregion

        #region Formatting

        /// <inheritdoc/>
        public override string ToString() => ToString(null, CultureInfo.CurrentCulture);

        private const int StackFormatLength = 512;

        /// <summary>
        ///     Formats the rational number. A null, empty or "R" format returns the exact value as a reduced fraction ("p/q").
        ///     The standard formats F, N, P, E and G (with optional precision, e.g. "F40") are calculated exactly from the fraction,
        ///     so any precision is supported. "G" without precision uses enough significant digits to distinguish all representable values.
        /// </summary>
        public string ToString(string? format, IFormatProvider? formatProvider)
        {
            var info = NumberFormatInfo.GetInstance(formatProvider);

            if (IsNaN(this))
            {
                return info.NaNSymbol;
            }

            if (IsPositiveInfinity(this))
            {
                return info.PositiveInfinitySymbol;
            }

            if (IsNegativeInfinity(this))
            {
                return info.NegativeInfinitySymbol;
            }

            if (TryToExact(out _, out _, out _))
            {
                Span<char> buffer = stackalloc char[StackFormatLength];
                if (TryFormat(buffer, out var written, format, formatProvider))
                {
                    return new string(buffer[..written]);
                }
            }

            ToExact(out var p, out var q);

            if (string.IsNullOrEmpty(format) || format is "R" or "r")
            {
                var gcd = BigInteger.GreatestCommonDivisor(p, q);
                if (!gcd.IsOne && !gcd.IsZero)
                {
                    p /= gcd;
                    q /= gcd;
                }

                var numerator = p.ToString(info);
                return q.IsOne ? numerator : $"{numerator}/{q.ToString(info)}";
            }

            return RationalBigFormatter.Format(p, q, format, info, DefaultSignificantDigits);
        }

        /// <inheritdoc/>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider)
        {
            var info = NumberFormatInfo.GetInstance(provider);
            if (IsFiniteValue && TryToExact(out var negative, out var p, out var q))
            {
                return format.IsEmpty || format is "R" or "r"
                    ? RationalFormatter.TryFormatFraction(negative, p, q, info, destination, out charsWritten)
                    : RationalFormatter.TryFormat(negative, p, q, format, info, DefaultSignificantDigits, destination, out charsWritten);
            }

            var formatted = ToString(format.IsEmpty ? null : format.ToString(), provider);
            if (formatted.TryCopyTo(destination))
            {
                charsWritten = formatted.Length;
                return true;
            }

            charsWritten = 0;
            return false;
        }

        #endregion

        #region Logarithmic and exponential functions
        /// <inheritdoc/>
        public static Rational<TInt> Log(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> Log(Rational<TInt> x, Rational<TInt> newBase)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> Log10(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> Log2(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> Exp(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> Exp10(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> Exp2(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Trigonometric functions

        /// <inheritdoc/>
        public static Rational<TInt> Acos(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> AcosPi(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> Asin(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> AsinPi(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> Atan(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> AtanPi(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> Cos(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> CosPi(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> Sin(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static (Rational<TInt> Sin, Rational<TInt> Cos) SinCos(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static (Rational<TInt> SinPi, Rational<TInt> CosPi) SinCosPi(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> SinPi(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> Tan(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> TanPi(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        #endregion

        #region Power and root functions
        /// <inheritdoc/>
        public static Rational<TInt> Cbrt(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> Hypot(Rational<TInt> x, Rational<TInt> y)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> RootN(Rational<TInt> x, int n)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> Sqrt(Rational<TInt> x)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc/>
        public static Rational<TInt> Pow(Rational<TInt> x, Rational<TInt> y)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
