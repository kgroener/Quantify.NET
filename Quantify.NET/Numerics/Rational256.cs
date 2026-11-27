using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;

namespace Quantify.NET.Numerics
{
    /// <summary>
    ///     A 256-bit rational number, stored as a reduced fraction of two <see cref="Int128"/> values.
    ///     Values that can not be represented exactly are approximated by the closest representable fraction.
    /// </summary>
    [DebuggerDisplay("{Numerator}/{Denominator} * 2^{Exponent}")]
    public readonly struct Rational256 : IRationalValue<Rational256, Int128>
    {
        private readonly Rational<Int128> _value;

        private Rational256(Rational<Int128> value)
        {
            _value = value;
        }

        /// <summary>Creates a new rational number representing <paramref name="value"/></summary>
        public Rational256(Int128 value)
        {
            _value = new Rational<Int128>(value);
        }

        /// <summary>Creates a new rational number representing <paramref name="numerator"/> / <paramref name="denominator"/></summary>
        public Rational256(Int128 numerator, Int128 denominator)
        {
            _value = new Rational<Int128>(numerator, denominator);
        }

        /// <inheritdoc cref="Rational{TInt}.Numerator"/>
        public Int128 Numerator => _value.Numerator;

        /// <inheritdoc cref="Rational{TInt}.Denominator"/>
        public Int128 Denominator => _value.Denominator;

        /// <inheritdoc cref="Rational{TInt}.Exponent"/>
        public int Exponent => _value.Exponent;

        /// <inheritdoc />
        BigInteger IRationalValue.MaxComponent => MaxComponent;

        /// <inheritdoc />
        public static IRationalValue Create(BigInteger a, BigInteger b)
        {
            return new Rational256(Rational<Int128>.Create(a, b, 0));
        }

        int IRationalValue.Exponent => _value.Exponent;

        /// <summary>The underlying generic rational value</summary>
        public Rational<Int128> Value => _value;

        BigInteger IRationalValue.NumeratorValue => ((IRationalValue)_value).NumeratorValue;

        BigInteger IRationalValue.DenominatorValue => ((IRationalValue)_value).DenominatorValue;

        /// <inheritdoc cref="Rational{TInt}.Zero"/>
        public static Rational256 Zero => new(Rational<Int128>.Zero);

        /// <inheritdoc cref="Rational{TInt}.One"/>
        public static Rational256 One => new(Rational<Int128>.One);

        /// <inheritdoc cref="Rational{TInt}.NegativeOne"/>
        public static Rational256 NegativeOne => new(Rational<Int128>.NegativeOne);

        /// <inheritdoc cref="Rational{TInt}.NaN"/>
        public static Rational256 NaN => new(Rational<Int128>.NaN);

        /// <inheritdoc cref="Rational{TInt}.PositiveInfinity"/>
        public static Rational256 PositiveInfinity => new(Rational<Int128>.PositiveInfinity);

        /// <inheritdoc cref="Rational{TInt}.NegativeInfinity"/>
        public static Rational256 NegativeInfinity => new(Rational<Int128>.NegativeInfinity);

        /// <inheritdoc cref="Rational{TInt}.NegativeZero"/>
        public static Rational256 NegativeZero => new(Rational<Int128>.NegativeZero);

        /// <inheritdoc cref="Rational{TInt}.MaxComponent"/>
        public static Int128 MaxComponent => Rational<Int128>.MaxComponent;

        /// <summary>
        /// The largest representable rational number, which is ~7.907122E+4967
        /// </summary>
        public static Rational256 MaxValue => new(Rational<Int128>.MaxValue);

        /// <summary>
        /// The smallest representable rational number, which is ~-7.907122E+4967
        /// </summary>
        public static Rational256 MinValue => new(Rational<Int128>.MinValue);

        /// <inheritdoc cref="Rational{TInt}.Epsilon"/>
        public static Rational256 Epsilon => new(Rational<Int128>.Epsilon);

        /// <inheritdoc cref="Rational{TInt}.Pi"/>
        public static Rational256 Pi => new(Rational<Int128>.Pi);

        /// <inheritdoc cref="Rational{TInt}.E"/>
        public static Rational256 E => new(Rational<Int128>.E);

        /// <inheritdoc cref="Rational{TInt}.Tau"/>
        public static Rational256 Tau => new(Rational<Int128>.Tau);

        static int INumberBase<Rational256>.Radix => 2;

        static Rational256 IAdditiveIdentity<Rational256, Rational256>.AdditiveIdentity => Zero;

        static Rational256 IMultiplicativeIdentity<Rational256, Rational256>.MultiplicativeIdentity => One;

        /// <summary>Converts the generic rational value to a <see cref="Rational256"/></summary>
        public static implicit operator Rational256(Rational<Int128> value) => new(value);

        /// <summary>Converts a <see cref="Rational256"/> to the generic rational value</summary>
        public static implicit operator Rational<Int128>(Rational256 value) => value._value;

        /// <summary>Converts an integer to a rational number</summary>
        public static implicit operator Rational256(Int128 value) => new(value);

        /// <summary>Converts a double to the closest representable rational number</summary>
        public static implicit operator Rational256(double value) => new((Rational<Int128>)value);

        /// <summary>Converts a decimal to the closest representable rational number</summary>
        public static implicit operator Rational256(decimal value) => new((Rational<Int128>)value);

        /// <summary>Converts a rational number to a double</summary>
        public static explicit operator double(Rational256 value) => (double)value._value;

        /// <summary>Converts a rational number to a float</summary>
        public static explicit operator float(Rational256 value) => (float)value._value;

        /// <summary>Converts a rational number to a decimal</summary>
        public static explicit operator decimal(Rational256 value) => (decimal)value._value;

        /// <inheritdoc/>
        public static Rational256 operator +(Rational256 value) => value;

        /// <inheritdoc/>
        public static Rational256 operator -(Rational256 value) => new(-value._value);

        /// <inheritdoc/>
        public static Rational256 operator +(Rational256 left, Rational256 right) => new(left._value + right._value);

        /// <inheritdoc/>
        public static Rational256 operator -(Rational256 left, Rational256 right) => new(left._value - right._value);

        /// <inheritdoc/>
        public static Rational256 operator *(Rational256 left, Rational256 right) => new(left._value * right._value);

        /// <inheritdoc/>
        public static Rational256 operator /(Rational256 left, Rational256 right) => new(left._value / right._value);

        /// <inheritdoc/>
        public static Rational256 operator %(Rational256 left, Rational256 right) => new(left._value % right._value);

        /// <inheritdoc/>
        public static Rational256 operator ++(Rational256 value) => new(value._value + Rational<Int128>.One);

        /// <inheritdoc/>
        public static Rational256 operator --(Rational256 value) => new(value._value - Rational<Int128>.One);

        /// <inheritdoc/>
        public static bool operator ==(Rational256 left, Rational256 right) => left._value == right._value;

        /// <inheritdoc/>
        public static bool operator !=(Rational256 left, Rational256 right) => left._value != right._value;

        /// <inheritdoc/>
        public static bool operator <(Rational256 left, Rational256 right) => left._value < right._value;

        /// <inheritdoc/>
        public static bool operator >(Rational256 left, Rational256 right) => left._value > right._value;

        /// <inheritdoc/>
        public static bool operator <=(Rational256 left, Rational256 right) => left._value <= right._value;

        /// <inheritdoc/>
        public static bool operator >=(Rational256 left, Rational256 right) => left._value >= right._value;

        /// <inheritdoc/>
        public int CompareTo(Rational256 other) => _value.CompareTo(other._value);

        /// <inheritdoc/>
        public int CompareTo(object? obj)
        {
            return obj switch
            {
                null => 1,
                Rational256 other => CompareTo(other),
                _ => throw new ArgumentException($"Object must be of type {nameof(Rational256)}", nameof(obj)),
            };
        }

        /// <inheritdoc/>
        public bool Equals(Rational256 other) => _value.Equals(other._value);

        /// <inheritdoc/>
        public override bool Equals([NotNullWhen(true)] object? obj) => obj is Rational256 other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => _value.GetHashCode();

        /// <inheritdoc/>
        public static Rational256 Abs(Rational256 value) => new(Rational<Int128>.Abs(value._value));

        /// <inheritdoc/>
        public static bool IsCanonical(Rational256 value) => true;

        /// <inheritdoc/>
        public static bool IsComplexNumber(Rational256 value) => false;

        /// <inheritdoc/>
        public static bool IsEvenInteger(Rational256 value) => Rational<Int128>.IsEvenInteger(value._value);

        /// <inheritdoc/>
        public static bool IsFinite(Rational256 value) => Rational<Int128>.IsFinite(value._value);

        /// <inheritdoc/>
        public static bool IsImaginaryNumber(Rational256 value) => false;

        /// <inheritdoc/>
        public static bool IsInfinity(Rational256 value) => Rational<Int128>.IsInfinity(value._value);

        /// <inheritdoc/>
        public static bool IsInteger(Rational256 value) => Rational<Int128>.IsInteger(value._value);

        /// <inheritdoc/>
        public static bool IsNaN(Rational256 value) => Rational<Int128>.IsNaN(value._value);

        /// <inheritdoc/>
        public static bool IsNegative(Rational256 value) => Rational<Int128>.IsNegative(value._value);

        /// <inheritdoc/>
        public static bool IsNegativeInfinity(Rational256 value) => Rational<Int128>.IsNegativeInfinity(value._value);

        /// <inheritdoc/>
        public static bool IsNormal(Rational256 value) => Rational<Int128>.IsNormal(value._value);

        /// <inheritdoc/>
        public static bool IsOddInteger(Rational256 value) => Rational<Int128>.IsOddInteger(value._value);

        /// <inheritdoc/>
        public static bool IsPositive(Rational256 value) => Rational<Int128>.IsPositive(value._value);

        /// <inheritdoc/>
        public static bool IsPositiveInfinity(Rational256 value) => Rational<Int128>.IsPositiveInfinity(value._value);

        /// <inheritdoc/>
        public static bool IsRealNumber(Rational256 value) => Rational<Int128>.IsRealNumber(value._value);

        /// <inheritdoc/>
        public static bool IsSubnormal(Rational256 value) => Rational<Int128>.IsSubnormal(value._value);

        /// <inheritdoc/>
        public static bool IsZero(Rational256 value) => Rational<Int128>.IsZero(value._value);

        /// <inheritdoc/>
        public static Rational256 MaxMagnitude(Rational256 x, Rational256 y) => new(Rational<Int128>.MaxMagnitude(x._value, y._value));

        /// <inheritdoc/>
        public static Rational256 MaxMagnitudeNumber(Rational256 x, Rational256 y) => new(Rational<Int128>.MaxMagnitudeNumber(x._value, y._value));

        /// <inheritdoc/>
        public static Rational256 MinMagnitude(Rational256 x, Rational256 y) => new(Rational<Int128>.MinMagnitude(x._value, y._value));

        /// <inheritdoc/>
        public static Rational256 MinMagnitudeNumber(Rational256 x, Rational256 y) => new(Rational<Int128>.MinMagnitudeNumber(x._value, y._value));

        /// <inheritdoc/>
        public static Rational256 Round(Rational256 x, int digits, MidpointRounding mode) => new(Rational<Int128>.Round(x._value, digits, mode));

        /// <inheritdoc/>
        public static Rational256 Round(Rational256 x) => new(Rational<Int128>.Round(x._value));

        /// <inheritdoc/>
        public static Rational256 Round(Rational256 x, int digits) => new(Rational<Int128>.Round(x._value, digits));

        /// <inheritdoc/>
        public static Rational256 Round(Rational256 x, MidpointRounding mode) => new(Rational<Int128>.Round(x._value, mode));

        /// <inheritdoc/>
        public static Rational256 Ceiling(Rational256 x) => new(Rational<Int128>.Ceiling(x._value));

        /// <inheritdoc/>
        public static Rational256 Floor(Rational256 x) => new(Rational<Int128>.Floor(x._value));

        /// <inheritdoc/>
        public static Rational256 Truncate(Rational256 x) => new(Rational<Int128>.Truncate(x._value));

        int IFloatingPoint<Rational256>.GetExponentByteCount() => ((IFloatingPoint<Rational<Int128>>)_value).GetExponentByteCount();

        int IFloatingPoint<Rational256>.GetExponentShortestBitLength() => ((IFloatingPoint<Rational<Int128>>)_value).GetExponentShortestBitLength();

        int IFloatingPoint<Rational256>.GetSignificandBitLength() => ((IFloatingPoint<Rational<Int128>>)_value).GetSignificandBitLength();

        int IFloatingPoint<Rational256>.GetSignificandByteCount() => ((IFloatingPoint<Rational<Int128>>)_value).GetSignificandByteCount();

        bool IFloatingPoint<Rational256>.TryWriteExponentBigEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<Int128>>)_value).TryWriteExponentBigEndian(destination, out bytesWritten);

        bool IFloatingPoint<Rational256>.TryWriteExponentLittleEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<Int128>>)_value).TryWriteExponentLittleEndian(destination, out bytesWritten);

        bool IFloatingPoint<Rational256>.TryWriteSignificandBigEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<Int128>>)_value).TryWriteSignificandBigEndian(destination, out bytesWritten);

        bool IFloatingPoint<Rational256>.TryWriteSignificandLittleEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<Int128>>)_value).TryWriteSignificandLittleEndian(destination, out bytesWritten);

        static bool INumberBase<Rational256>.TryConvertFromChecked<TOther>(TOther value, out Rational256 result) => TryConvertFrom(value, out result);

        static bool INumberBase<Rational256>.TryConvertFromSaturating<TOther>(TOther value, out Rational256 result) => TryConvertFrom(value, out result);

        static bool INumberBase<Rational256>.TryConvertFromTruncating<TOther>(TOther value, out Rational256 result) => TryConvertFrom(value, out result);

        static bool INumberBase<Rational256>.TryConvertToChecked<TOther>(Rational256 value, [MaybeNullWhen(false)] out TOther result) => value._value.TryConvertTo(RationalConversionMode.Checked, out result);

        static bool INumberBase<Rational256>.TryConvertToSaturating<TOther>(Rational256 value, [MaybeNullWhen(false)] out TOther result) => value._value.TryConvertTo(RationalConversionMode.Saturating, out result);

        static bool INumberBase<Rational256>.TryConvertToTruncating<TOther>(Rational256 value, [MaybeNullWhen(false)] out TOther result) => value._value.TryConvertTo(RationalConversionMode.Truncating, out result);

        private static bool TryConvertFrom<TOther>(TOther value, out Rational256 result)
            where TOther : INumberBase<TOther>
        {
            var success = Rational<Int128>.TryConvertFrom(value, out var converted);
            result = new(converted);
            return success;
        }

        /// <summary>
        /// Converts the string representation of a rational number to its equivalent Rational256 value.
        /// </summary>
        /// <param name="s">The string to parse.</param>
        /// <returns>A Rational256 value equivalent to <paramref name="s"/>.</returns>
        public static Rational256 Parse(string s) => Parse(s, null);

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational256 Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider) => new(Rational<Int128>.Parse(s, style, provider));

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational256 Parse(string s, NumberStyles style, IFormatProvider? provider) => new(Rational<Int128>.Parse(s, style, provider));

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational256 Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => new(Rational<Int128>.Parse(s, provider));

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational256 Parse(string s, IFormatProvider? provider) => new(Rational<Int128>.Parse(s, provider));

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out Rational256 result)
        {
            var success = Rational<Int128>.TryParse(s, style, provider, out var parsed);
            result = new(parsed);
            return success;
        }

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, out Rational256 result)
        {
            var success = Rational<Int128>.TryParse(s, style, provider, out var parsed);
            result = new(parsed);
            return success;
        }

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Rational256 result) => TryParse(s, NumberStyles.Float, provider, out result);

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Rational256 result) => TryParse(s, NumberStyles.Float, provider, out result);

        /// <inheritdoc/>
        public override string ToString() => _value.ToString();

        /// <inheritdoc cref="Rational{TInt}.ToString(string?, IFormatProvider?)"/>
        public string ToString(string? format, IFormatProvider? formatProvider) => _value.ToString(format, formatProvider);

        /// <inheritdoc/>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => _value.TryFormat(destination, out charsWritten, format, provider);

         /// <inheritdoc />
        public static Rational256 Cbrt(Rational256 x) => Rational<Int128>.Cbrt(x._value);

        /// <inheritdoc />
        public static Rational256 Hypot(Rational256 x, Rational256 y) => Rational<Int128>.Hypot(x._value, y._value);

        /// <inheritdoc />
        public static Rational256 RootN(Rational256 x, int n) => Rational<Int128>.RootN(x._value, n);

        /// <inheritdoc />
        public static Rational256 Sqrt(Rational256 x) => Rational<Int128>.Sqrt(x._value);

        /// <inheritdoc />
        public static Rational256 Acos(Rational256 x) => Rational<Int128>.Acos(x._value);

        /// <inheritdoc />
        public static Rational256 AcosPi(Rational256 x) => Rational<Int128>.AcosPi(x._value);

        /// <inheritdoc />
        public static Rational256 Asin(Rational256 x) => Rational<Int128>.Asin(x._value);

        /// <inheritdoc />
        public static Rational256 AsinPi(Rational256 x) => Rational<Int128>.AsinPi(x._value);

        /// <inheritdoc />
        public static Rational256 Atan(Rational256 x) => Rational<Int128>.Atan(x._value);

        /// <inheritdoc />
        public static Rational256 AtanPi(Rational256 x) => Rational<Int128>.AtanPi(x._value);

        /// <inheritdoc />
        public static Rational256 Cos(Rational256 x) => Rational<Int128>.Cos(x._value);

        /// <inheritdoc />
        public static Rational256 CosPi(Rational256 x) => Rational<Int128>.CosPi(x._value);

        /// <inheritdoc />
        public static Rational256 Sin(Rational256 x) => Rational<Int128>.Sin(x._value);

        /// <inheritdoc />
        public static (Rational256 Sin, Rational256 Cos) SinCos(Rational256 x) => Rational<Int128>.SinCos(x._value);

        /// <inheritdoc />
        public static (Rational256 SinPi, Rational256 CosPi) SinCosPi(Rational256 x) => Rational<Int128>.SinCosPi(x._value);

        /// <inheritdoc />
        public static Rational256 SinPi(Rational256 x) => Rational<Int128>.SinPi(x._value);

        /// <inheritdoc />
        public static Rational256 Tan(Rational256 x) => Rational<Int128>.Tan(x._value);

        /// <inheritdoc />
        public static Rational256 TanPi(Rational256 x) => Rational<Int128>.TanPi(x._value);

        /// <inheritdoc />
        public static Rational256 Exp(Rational256 x) => Rational<Int128>.Exp(x._value);

        /// <inheritdoc />
        public static Rational256 Exp10(Rational256 x) => Rational<Int128>.Exp10(x._value);

        /// <inheritdoc />
        public static Rational256 Exp2(Rational256 x) => Rational<Int128>.Exp2(x._value);

        /// <inheritdoc />
        public static Rational256 Log(Rational256 x) => Rational<Int128>.Log(x._value);

        /// <inheritdoc />
        public static Rational256 Log(Rational256 x, Rational256 newBase) => Rational<Int128>.Log(x._value, newBase._value);

        /// <inheritdoc />
        public static Rational256 Log10(Rational256 x) => Rational<Int128>.Log10(x._value);

        /// <inheritdoc />
        public static Rational256 Log2(Rational256 x) => Rational<Int128>.Log2(x._value);

        /// <inheritdoc />
        public static Rational256 Pow(Rational256 x, Rational256 y) => Rational<Int128>.Pow(x._value, y._value);

        /// <inheritdoc />
        public static Rational256 Atan2(Rational256 y, Rational256 x) => Rational<Int128>.Atan2(y._value, x._value);

        /// <inheritdoc />
        public static Rational256 Atan2Pi(Rational256 y, Rational256 x) => Rational<Int128>.Atan2Pi(y._value, x._value);

        /// <inheritdoc />
        public static Rational256 BitDecrement(Rational256 x) => Rational<Int128>.BitDecrement(x._value);

        /// <inheritdoc />
        public static Rational256 BitIncrement(Rational256 x) => Rational<Int128>.BitIncrement(x._value);

        /// <inheritdoc />
        public static Rational256 FusedMultiplyAdd(Rational256 left, Rational256 right, Rational256 addend) => Rational<Int128>.FusedMultiplyAdd(left._value, right._value, addend._value);

        /// <inheritdoc />
        public static Rational256 Ieee754Remainder(Rational256 left, Rational256 right) => Rational<Int128>.Ieee754Remainder(left._value, right._value);

        /// <inheritdoc />
        public static int ILogB(Rational256 x) => Rational<Int128>.ILogB(x._value);

        /// <inheritdoc />
        public static Rational256 ScaleB(Rational256 x, int n) => Rational<Int128>.ScaleB(x._value, n);

        /// <inheritdoc />
        public static Rational256 Acosh(Rational256 x) => Rational<Int128>.Acosh(x._value);

        /// <inheritdoc />
        public static Rational256 Asinh(Rational256 x) => Rational<Int128>.Asinh(x._value);

        /// <inheritdoc />
        public static Rational256 Atanh(Rational256 x) => Rational<Int128>.Atanh(x._value);

        /// <inheritdoc />
        public static Rational256 Cosh(Rational256 x) => Rational<Int128>.Cosh(x._value);

        /// <inheritdoc />
        public static Rational256 Sinh(Rational256 x) => Rational<Int128>.Sinh(x._value);

        /// <inheritdoc />
        public static Rational256 Tanh(Rational256 x) => Rational<Int128>.Tanh(x._value);
    }
}
