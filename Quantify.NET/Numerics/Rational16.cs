using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;

namespace Quantify.NET.Numerics
{
    /// <summary>
    ///     A 16-bit rational number, stored as a reduced fraction of two <see cref="sbyte"/> values.
    ///     Values that can not be represented exactly are approximated by the closest representable fraction.
    /// </summary>
    [DebuggerDisplay("{Numerator}/{Denominator} * 2^{Exponent}")]
    public readonly struct Rational16 : IRationalValue<Rational16, sbyte>
    {
        private readonly Rational<sbyte> _value;

        private Rational16(Rational<sbyte> value)
        {
            _value = value;
        }

        /// <summary>Creates a new rational number representing <paramref name="value"/></summary>
        public Rational16(sbyte value)
        {
            _value = new Rational<sbyte>(value);
        }

        /// <summary>Creates a new rational number representing <paramref name="numerator"/> / <paramref name="denominator"/></summary>
        public Rational16(sbyte numerator, sbyte denominator)
        {
            _value = new Rational<sbyte>(numerator, denominator);
        }

        /// <inheritdoc cref="Rational{TInt}.Numerator"/>
        public sbyte Numerator => _value.Numerator;

        /// <inheritdoc cref="Rational{TInt}.Denominator"/>
        public sbyte Denominator => _value.Denominator;

        /// <inheritdoc cref="Rational{TInt}.Exponent"/>
        public int Exponent => _value.Exponent;

        /// <inheritdoc />
        BigInteger IRationalValue.MaxComponent => MaxComponent;

        /// <inheritdoc />
        public static IRationalValue Create(BigInteger a, BigInteger b)
        {
            return new Rational16(Rational<sbyte>.Create(a, b, 0));
        }

        int IRationalValue.Exponent => _value.Exponent;

        /// <summary>The underlying generic rational value</summary>
        public Rational<sbyte> Value => _value;

        BigInteger IRationalValue.NumeratorValue => ((IRationalValue)_value).NumeratorValue;

        BigInteger IRationalValue.DenominatorValue => ((IRationalValue)_value).DenominatorValue;

        /// <inheritdoc cref="Rational{TInt}.Zero"/>
        public static Rational16 Zero => new(Rational<sbyte>.Zero);

        /// <inheritdoc cref="Rational{TInt}.One"/>
        public static Rational16 One => new(Rational<sbyte>.One);

        /// <inheritdoc cref="Rational{TInt}.NegativeOne"/>
        public static Rational16 NegativeOne => new(Rational<sbyte>.NegativeOne);

        /// <inheritdoc cref="Rational{TInt}.NaN"/>
        public static Rational16 NaN => new(Rational<sbyte>.NaN);

        /// <inheritdoc cref="Rational{TInt}.PositiveInfinity"/>
        public static Rational16 PositiveInfinity => new(Rational<sbyte>.PositiveInfinity);

        /// <inheritdoc cref="Rational{TInt}.NegativeInfinity"/>
        public static Rational16 NegativeInfinity => new(Rational<sbyte>.NegativeInfinity);

        /// <inheritdoc cref="Rational{TInt}.MaxComponent"/>
        public static sbyte MaxComponent => Rational<sbyte>.MaxComponent;

        /// <summary>
        ///   The largest representable rational number, which is 3968
        /// </summary>
        public static Rational16 MaxValue => new(Rational<sbyte>.MaxValue);

        /// <summary>
        ///  The smallest representable rational number, which is -3968
        /// </summary>
        public static Rational16 MinValue => new(Rational<sbyte>.MinValue);

        /// <inheritdoc cref="Rational{TInt}.Epsilon"/>
        public static Rational16 Epsilon => new(Rational<sbyte>.Epsilon);

        /// <inheritdoc cref="Rational{TInt}.Pi"/>
        public static Rational16 Pi => new(Rational<sbyte>.Pi);

        /// <inheritdoc cref="Rational{TInt}.E"/>
        public static Rational16 E => new(Rational<sbyte>.E);

        /// <inheritdoc cref="Rational{TInt}.Tau"/>
        public static Rational16 Tau => new(Rational<sbyte>.Tau);

        static int INumberBase<Rational16>.Radix => 2;

        static Rational16 IAdditiveIdentity<Rational16, Rational16>.AdditiveIdentity => Zero;

        static Rational16 IMultiplicativeIdentity<Rational16, Rational16>.MultiplicativeIdentity => One;

        /// <summary>Converts the generic rational value to a <see cref="Rational16"/></summary>
        public static implicit operator Rational16(Rational<sbyte> value) => new(value);

        /// <summary>Converts a <see cref="Rational16"/> to the generic rational value</summary>
        public static implicit operator Rational<sbyte>(Rational16 value) => value._value;

        /// <summary>Converts an integer to a rational number</summary>
        public static implicit operator Rational16(sbyte value) => new(value);

        /// <summary>Converts a double to the closest representable rational number</summary>
        public static implicit operator Rational16(double value) => new((Rational<sbyte>)value);

        /// <summary>Converts a decimal to the closest representable rational number</summary>
        public static implicit operator Rational16(decimal value) => new((Rational<sbyte>)value);

        /// <summary>Converts a rational number to a double</summary>
        public static explicit operator double(Rational16 value) => (double)value._value;

        /// <summary>Converts a rational number to a float</summary>
        public static explicit operator float(Rational16 value) => (float)value._value;

        /// <summary>Converts a rational number to a decimal</summary>
        public static explicit operator decimal(Rational16 value) => (decimal)value._value;

        /// <inheritdoc/>
        public static Rational16 operator +(Rational16 value) => value;

        /// <inheritdoc/>
        public static Rational16 operator -(Rational16 value) => new(-value._value);

        /// <inheritdoc/>
        public static Rational16 operator +(Rational16 left, Rational16 right) => new(left._value + right._value);

        /// <inheritdoc/>
        public static Rational16 operator -(Rational16 left, Rational16 right) => new(left._value - right._value);

        /// <inheritdoc/>
        public static Rational16 operator *(Rational16 left, Rational16 right) => new(left._value * right._value);

        /// <inheritdoc/>
        public static Rational16 operator /(Rational16 left, Rational16 right) => new(left._value / right._value);

        /// <inheritdoc/>
        public static Rational16 operator %(Rational16 left, Rational16 right) => new(left._value % right._value);

        /// <inheritdoc/>
        public static Rational16 operator ++(Rational16 value) => new(value._value + Rational<sbyte>.One);

        /// <inheritdoc/>
        public static Rational16 operator --(Rational16 value) => new(value._value - Rational<sbyte>.One);

        /// <inheritdoc/>
        public static bool operator ==(Rational16 left, Rational16 right) => left._value == right._value;

        /// <inheritdoc/>
        public static bool operator !=(Rational16 left, Rational16 right) => left._value != right._value;

        /// <inheritdoc/>
        public static bool operator <(Rational16 left, Rational16 right) => left._value < right._value;

        /// <inheritdoc/>
        public static bool operator >(Rational16 left, Rational16 right) => left._value > right._value;

        /// <inheritdoc/>
        public static bool operator <=(Rational16 left, Rational16 right) => left._value <= right._value;

        /// <inheritdoc/>
        public static bool operator >=(Rational16 left, Rational16 right) => left._value >= right._value;

        /// <inheritdoc/>
        public int CompareTo(Rational16 other) => _value.CompareTo(other._value);

        /// <inheritdoc/>
        public int CompareTo(object? obj)
        {
            return obj switch
            {
                null => 1,
                Rational16 other => CompareTo(other),
                _ => throw new ArgumentException($"Object must be of type {nameof(Rational16)}", nameof(obj)),
            };
        }

        /// <inheritdoc/>
        public bool Equals(Rational16 other) => _value.Equals(other._value);

        /// <inheritdoc/>
        public override bool Equals([NotNullWhen(true)] object? obj) => obj is Rational16 other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => _value.GetHashCode();

        /// <inheritdoc/>
        public static Rational16 Abs(Rational16 value) => new(Rational<sbyte>.Abs(value._value));

        /// <inheritdoc/>
        public static bool IsCanonical(Rational16 value) => true;

        /// <inheritdoc/>
        public static bool IsComplexNumber(Rational16 value) => false;

        /// <inheritdoc/>
        public static bool IsEvenInteger(Rational16 value) => Rational<sbyte>.IsEvenInteger(value._value);

        /// <inheritdoc/>
        public static bool IsFinite(Rational16 value) => Rational<sbyte>.IsFinite(value._value);

        /// <inheritdoc/>
        public static bool IsImaginaryNumber(Rational16 value) => false;

        /// <inheritdoc/>
        public static bool IsInfinity(Rational16 value) => Rational<sbyte>.IsInfinity(value._value);

        /// <inheritdoc/>
        public static bool IsInteger(Rational16 value) => Rational<sbyte>.IsInteger(value._value);

        /// <inheritdoc/>
        public static bool IsNaN(Rational16 value) => Rational<sbyte>.IsNaN(value._value);

        /// <inheritdoc/>
        public static bool IsNegative(Rational16 value) => Rational<sbyte>.IsNegative(value._value);

        /// <inheritdoc/>
        public static bool IsNegativeInfinity(Rational16 value) => Rational<sbyte>.IsNegativeInfinity(value._value);

        /// <inheritdoc/>
        public static bool IsNormal(Rational16 value) => Rational<sbyte>.IsNormal(value._value);

        /// <inheritdoc/>
        public static bool IsOddInteger(Rational16 value) => Rational<sbyte>.IsOddInteger(value._value);

        /// <inheritdoc/>
        public static bool IsPositive(Rational16 value) => Rational<sbyte>.IsPositive(value._value);

        /// <inheritdoc/>
        public static bool IsPositiveInfinity(Rational16 value) => Rational<sbyte>.IsPositiveInfinity(value._value);

        /// <inheritdoc/>
        public static bool IsRealNumber(Rational16 value) => Rational<sbyte>.IsRealNumber(value._value);

        /// <inheritdoc/>
        public static bool IsSubnormal(Rational16 value) => false;

        /// <inheritdoc/>
        public static bool IsZero(Rational16 value) => Rational<sbyte>.IsZero(value._value);

        /// <inheritdoc/>
        public static Rational16 MaxMagnitude(Rational16 x, Rational16 y) => new(Rational<sbyte>.MaxMagnitude(x._value, y._value));

        /// <inheritdoc/>
        public static Rational16 MaxMagnitudeNumber(Rational16 x, Rational16 y) => new(Rational<sbyte>.MaxMagnitudeNumber(x._value, y._value));

        /// <inheritdoc/>
        public static Rational16 MinMagnitude(Rational16 x, Rational16 y) => new(Rational<sbyte>.MinMagnitude(x._value, y._value));

        /// <inheritdoc/>
        public static Rational16 MinMagnitudeNumber(Rational16 x, Rational16 y) => new(Rational<sbyte>.MinMagnitudeNumber(x._value, y._value));

        /// <inheritdoc/>
        public static Rational16 Round(Rational16 x, int digits, MidpointRounding mode) => new(Rational<sbyte>.Round(x._value, digits, mode));

        /// <inheritdoc/>
        public static Rational16 Round(Rational16 x) => new(Rational<sbyte>.Round(x._value));

        /// <inheritdoc/>
        public static Rational16 Round(Rational16 x, int digits) => new(Rational<sbyte>.Round(x._value, digits));

        /// <inheritdoc/>
        public static Rational16 Round(Rational16 x, MidpointRounding mode) => new(Rational<sbyte>.Round(x._value, mode));

        /// <inheritdoc/>
        public static Rational16 Ceiling(Rational16 x) => new(Rational<sbyte>.Ceiling(x._value));

        /// <inheritdoc/>
        public static Rational16 Floor(Rational16 x) => new(Rational<sbyte>.Floor(x._value));

        /// <inheritdoc/>
        public static Rational16 Truncate(Rational16 x) => new(Rational<sbyte>.Truncate(x._value));

        int IFloatingPoint<Rational16>.GetExponentByteCount() => ((IFloatingPoint<Rational<sbyte>>)_value).GetExponentByteCount();

        int IFloatingPoint<Rational16>.GetExponentShortestBitLength() => ((IFloatingPoint<Rational<sbyte>>)_value).GetExponentShortestBitLength();

        int IFloatingPoint<Rational16>.GetSignificandBitLength() => ((IFloatingPoint<Rational<sbyte>>)_value).GetSignificandBitLength();

        int IFloatingPoint<Rational16>.GetSignificandByteCount() => ((IFloatingPoint<Rational<sbyte>>)_value).GetSignificandByteCount();

        bool IFloatingPoint<Rational16>.TryWriteExponentBigEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<sbyte>>)_value).TryWriteExponentBigEndian(destination, out bytesWritten);

        bool IFloatingPoint<Rational16>.TryWriteExponentLittleEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<sbyte>>)_value).TryWriteExponentLittleEndian(destination, out bytesWritten);

        bool IFloatingPoint<Rational16>.TryWriteSignificandBigEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<sbyte>>)_value).TryWriteSignificandBigEndian(destination, out bytesWritten);

        bool IFloatingPoint<Rational16>.TryWriteSignificandLittleEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<sbyte>>)_value).TryWriteSignificandLittleEndian(destination, out bytesWritten);

        static bool INumberBase<Rational16>.TryConvertFromChecked<TOther>(TOther value, out Rational16 result) => TryConvertFrom(value, out result);

        static bool INumberBase<Rational16>.TryConvertFromSaturating<TOther>(TOther value, out Rational16 result) => TryConvertFrom(value, out result);

        static bool INumberBase<Rational16>.TryConvertFromTruncating<TOther>(TOther value, out Rational16 result) => TryConvertFrom(value, out result);

        static bool INumberBase<Rational16>.TryConvertToChecked<TOther>(Rational16 value, [MaybeNullWhen(false)] out TOther result) => value._value.TryConvertTo(RationalConversionMode.Checked, out result);

        static bool INumberBase<Rational16>.TryConvertToSaturating<TOther>(Rational16 value, [MaybeNullWhen(false)] out TOther result) => value._value.TryConvertTo(RationalConversionMode.Saturating, out result);

        static bool INumberBase<Rational16>.TryConvertToTruncating<TOther>(Rational16 value, [MaybeNullWhen(false)] out TOther result) => value._value.TryConvertTo(RationalConversionMode.Truncating, out result);

        private static bool TryConvertFrom<TOther>(TOther value, out Rational16 result)
            where TOther : INumberBase<TOther>
        {
            var success = Rational<sbyte>.TryConvertFrom(value, out var converted);
            result = new(converted);
            return success;
        }

        /// <summary>
        /// Converts the string representation of a rational number to its equivalent Rational16 value.
        /// </summary>
        /// <param name="s">The string to parse.</param>
        /// <returns>A Rational16 value equivalent to <paramref name="s"/>.</returns>
        public static Rational16 Parse(string s) => Parse(s, null);

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational16 Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider) => new(Rational<sbyte>.Parse(s, style, provider));

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational16 Parse(string s, NumberStyles style, IFormatProvider? provider) => new(Rational<sbyte>.Parse(s, style, provider));

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational16 Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => new(Rational<sbyte>.Parse(s, provider));

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational16 Parse(string s, IFormatProvider? provider) => new(Rational<sbyte>.Parse(s, provider));

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out Rational16 result)
        {
            var success = Rational<sbyte>.TryParse(s, style, provider, out var parsed);
            result = new(parsed);
            return success;
        }

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, out Rational16 result)
        {
            var success = Rational<sbyte>.TryParse(s, style, provider, out var parsed);
            result = new(parsed);
            return success;
        }

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Rational16 result) => TryParse(s, NumberStyles.Float, provider, out result);

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Rational16 result) => TryParse(s, NumberStyles.Float, provider, out result);

        /// <inheritdoc/>
        public override string ToString() => _value.ToString();

        /// <inheritdoc cref="Rational{TInt}.ToString(string?, IFormatProvider?)"/>
        public string ToString(string? format, IFormatProvider? formatProvider) => _value.ToString(format, formatProvider);

        /// <inheritdoc/>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => _value.TryFormat(destination, out charsWritten, format, provider);

        /// <inheritdoc />
        public static Rational16 Cbrt(Rational16 x) => Rational<sbyte>.Cbrt(x._value);

        /// <inheritdoc />
        public static Rational16 Hypot(Rational16 x, Rational16 y) => Rational<sbyte>.Hypot(x._value, y._value);

        /// <inheritdoc />
        public static Rational16 RootN(Rational16 x, int n) => Rational<sbyte>.RootN(x._value, n);

        /// <inheritdoc />
        public static Rational16 Sqrt(Rational16 x) => Rational<sbyte>.Sqrt(x._value);

        /// <inheritdoc />
        public static Rational16 Acos(Rational16 x) => Rational<sbyte>.Acos(x._value);

        /// <inheritdoc />
        public static Rational16 AcosPi(Rational16 x) => Rational<sbyte>.AcosPi(x._value);

        /// <inheritdoc />
        public static Rational16 Asin(Rational16 x) => Rational<sbyte>.Asin(x._value);

        /// <inheritdoc />
        public static Rational16 AsinPi(Rational16 x) => Rational<sbyte>.AsinPi(x._value);

        /// <inheritdoc />
        public static Rational16 Atan(Rational16 x) => Rational<sbyte>.Atan(x._value);

        /// <inheritdoc />
        public static Rational16 AtanPi(Rational16 x) => Rational<sbyte>.AtanPi(x._value);

        /// <inheritdoc />
        public static Rational16 Cos(Rational16 x) => Rational<sbyte>.Cos(x._value);

        /// <inheritdoc />
        public static Rational16 CosPi(Rational16 x) => Rational<sbyte>.CosPi(x._value);

        /// <inheritdoc />
        public static Rational16 Sin(Rational16 x) => Rational<sbyte>.Sin(x._value);

        /// <inheritdoc />
        public static (Rational16 Sin, Rational16 Cos) SinCos(Rational16 x) => Rational<sbyte>.SinCos(x._value);

        /// <inheritdoc />
        public static (Rational16 SinPi, Rational16 CosPi) SinCosPi(Rational16 x) => Rational<sbyte>.SinCosPi(x._value);

        /// <inheritdoc />
        public static Rational16 SinPi(Rational16 x) => Rational<sbyte>.SinPi(x._value);

        /// <inheritdoc />
        public static Rational16 Tan(Rational16 x) => Rational<sbyte>.Tan(x._value);

        /// <inheritdoc />
        public static Rational16 TanPi(Rational16 x) => Rational<sbyte>.TanPi(x._value);

        /// <inheritdoc />
        public static Rational16 Exp(Rational16 x) => Rational<sbyte>.Exp(x._value);

        /// <inheritdoc />
        public static Rational16 Exp10(Rational16 x) => Rational<sbyte>.Exp10(x._value);

        /// <inheritdoc />
        public static Rational16 Exp2(Rational16 x) => Rational<sbyte>.Exp2(x._value);

        /// <inheritdoc />
        public static Rational16 Log(Rational16 x) => Rational<sbyte>.Log(x._value);

        /// <inheritdoc />
        public static Rational16 Log(Rational16 x, Rational16 newBase) => Rational<sbyte>.Log(x._value, newBase._value);

        /// <inheritdoc />
        public static Rational16 Log10(Rational16 x) => Rational<sbyte>.Log10(x._value);

        /// <inheritdoc />
        public static Rational16 Log2(Rational16 x) => Rational<sbyte>.Log2(x._value);

        /// <inheritdoc />
        public static Rational16 Pow(Rational16 x, Rational16 y) => Rational<sbyte>.Pow(x._value, y._value);
    }
}
