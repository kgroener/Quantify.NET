using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;

namespace Quantify.NET.Numerics
{
    /// <summary>
    ///     A 32-bit rational number, stored as a reduced fraction of two <see cref="short"/> values.
    ///     Values that can not be represented exactly are approximated by the closest representable fraction.
    /// </summary>
    [DebuggerDisplay("{Numerator}/{Denominator} * 2^{Exponent}")]
    public readonly struct Rational32 : IRationalValue<Rational32, short>
    {
        private readonly Rational<short> _value;

        private Rational32(Rational<short> value)
        {
            _value = value;
        }

        /// <summary>Creates a new rational number representing <paramref name="value"/></summary>
        public Rational32(short value)
        {
            _value = new Rational<short>(value);
        }

        /// <summary>Creates a new rational number representing <paramref name="numerator"/> / <paramref name="denominator"/></summary>
        public Rational32(short numerator, short denominator)
        {
            _value = new Rational<short>(numerator, denominator);
        }

        /// <inheritdoc cref="Rational{TInt}.Numerator"/>
        public short Numerator => _value.Numerator;

        /// <inheritdoc cref="Rational{TInt}.Denominator"/>
        public short Denominator => _value.Denominator;

        /// <inheritdoc cref="Rational{TInt}.Exponent"/>
        public int Exponent => _value.Exponent;

        /// <inheritdoc />
        BigInteger IRationalValue.MaxComponent => MaxComponent;

        /// <inheritdoc />
        public static IRationalValue Create(BigInteger a, BigInteger b)
        {
            return new Rational32(Rational<short>.Create(a, b, 0));
        }

        int IRationalValue.Exponent => _value.Exponent;

        /// <summary>The underlying generic rational value</summary>
        public Rational<short> Value => _value;

        BigInteger IRationalValue.NumeratorValue => ((IRationalValue)_value).NumeratorValue;

        BigInteger IRationalValue.DenominatorValue => ((IRationalValue)_value).DenominatorValue;

        /// <inheritdoc cref="Rational{TInt}.Zero"/>
        public static Rational32 Zero => new(Rational<short>.Zero);

        /// <inheritdoc cref="Rational{TInt}.One"/>
        public static Rational32 One => new(Rational<short>.One);

        /// <inheritdoc cref="Rational{TInt}.NegativeOne"/>
        public static Rational32 NegativeOne => new(Rational<short>.NegativeOne);

        /// <inheritdoc cref="Rational{TInt}.NaN"/>
        public static Rational32 NaN => new(Rational<short>.NaN);

        /// <inheritdoc cref="Rational{TInt}.PositiveInfinity"/>
        public static Rational32 PositiveInfinity => new(Rational<short>.PositiveInfinity);

        /// <inheritdoc cref="Rational{TInt}.NegativeInfinity"/>
        public static Rational32 NegativeInfinity => new(Rational<short>.NegativeInfinity);

        /// <inheritdoc cref="Rational{TInt}.NegativeZero"/>
        public static Rational32 NegativeZero => new(Rational<short>.NegativeZero);

        /// <inheritdoc cref="Rational{TInt}.MaxComponent"/>
        public static short MaxComponent => Rational<short>.MaxComponent;

        /// <summary>
        ///   The largest representable rational number, which is ~8.793946E+012
        /// </summary>
        public static Rational32 MaxValue => new(Rational<short>.MaxValue);

        /// <summary>
        ///  The smallest representable rational number, which is ~-8.793946E+012
        /// </summary>
        public static Rational32 MinValue => new(Rational<short>.MinValue);

        /// <inheritdoc cref="Rational{TInt}.Epsilon"/>
        public static Rational32 Epsilon => new(Rational<short>.Epsilon);

        /// <inheritdoc cref="Rational{TInt}.Pi"/>
        public static Rational32 Pi => new(Rational<short>.Pi);

        /// <inheritdoc cref="Rational{TInt}.E"/>
        public static Rational32 E => new(Rational<short>.E);

        /// <inheritdoc cref="Rational{TInt}.Tau"/>
        public static Rational32 Tau => new(Rational<short>.Tau);

        static int INumberBase<Rational32>.Radix => 2;

        static Rational32 IAdditiveIdentity<Rational32, Rational32>.AdditiveIdentity => Zero;

        static Rational32 IMultiplicativeIdentity<Rational32, Rational32>.MultiplicativeIdentity => One;

        /// <summary>Converts the generic rational value to a <see cref="Rational32"/></summary>
        public static implicit operator Rational32(Rational<short> value) => new(value);

        /// <summary>Converts a <see cref="Rational32"/> to the generic rational value</summary>
        public static implicit operator Rational<short>(Rational32 value) => value._value;

        /// <summary>Converts an integer to a rational number</summary>
        public static implicit operator Rational32(short value) => new(value);

        /// <summary>Converts a double to the closest representable rational number</summary>
        public static implicit operator Rational32(double value) => new((Rational<short>)value);

        /// <summary>Converts a decimal to the closest representable rational number</summary>
        public static implicit operator Rational32(decimal value) => new((Rational<short>)value);

        /// <summary>Converts a rational number to a double</summary>
        public static explicit operator double(Rational32 value) => (double)value._value;

        /// <summary>Converts a rational number to a float</summary>
        public static explicit operator float(Rational32 value) => (float)value._value;

        /// <summary>Converts a rational number to a decimal</summary>
        public static explicit operator decimal(Rational32 value) => (decimal)value._value;

        /// <inheritdoc/>
        public static Rational32 operator +(Rational32 value) => value;

        /// <inheritdoc/>
        public static Rational32 operator -(Rational32 value) => new(-value._value);

        /// <inheritdoc/>
        public static Rational32 operator +(Rational32 left, Rational32 right) => new(left._value + right._value);

        /// <inheritdoc/>
        public static Rational32 operator -(Rational32 left, Rational32 right) => new(left._value - right._value);

        /// <inheritdoc/>
        public static Rational32 operator *(Rational32 left, Rational32 right) => new(left._value * right._value);

        /// <inheritdoc/>
        public static Rational32 operator /(Rational32 left, Rational32 right) => new(left._value / right._value);

        /// <inheritdoc/>
        public static Rational32 operator %(Rational32 left, Rational32 right) => new(left._value % right._value);

        /// <inheritdoc/>
        public static Rational32 operator ++(Rational32 value) => new(value._value + Rational<short>.One);

        /// <inheritdoc/>
        public static Rational32 operator --(Rational32 value) => new(value._value - Rational<short>.One);

        /// <inheritdoc/>
        public static bool operator ==(Rational32 left, Rational32 right) => left._value == right._value;

        /// <inheritdoc/>
        public static bool operator !=(Rational32 left, Rational32 right) => left._value != right._value;

        /// <inheritdoc/>
        public static bool operator <(Rational32 left, Rational32 right) => left._value < right._value;

        /// <inheritdoc/>
        public static bool operator >(Rational32 left, Rational32 right) => left._value > right._value;

        /// <inheritdoc/>
        public static bool operator <=(Rational32 left, Rational32 right) => left._value <= right._value;

        /// <inheritdoc/>
        public static bool operator >=(Rational32 left, Rational32 right) => left._value >= right._value;

        /// <inheritdoc/>
        public int CompareTo(Rational32 other) => _value.CompareTo(other._value);

        /// <inheritdoc/>
        public int CompareTo(object? obj)
        {
            return obj switch
            {
                null => 1,
                Rational32 other => CompareTo(other),
                _ => throw new ArgumentException($"Object must be of type {nameof(Rational32)}", nameof(obj)),
            };
        }

        /// <inheritdoc/>
        public bool Equals(Rational32 other) => _value.Equals(other._value);

        /// <inheritdoc/>
        public override bool Equals([NotNullWhen(true)] object? obj) => obj is Rational32 other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => _value.GetHashCode();

        /// <inheritdoc/>
        public static Rational32 Abs(Rational32 value) => new(Rational<short>.Abs(value._value));

        /// <inheritdoc/>
        public static bool IsCanonical(Rational32 value) => true;

        /// <inheritdoc/>
        public static bool IsComplexNumber(Rational32 value) => false;

        /// <inheritdoc/>
        public static bool IsEvenInteger(Rational32 value) => Rational<short>.IsEvenInteger(value._value);

        /// <inheritdoc/>
        public static bool IsFinite(Rational32 value) => Rational<short>.IsFinite(value._value);

        /// <inheritdoc/>
        public static bool IsImaginaryNumber(Rational32 value) => false;

        /// <inheritdoc/>
        public static bool IsInfinity(Rational32 value) => Rational<short>.IsInfinity(value._value);

        /// <inheritdoc/>
        public static bool IsInteger(Rational32 value) => Rational<short>.IsInteger(value._value);

        /// <inheritdoc/>
        public static bool IsNaN(Rational32 value) => Rational<short>.IsNaN(value._value);

        /// <inheritdoc/>
        public static bool IsNegative(Rational32 value) => Rational<short>.IsNegative(value._value);

        /// <inheritdoc/>
        public static bool IsNegativeInfinity(Rational32 value) => Rational<short>.IsNegativeInfinity(value._value);

        /// <inheritdoc/>
        public static bool IsNormal(Rational32 value) => Rational<short>.IsNormal(value._value);

        /// <inheritdoc/>
        public static bool IsOddInteger(Rational32 value) => Rational<short>.IsOddInteger(value._value);

        /// <inheritdoc/>
        public static bool IsPositive(Rational32 value) => Rational<short>.IsPositive(value._value);

        /// <inheritdoc/>
        public static bool IsPositiveInfinity(Rational32 value) => Rational<short>.IsPositiveInfinity(value._value);

        /// <inheritdoc/>
        public static bool IsRealNumber(Rational32 value) => Rational<short>.IsRealNumber(value._value);

        /// <inheritdoc/>
        public static bool IsSubnormal(Rational32 value) => Rational<short>.IsSubnormal(value._value);

        /// <inheritdoc/>
        public static bool IsZero(Rational32 value) => Rational<short>.IsZero(value._value);

        /// <inheritdoc/>
        public static Rational32 MaxMagnitude(Rational32 x, Rational32 y) => new(Rational<short>.MaxMagnitude(x._value, y._value));

        /// <inheritdoc/>
        public static Rational32 MaxMagnitudeNumber(Rational32 x, Rational32 y) => new(Rational<short>.MaxMagnitudeNumber(x._value, y._value));

        /// <inheritdoc/>
        public static Rational32 MinMagnitude(Rational32 x, Rational32 y) => new(Rational<short>.MinMagnitude(x._value, y._value));

        /// <inheritdoc/>
        public static Rational32 MinMagnitudeNumber(Rational32 x, Rational32 y) => new(Rational<short>.MinMagnitudeNumber(x._value, y._value));

        /// <inheritdoc/>
        public static Rational32 Round(Rational32 x, int digits, MidpointRounding mode) => new(Rational<short>.Round(x._value, digits, mode));

        /// <inheritdoc/>
        public static Rational32 Round(Rational32 x) => new(Rational<short>.Round(x._value));

        /// <inheritdoc/>
        public static Rational32 Round(Rational32 x, int digits) => new(Rational<short>.Round(x._value, digits));

        /// <inheritdoc/>
        public static Rational32 Round(Rational32 x, MidpointRounding mode) => new(Rational<short>.Round(x._value, mode));

        /// <inheritdoc/>
        public static Rational32 Ceiling(Rational32 x) => new(Rational<short>.Ceiling(x._value));

        /// <inheritdoc/>
        public static Rational32 Floor(Rational32 x) => new(Rational<short>.Floor(x._value));

        /// <inheritdoc/>
        public static Rational32 Truncate(Rational32 x) => new(Rational<short>.Truncate(x._value));

        int IFloatingPoint<Rational32>.GetExponentByteCount() => ((IFloatingPoint<Rational<short>>)_value).GetExponentByteCount();

        int IFloatingPoint<Rational32>.GetExponentShortestBitLength() => ((IFloatingPoint<Rational<short>>)_value).GetExponentShortestBitLength();

        int IFloatingPoint<Rational32>.GetSignificandBitLength() => ((IFloatingPoint<Rational<short>>)_value).GetSignificandBitLength();

        int IFloatingPoint<Rational32>.GetSignificandByteCount() => ((IFloatingPoint<Rational<short>>)_value).GetSignificandByteCount();

        bool IFloatingPoint<Rational32>.TryWriteExponentBigEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<short>>)_value).TryWriteExponentBigEndian(destination, out bytesWritten);

        bool IFloatingPoint<Rational32>.TryWriteExponentLittleEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<short>>)_value).TryWriteExponentLittleEndian(destination, out bytesWritten);

        bool IFloatingPoint<Rational32>.TryWriteSignificandBigEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<short>>)_value).TryWriteSignificandBigEndian(destination, out bytesWritten);

        bool IFloatingPoint<Rational32>.TryWriteSignificandLittleEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<short>>)_value).TryWriteSignificandLittleEndian(destination, out bytesWritten);

        static bool INumberBase<Rational32>.TryConvertFromChecked<TOther>(TOther value, out Rational32 result) => TryConvertFrom(value, out result);

        static bool INumberBase<Rational32>.TryConvertFromSaturating<TOther>(TOther value, out Rational32 result) => TryConvertFrom(value, out result);

        static bool INumberBase<Rational32>.TryConvertFromTruncating<TOther>(TOther value, out Rational32 result) => TryConvertFrom(value, out result);

        static bool INumberBase<Rational32>.TryConvertToChecked<TOther>(Rational32 value, [MaybeNullWhen(false)] out TOther result) => value._value.TryConvertTo(RationalConversionMode.Checked, out result);

        static bool INumberBase<Rational32>.TryConvertToSaturating<TOther>(Rational32 value, [MaybeNullWhen(false)] out TOther result) => value._value.TryConvertTo(RationalConversionMode.Saturating, out result);

        static bool INumberBase<Rational32>.TryConvertToTruncating<TOther>(Rational32 value, [MaybeNullWhen(false)] out TOther result) => value._value.TryConvertTo(RationalConversionMode.Truncating, out result);

        private static bool TryConvertFrom<TOther>(TOther value, out Rational32 result)
            where TOther : INumberBase<TOther>
        {
            var success = Rational<short>.TryConvertFrom(value, out var converted);
            result = new(converted);
            return success;
        }

        /// <summary>
        /// Converts the string representation of a rational number to its equivalent Rational32 value.
        /// </summary>
        /// <param name="s">The string to parse.</param>
        /// <returns>A Rational32 value equivalent to <paramref name="s"/>.</returns>
        public static Rational32 Parse(string s) => Parse(s, null);

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational32 Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider) => new(Rational<short>.Parse(s, style, provider));

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational32 Parse(string s, NumberStyles style, IFormatProvider? provider) => new(Rational<short>.Parse(s, style, provider));

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational32 Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => new(Rational<short>.Parse(s, provider));

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational32 Parse(string s, IFormatProvider? provider) => new(Rational<short>.Parse(s, provider));

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out Rational32 result)
        {
            var success = Rational<short>.TryParse(s, style, provider, out var parsed);
            result = new(parsed);
            return success;
        }

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, out Rational32 result)
        {
            var success = Rational<short>.TryParse(s, style, provider, out var parsed);
            result = new(parsed);
            return success;
        }

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Rational32 result) => TryParse(s, NumberStyles.Float, provider, out result);

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Rational32 result) => TryParse(s, NumberStyles.Float, provider, out result);

        /// <inheritdoc/>
        public override string ToString() => _value.ToString();

        /// <inheritdoc cref="Rational{TInt}.ToString(string?, IFormatProvider?)"/>
        public string ToString(string? format, IFormatProvider? formatProvider) => _value.ToString(format, formatProvider);

        /// <inheritdoc/>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => _value.TryFormat(destination, out charsWritten, format, provider);

         /// <inheritdoc />
        public static Rational32 Cbrt(Rational32 x) => Rational<short>.Cbrt(x._value);

        /// <inheritdoc />
        public static Rational32 Hypot(Rational32 x, Rational32 y) => Rational<short>.Hypot(x._value, y._value);

        /// <inheritdoc />
        public static Rational32 RootN(Rational32 x, int n) => Rational<short>.RootN(x._value, n);

        /// <inheritdoc />
        public static Rational32 Sqrt(Rational32 x) => Rational<short>.Sqrt(x._value);

        /// <inheritdoc />
        public static Rational32 Acos(Rational32 x) => Rational<short>.Acos(x._value);

        /// <inheritdoc />
        public static Rational32 AcosPi(Rational32 x) => Rational<short>.AcosPi(x._value);

        /// <inheritdoc />
        public static Rational32 Asin(Rational32 x) => Rational<short>.Asin(x._value);

        /// <inheritdoc />
        public static Rational32 AsinPi(Rational32 x) => Rational<short>.AsinPi(x._value);

        /// <inheritdoc />
        public static Rational32 Atan(Rational32 x) => Rational<short>.Atan(x._value);

        /// <inheritdoc />
        public static Rational32 AtanPi(Rational32 x) => Rational<short>.AtanPi(x._value);

        /// <inheritdoc />
        public static Rational32 Cos(Rational32 x) => Rational<short>.Cos(x._value);

        /// <inheritdoc />
        public static Rational32 CosPi(Rational32 x) => Rational<short>.CosPi(x._value);

        /// <inheritdoc />
        public static Rational32 Sin(Rational32 x) => Rational<short>.Sin(x._value);

        /// <inheritdoc />
        public static (Rational32 Sin, Rational32 Cos) SinCos(Rational32 x) => Rational<short>.SinCos(x._value);

        /// <inheritdoc />
        public static (Rational32 SinPi, Rational32 CosPi) SinCosPi(Rational32 x) => Rational<short>.SinCosPi(x._value);

        /// <inheritdoc />
        public static Rational32 SinPi(Rational32 x) => Rational<short>.SinPi(x._value);

        /// <inheritdoc />
        public static Rational32 Tan(Rational32 x) => Rational<short>.Tan(x._value);

        /// <inheritdoc />
        public static Rational32 TanPi(Rational32 x) => Rational<short>.TanPi(x._value);

        /// <inheritdoc />
        public static Rational32 Exp(Rational32 x) => Rational<short>.Exp(x._value);

        /// <inheritdoc />
        public static Rational32 Exp10(Rational32 x) => Rational<short>.Exp10(x._value);

        /// <inheritdoc />
        public static Rational32 Exp2(Rational32 x) => Rational<short>.Exp2(x._value);

        /// <inheritdoc />
        public static Rational32 Log(Rational32 x) => Rational<short>.Log(x._value);

        /// <inheritdoc />
        public static Rational32 Log(Rational32 x, Rational32 newBase) => Rational<short>.Log(x._value, newBase._value);

        /// <inheritdoc />
        public static Rational32 Log10(Rational32 x) => Rational<short>.Log10(x._value);

        /// <inheritdoc />
        public static Rational32 Log2(Rational32 x) => Rational<short>.Log2(x._value);

        /// <inheritdoc />
        public static Rational32 Pow(Rational32 x, Rational32 y) => Rational<short>.Pow(x._value, y._value);

        /// <inheritdoc />
        public static Rational32 Atan2(Rational32 y, Rational32 x) => Rational<short>.Atan2(y._value, x._value);

        /// <inheritdoc />
        public static Rational32 Atan2Pi(Rational32 y, Rational32 x) => Rational<short>.Atan2Pi(y._value, x._value);

        /// <inheritdoc />
        public static Rational32 BitDecrement(Rational32 x) => Rational<short>.BitDecrement(x._value);

        /// <inheritdoc />
        public static Rational32 BitIncrement(Rational32 x) => Rational<short>.BitIncrement(x._value);

        /// <inheritdoc />
        public static Rational32 FusedMultiplyAdd(Rational32 left, Rational32 right, Rational32 addend) => Rational<short>.FusedMultiplyAdd(left._value, right._value, addend._value);

        /// <inheritdoc />
        public static Rational32 Ieee754Remainder(Rational32 left, Rational32 right) => Rational<short>.Ieee754Remainder(left._value, right._value);

        /// <inheritdoc />
        public static int ILogB(Rational32 x) => Rational<short>.ILogB(x._value);

        /// <inheritdoc />
        public static Rational32 ScaleB(Rational32 x, int n) => Rational<short>.ScaleB(x._value, n);

        /// <inheritdoc />
        public static Rational32 Acosh(Rational32 x) => Rational<short>.Acosh(x._value);

        /// <inheritdoc />
        public static Rational32 Asinh(Rational32 x) => Rational<short>.Asinh(x._value);

        /// <inheritdoc />
        public static Rational32 Atanh(Rational32 x) => Rational<short>.Atanh(x._value);

        /// <inheritdoc />
        public static Rational32 Cosh(Rational32 x) => Rational<short>.Cosh(x._value);

        /// <inheritdoc />
        public static Rational32 Sinh(Rational32 x) => Rational<short>.Sinh(x._value);

        /// <inheritdoc />
        public static Rational32 Tanh(Rational32 x) => Rational<short>.Tanh(x._value);
    }
}
