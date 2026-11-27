using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;

namespace Quantify.NET.Numerics
{
    /// <summary>
    ///     A 128-bit rational number, stored as a reduced fraction of two <see cref="long"/> values.
    ///     Values that can not be represented exactly are approximated by the closest representable fraction.
    /// </summary>
    [DebuggerDisplay("{Numerator}/{Denominator} * 2^{Exponent}")]
    public readonly struct Rational128 : IRationalValue<Rational128, long>
    {
        private readonly Rational<long> _value;

        private Rational128(Rational<long> value)
        {
            _value = value;
        }

        /// <summary>Creates a new rational number representing <paramref name="value"/></summary>
        public Rational128(long value)
        {
            _value = new Rational<long>(value);
        }

        /// <summary>Creates a new rational number representing <paramref name="numerator"/> / <paramref name="denominator"/></summary>
        public Rational128(long numerator, long denominator)
        {
            _value = new Rational<long>(numerator, denominator);
        }

        /// <inheritdoc cref="Rational{TInt}.Numerator"/>
        public long Numerator => _value.Numerator;

        /// <inheritdoc cref="Rational{TInt}.Denominator"/>
        public long Denominator => _value.Denominator;

        /// <inheritdoc cref="Rational{TInt}.Exponent"/>
        public int Exponent => _value.Exponent;

        /// <inheritdoc />
        BigInteger IRationalValue.MaxComponent => MaxComponent;

        /// <inheritdoc />
        public static IRationalValue Create(BigInteger a, BigInteger b)
        {
            return new Rational128(Rational<long>.Create(a, b, 0));
        }

        int IRationalValue.Exponent => _value.Exponent;

        /// <summary>The underlying generic rational value</summary>
        public Rational<long> Value => _value;

        BigInteger IRationalValue.NumeratorValue => ((IRationalValue)_value).NumeratorValue;

        BigInteger IRationalValue.DenominatorValue => ((IRationalValue)_value).DenominatorValue;

        /// <inheritdoc cref="Rational{TInt}.Zero"/>
        public static Rational128 Zero => new(Rational<long>.Zero);

        /// <inheritdoc cref="Rational{TInt}.One"/>
        public static Rational128 One => new(Rational<long>.One);

        /// <inheritdoc cref="Rational{TInt}.NegativeOne"/>
        public static Rational128 NegativeOne => new(Rational<long>.NegativeOne);

        /// <inheritdoc cref="Rational{TInt}.NaN"/>
        public static Rational128 NaN => new(Rational<long>.NaN);

        /// <inheritdoc cref="Rational{TInt}.PositiveInfinity"/>
        public static Rational128 PositiveInfinity => new(Rational<long>.PositiveInfinity);

        /// <inheritdoc cref="Rational{TInt}.NegativeInfinity"/>
        public static Rational128 NegativeInfinity => new(Rational<long>.NegativeInfinity);

        /// <inheritdoc cref="Rational{TInt}.NegativeZero"/>
        public static Rational128 NegativeZero => new(Rational<long>.NegativeZero);

        /// <inheritdoc cref="Rational{TInt}.MaxComponent"/>
        public static long MaxComponent => Rational<long>.MaxComponent;

        /// <summary>
        ///   The largest representable rational number, which is ~2.590749E+325
        /// </summary>
        public static Rational128 MaxValue => new(Rational<long>.MaxValue);

        /// <summary>
        ///   The smallest representable rational number, which is ~-2.590749E+325
        /// </summary>
        public static Rational128 MinValue => new(Rational<long>.MinValue);

        /// <inheritdoc cref="Rational{TInt}.Epsilon"/>
        public static Rational128 Epsilon => new(Rational<long>.Epsilon);

        /// <inheritdoc cref="Rational{TInt}.Pi"/>
        public static Rational128 Pi => new(Rational<long>.Pi);

        /// <inheritdoc cref="Rational{TInt}.E"/>
        public static Rational128 E => new(Rational<long>.E);

        /// <inheritdoc cref="Rational{TInt}.Tau"/>
        public static Rational128 Tau => new(Rational<long>.Tau);

        static int INumberBase<Rational128>.Radix => 2;

        static Rational128 IAdditiveIdentity<Rational128, Rational128>.AdditiveIdentity => Zero;

        static Rational128 IMultiplicativeIdentity<Rational128, Rational128>.MultiplicativeIdentity => One;

        /// <summary>Converts the generic rational value to a <see cref="Rational128"/></summary>
        public static implicit operator Rational128(Rational<long> value) => new(value);

        /// <summary>Converts a <see cref="Rational128"/> to the generic rational value</summary>
        public static implicit operator Rational<long>(Rational128 value) => value._value;

        /// <summary>Converts an integer to a rational number</summary>
        public static implicit operator Rational128(long value) => new(value);

        /// <summary>Converts a double to the closest representable rational number</summary>
        public static implicit operator Rational128(double value) => new((Rational<long>)value);

        /// <summary>Converts a decimal to the closest representable rational number</summary>
        public static implicit operator Rational128(decimal value) => new((Rational<long>)value);

        /// <summary>Converts a rational number to a double</summary>
        public static explicit operator double(Rational128 value) => (double)value._value;

        /// <summary>Converts a rational number to a float</summary>
        public static explicit operator float(Rational128 value) => (float)value._value;

        /// <summary>Converts a rational number to a decimal</summary>
        public static explicit operator decimal(Rational128 value) => (decimal)value._value;

        /// <inheritdoc/>
        public static Rational128 operator +(Rational128 value) => value;

        /// <inheritdoc/>
        public static Rational128 operator -(Rational128 value) => new(-value._value);

        /// <inheritdoc/>
        public static Rational128 operator +(Rational128 left, Rational128 right) => new(left._value + right._value);

        /// <inheritdoc/>
        public static Rational128 operator -(Rational128 left, Rational128 right) => new(left._value - right._value);

        /// <inheritdoc/>
        public static Rational128 operator *(Rational128 left, Rational128 right) => new(left._value * right._value);

        /// <inheritdoc/>
        public static Rational128 operator /(Rational128 left, Rational128 right) => new(left._value / right._value);

        /// <inheritdoc/>
        public static Rational128 operator %(Rational128 left, Rational128 right) => new(left._value % right._value);

        /// <inheritdoc/>
        public static Rational128 operator ++(Rational128 value) => new(value._value + Rational<long>.One);

        /// <inheritdoc/>
        public static Rational128 operator --(Rational128 value) => new(value._value - Rational<long>.One);

        /// <inheritdoc/>
        public static bool operator ==(Rational128 left, Rational128 right) => left._value == right._value;

        /// <inheritdoc/>
        public static bool operator !=(Rational128 left, Rational128 right) => left._value != right._value;

        /// <inheritdoc/>
        public static bool operator <(Rational128 left, Rational128 right) => left._value < right._value;

        /// <inheritdoc/>
        public static bool operator >(Rational128 left, Rational128 right) => left._value > right._value;

        /// <inheritdoc/>
        public static bool operator <=(Rational128 left, Rational128 right) => left._value <= right._value;

        /// <inheritdoc/>
        public static bool operator >=(Rational128 left, Rational128 right) => left._value >= right._value;

        /// <inheritdoc/>
        public int CompareTo(Rational128 other) => _value.CompareTo(other._value);

        /// <inheritdoc/>
        public int CompareTo(object? obj)
        {
            return obj switch
            {
                null => 1,
                Rational128 other => CompareTo(other),
                _ => throw new ArgumentException($"Object must be of type {nameof(Rational128)}", nameof(obj)),
            };
        }

        /// <inheritdoc/>
        public bool Equals(Rational128 other) => _value.Equals(other._value);

        /// <inheritdoc/>
        public override bool Equals([NotNullWhen(true)] object? obj) => obj is Rational128 other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => _value.GetHashCode();

        /// <inheritdoc/>
        public static Rational128 Abs(Rational128 value) => new(Rational<long>.Abs(value._value));

        /// <inheritdoc/>
        public static bool IsCanonical(Rational128 value) => true;

        /// <inheritdoc/>
        public static bool IsComplexNumber(Rational128 value) => false;

        /// <inheritdoc/>
        public static bool IsEvenInteger(Rational128 value) => Rational<long>.IsEvenInteger(value._value);

        /// <inheritdoc/>
        public static bool IsFinite(Rational128 value) => Rational<long>.IsFinite(value._value);

        /// <inheritdoc/>
        public static bool IsImaginaryNumber(Rational128 value) => false;

        /// <inheritdoc/>
        public static bool IsInfinity(Rational128 value) => Rational<long>.IsInfinity(value._value);

        /// <inheritdoc/>
        public static bool IsInteger(Rational128 value) => Rational<long>.IsInteger(value._value);

        /// <inheritdoc/>
        public static bool IsNaN(Rational128 value) => Rational<long>.IsNaN(value._value);

        /// <inheritdoc/>
        public static bool IsNegative(Rational128 value) => Rational<long>.IsNegative(value._value);

        /// <inheritdoc/>
        public static bool IsNegativeInfinity(Rational128 value) => Rational<long>.IsNegativeInfinity(value._value);

        /// <inheritdoc/>
        public static bool IsNormal(Rational128 value) => Rational<long>.IsNormal(value._value);

        /// <inheritdoc/>
        public static bool IsOddInteger(Rational128 value) => Rational<long>.IsOddInteger(value._value);

        /// <inheritdoc/>
        public static bool IsPositive(Rational128 value) => Rational<long>.IsPositive(value._value);

        /// <inheritdoc/>
        public static bool IsPositiveInfinity(Rational128 value) => Rational<long>.IsPositiveInfinity(value._value);

        /// <inheritdoc/>
        public static bool IsRealNumber(Rational128 value) => Rational<long>.IsRealNumber(value._value);

        /// <inheritdoc/>
        public static bool IsSubnormal(Rational128 value) => Rational<long>.IsSubnormal(value._value);

        /// <inheritdoc/>
        public static bool IsZero(Rational128 value) => Rational<long>.IsZero(value._value);

        /// <inheritdoc/>
        public static Rational128 MaxMagnitude(Rational128 x, Rational128 y) => new(Rational<long>.MaxMagnitude(x._value, y._value));

        /// <inheritdoc/>
        public static Rational128 MaxMagnitudeNumber(Rational128 x, Rational128 y) => new(Rational<long>.MaxMagnitudeNumber(x._value, y._value));

        /// <inheritdoc/>
        public static Rational128 MinMagnitude(Rational128 x, Rational128 y) => new(Rational<long>.MinMagnitude(x._value, y._value));

        /// <inheritdoc/>
        public static Rational128 MinMagnitudeNumber(Rational128 x, Rational128 y) => new(Rational<long>.MinMagnitudeNumber(x._value, y._value));

        /// <inheritdoc/>
        public static Rational128 Round(Rational128 x, int digits, MidpointRounding mode) => new(Rational<long>.Round(x._value, digits, mode));

        /// <inheritdoc/>
        public static Rational128 Round(Rational128 x) => new(Rational<long>.Round(x._value));

        /// <inheritdoc/>
        public static Rational128 Round(Rational128 x, int digits) => new(Rational<long>.Round(x._value, digits));

        /// <inheritdoc/>
        public static Rational128 Round(Rational128 x, MidpointRounding mode) => new(Rational<long>.Round(x._value, mode));

        /// <inheritdoc/>
        public static Rational128 Ceiling(Rational128 x) => new(Rational<long>.Ceiling(x._value));

        /// <inheritdoc/>
        public static Rational128 Floor(Rational128 x) => new(Rational<long>.Floor(x._value));

        /// <inheritdoc/>
        public static Rational128 Truncate(Rational128 x) => new(Rational<long>.Truncate(x._value));

        int IFloatingPoint<Rational128>.GetExponentByteCount() => ((IFloatingPoint<Rational<long>>)_value).GetExponentByteCount();

        int IFloatingPoint<Rational128>.GetExponentShortestBitLength() => ((IFloatingPoint<Rational<long>>)_value).GetExponentShortestBitLength();

        int IFloatingPoint<Rational128>.GetSignificandBitLength() => ((IFloatingPoint<Rational<long>>)_value).GetSignificandBitLength();

        int IFloatingPoint<Rational128>.GetSignificandByteCount() => ((IFloatingPoint<Rational<long>>)_value).GetSignificandByteCount();

        bool IFloatingPoint<Rational128>.TryWriteExponentBigEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<long>>)_value).TryWriteExponentBigEndian(destination, out bytesWritten);

        bool IFloatingPoint<Rational128>.TryWriteExponentLittleEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<long>>)_value).TryWriteExponentLittleEndian(destination, out bytesWritten);

        bool IFloatingPoint<Rational128>.TryWriteSignificandBigEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<long>>)_value).TryWriteSignificandBigEndian(destination, out bytesWritten);

        bool IFloatingPoint<Rational128>.TryWriteSignificandLittleEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<long>>)_value).TryWriteSignificandLittleEndian(destination, out bytesWritten);

        static bool INumberBase<Rational128>.TryConvertFromChecked<TOther>(TOther value, out Rational128 result) => TryConvertFrom(value, out result);

        static bool INumberBase<Rational128>.TryConvertFromSaturating<TOther>(TOther value, out Rational128 result) => TryConvertFrom(value, out result);

        static bool INumberBase<Rational128>.TryConvertFromTruncating<TOther>(TOther value, out Rational128 result) => TryConvertFrom(value, out result);

        static bool INumberBase<Rational128>.TryConvertToChecked<TOther>(Rational128 value, [MaybeNullWhen(false)] out TOther result) => value._value.TryConvertTo(RationalConversionMode.Checked, out result);

        static bool INumberBase<Rational128>.TryConvertToSaturating<TOther>(Rational128 value, [MaybeNullWhen(false)] out TOther result) => value._value.TryConvertTo(RationalConversionMode.Saturating, out result);

        static bool INumberBase<Rational128>.TryConvertToTruncating<TOther>(Rational128 value, [MaybeNullWhen(false)] out TOther result) => value._value.TryConvertTo(RationalConversionMode.Truncating, out result);

        private static bool TryConvertFrom<TOther>(TOther value, out Rational128 result)
            where TOther : INumberBase<TOther>
        {
            var success = Rational<long>.TryConvertFrom(value, out var converted);
            result = new(converted);
            return success;
        }

        /// <summary>
        /// Converts the string representation of a rational number to its equivalent Rational128 value.
        /// </summary>
        /// <param name="s">The string to parse.</param>
        /// <returns>A Rational128 value equivalent to <paramref name="s"/>.</returns>
        public static Rational128 Parse(string s) => Parse(s, null);

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational128 Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider) => new(Rational<long>.Parse(s, style, provider));

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational128 Parse(string s, NumberStyles style, IFormatProvider? provider) => new(Rational<long>.Parse(s, style, provider));

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational128 Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => new(Rational<long>.Parse(s, provider));

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational128 Parse(string s, IFormatProvider? provider) => new(Rational<long>.Parse(s, provider));

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out Rational128 result)
        {
            var success = Rational<long>.TryParse(s, style, provider, out var parsed);
            result = new(parsed);
            return success;
        }

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, out Rational128 result)
        {
            var success = Rational<long>.TryParse(s, style, provider, out var parsed);
            result = new(parsed);
            return success;
        }

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Rational128 result) => TryParse(s, NumberStyles.Float, provider, out result);

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Rational128 result) => TryParse(s, NumberStyles.Float, provider, out result);

        /// <inheritdoc/>
        public override string ToString() => _value.ToString();

        /// <inheritdoc cref="Rational{TInt}.ToString(string?, IFormatProvider?)"/>
        public string ToString(string? format, IFormatProvider? formatProvider) => _value.ToString(format, formatProvider);

        /// <inheritdoc/>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => _value.TryFormat(destination, out charsWritten, format, provider);

         /// <inheritdoc />
        public static Rational128 Cbrt(Rational128 x) => Rational<long>.Cbrt(x._value);

        /// <inheritdoc />
        public static Rational128 Hypot(Rational128 x, Rational128 y) => Rational<long>.Hypot(x._value, y._value);

        /// <inheritdoc />
        public static Rational128 RootN(Rational128 x, int n) => Rational<long>.RootN(x._value, n);

        /// <inheritdoc />
        public static Rational128 Sqrt(Rational128 x) => Rational<long>.Sqrt(x._value);

        /// <inheritdoc />
        public static Rational128 Acos(Rational128 x) => Rational<long>.Acos(x._value);

        /// <inheritdoc />
        public static Rational128 AcosPi(Rational128 x) => Rational<long>.AcosPi(x._value);

        /// <inheritdoc />
        public static Rational128 Asin(Rational128 x) => Rational<long>.Asin(x._value);

        /// <inheritdoc />
        public static Rational128 AsinPi(Rational128 x) => Rational<long>.AsinPi(x._value);

        /// <inheritdoc />
        public static Rational128 Atan(Rational128 x) => Rational<long>.Atan(x._value);

        /// <inheritdoc />
        public static Rational128 AtanPi(Rational128 x) => Rational<long>.AtanPi(x._value);

        /// <inheritdoc />
        public static Rational128 Cos(Rational128 x) => Rational<long>.Cos(x._value);

        /// <inheritdoc />
        public static Rational128 CosPi(Rational128 x) => Rational<long>.CosPi(x._value);

        /// <inheritdoc />
        public static Rational128 Sin(Rational128 x) => Rational<long>.Sin(x._value);

        /// <inheritdoc />
        public static (Rational128 Sin, Rational128 Cos) SinCos(Rational128 x) => Rational<long>.SinCos(x._value);

        /// <inheritdoc />
        public static (Rational128 SinPi, Rational128 CosPi) SinCosPi(Rational128 x) => Rational<long>.SinCosPi(x._value);

        /// <inheritdoc />
        public static Rational128 SinPi(Rational128 x) => Rational<long>.SinPi(x._value);

        /// <inheritdoc />
        public static Rational128 Tan(Rational128 x) => Rational<long>.Tan(x._value);

        /// <inheritdoc />
        public static Rational128 TanPi(Rational128 x) => Rational<long>.TanPi(x._value);

        /// <inheritdoc />
        public static Rational128 Exp(Rational128 x) => Rational<long>.Exp(x._value);

        /// <inheritdoc />
        public static Rational128 Exp10(Rational128 x) => Rational<long>.Exp10(x._value);

        /// <inheritdoc />
        public static Rational128 Exp2(Rational128 x) => Rational<long>.Exp2(x._value);

        /// <inheritdoc />
        public static Rational128 Log(Rational128 x) => Rational<long>.Log(x._value);

        /// <inheritdoc />
        public static Rational128 Log(Rational128 x, Rational128 newBase) => Rational<long>.Log(x._value, newBase._value);

        /// <inheritdoc />
        public static Rational128 Log10(Rational128 x) => Rational<long>.Log10(x._value);

        /// <inheritdoc />
        public static Rational128 Log2(Rational128 x) => Rational<long>.Log2(x._value);

        /// <inheritdoc />
        public static Rational128 Pow(Rational128 x, Rational128 y) => Rational<long>.Pow(x._value, y._value);

        /// <inheritdoc />
        public static Rational128 Atan2(Rational128 y, Rational128 x) => Rational<long>.Atan2(y._value, x._value);

        /// <inheritdoc />
        public static Rational128 Atan2Pi(Rational128 y, Rational128 x) => Rational<long>.Atan2Pi(y._value, x._value);

        /// <inheritdoc />
        public static Rational128 BitDecrement(Rational128 x) => Rational<long>.BitDecrement(x._value);

        /// <inheritdoc />
        public static Rational128 BitIncrement(Rational128 x) => Rational<long>.BitIncrement(x._value);

        /// <inheritdoc />
        public static Rational128 FusedMultiplyAdd(Rational128 left, Rational128 right, Rational128 addend) => Rational<long>.FusedMultiplyAdd(left._value, right._value, addend._value);

        /// <inheritdoc />
        public static Rational128 Ieee754Remainder(Rational128 left, Rational128 right) => Rational<long>.Ieee754Remainder(left._value, right._value);

        /// <inheritdoc />
        public static int ILogB(Rational128 x) => Rational<long>.ILogB(x._value);

        /// <inheritdoc />
        public static Rational128 ScaleB(Rational128 x, int n) => Rational<long>.ScaleB(x._value, n);

        /// <inheritdoc />
        public static Rational128 Acosh(Rational128 x) => Rational<long>.Acosh(x._value);

        /// <inheritdoc />
        public static Rational128 Asinh(Rational128 x) => Rational<long>.Asinh(x._value);

        /// <inheritdoc />
        public static Rational128 Atanh(Rational128 x) => Rational<long>.Atanh(x._value);

        /// <inheritdoc />
        public static Rational128 Cosh(Rational128 x) => Rational<long>.Cosh(x._value);

        /// <inheritdoc />
        public static Rational128 Sinh(Rational128 x) => Rational<long>.Sinh(x._value);

        /// <inheritdoc />
        public static Rational128 Tanh(Rational128 x) => Rational<long>.Tanh(x._value);
    }
}
