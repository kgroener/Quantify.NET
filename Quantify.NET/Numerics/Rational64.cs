using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Numerics;

namespace Quantify.NET.Numerics
{
    /// <summary>
    ///     A 64-bit rational number, stored as a reduced fraction of two <see cref="int"/> values.
    ///     Values that can not be represented exactly are approximated by the closest representable fraction.
    /// </summary>
    [DebuggerDisplay("{Numerator}/{Denominator} * 2^{Exponent}")]
    public readonly struct Rational64 : IRationalValue<Rational64, int>
    {
        private readonly Rational<int> _value;

        private Rational64(Rational<int> value)
        {
            _value = value;
        }

        /// <summary>Creates a new rational number representing <paramref name="value"/></summary>
        public Rational64(int value)
        {
            _value = new Rational<int>(value);
        }

        /// <summary>Creates a new rational number representing <paramref name="numerator"/> / <paramref name="denominator"/></summary>
        public Rational64(int numerator, int denominator)
        {
            _value = new Rational<int>(numerator, denominator);
        }

        /// <inheritdoc cref="Rational{TInt}.Numerator"/>
        public int Numerator => _value.Numerator;

        /// <inheritdoc cref="Rational{TInt}.Denominator"/>
        public int Denominator => _value.Denominator;

        /// <inheritdoc cref="Rational{TInt}.Exponent"/>
        public int Exponent => _value.Exponent;

        /// <inheritdoc />
        BigInteger IRationalValue.MaxComponent => MaxComponent;

        /// <inheritdoc />
        public static IRationalValue Create(BigInteger a, BigInteger b)
        {
            return new Rational64(Rational<int>.Create(a, b, 0));
        }

        int IRationalValue.Exponent => _value.Exponent;

        /// <summary>The underlying generic rational value</summary>
        public Rational<int> Value => _value;

        BigInteger IRationalValue.NumeratorValue => ((IRationalValue)_value).NumeratorValue;

        BigInteger IRationalValue.DenominatorValue => ((IRationalValue)_value).DenominatorValue;

        /// <inheritdoc cref="Rational{TInt}.Zero"/>
        public static Rational64 Zero => new(Rational<int>.Zero);

        /// <inheritdoc cref="Rational{TInt}.One"/>
        public static Rational64 One => new(Rational<int>.One);

        /// <inheritdoc cref="Rational{TInt}.NegativeOne"/>
        public static Rational64 NegativeOne => new(Rational<int>.NegativeOne);

        /// <inheritdoc cref="Rational{TInt}.NaN"/>
        public static Rational64 NaN => new(Rational<int>.NaN);

        /// <inheritdoc cref="Rational{TInt}.PositiveInfinity"/>
        public static Rational64 PositiveInfinity => new(Rational<int>.PositiveInfinity);

        /// <inheritdoc cref="Rational{TInt}.NegativeInfinity"/>
        public static Rational64 NegativeInfinity => new(Rational<int>.NegativeInfinity);

        /// <inheritdoc cref="Rational{TInt}.NegativeZero"/>
        public static Rational64 NegativeZero => new(Rational<int>.NegativeZero);

        /// <inheritdoc cref="Rational{TInt}.MaxComponent"/>
        public static int MaxComponent => Rational<int>.MaxComponent;

        /// <summary>
        ///   The largest representable rational number, which is ~2.283596E+046
        /// </summary>
        public static Rational64 MaxValue => new(Rational<int>.MaxValue);

        /// <summary>
        ///  The smallest representable rational number, which is ~-2.283596E+046
        /// </summary>
        public static Rational64 MinValue => new(Rational<int>.MinValue);

        /// <inheritdoc cref="Rational{TInt}.Epsilon"/>
        public static Rational64 Epsilon => new(Rational<int>.Epsilon);

        /// <inheritdoc cref="Rational{TInt}.Pi"/>
        public static Rational64 Pi => new(Rational<int>.Pi);

        /// <inheritdoc cref="Rational{TInt}.E"/>
        public static Rational64 E => new(Rational<int>.E);

        /// <inheritdoc cref="Rational{TInt}.Tau"/>
        public static Rational64 Tau => new(Rational<int>.Tau);

        static int INumberBase<Rational64>.Radix => 2;

        static Rational64 IAdditiveIdentity<Rational64, Rational64>.AdditiveIdentity => Zero;

        static Rational64 IMultiplicativeIdentity<Rational64, Rational64>.MultiplicativeIdentity => One;

        /// <summary>Converts the generic rational value to a <see cref="Rational64"/></summary>
        public static implicit operator Rational64(Rational<int> value) => new(value);

        /// <summary>Converts a <see cref="Rational64"/> to the generic rational value</summary>
        public static implicit operator Rational<int>(Rational64 value) => value._value;

        /// <summary>Converts an integer to a rational number</summary>
        public static implicit operator Rational64(int value) => new(value);

        /// <summary>Converts a double to the closest representable rational number</summary>
        public static implicit operator Rational64(double value) => new((Rational<int>)value);

        /// <summary>Converts a decimal to the closest representable rational number</summary>
        public static implicit operator Rational64(decimal value) => new((Rational<int>)value);

        /// <summary>Converts a rational number to a double</summary>
        public static explicit operator double(Rational64 value) => (double)value._value;

        /// <summary>Converts a rational number to a float</summary>
        public static explicit operator float(Rational64 value) => (float)value._value;

        /// <summary>Converts a rational number to a decimal</summary>
        public static explicit operator decimal(Rational64 value) => (decimal)value._value;

        /// <inheritdoc/>
        public static Rational64 operator +(Rational64 value) => value;

        /// <inheritdoc/>
        public static Rational64 operator -(Rational64 value) => new(-value._value);

        /// <inheritdoc/>
        public static Rational64 operator +(Rational64 left, Rational64 right) => new(left._value + right._value);

        /// <inheritdoc/>
        public static Rational64 operator -(Rational64 left, Rational64 right) => new(left._value - right._value);

        /// <inheritdoc/>
        public static Rational64 operator *(Rational64 left, Rational64 right) => new(left._value * right._value);

        /// <inheritdoc/>
        public static Rational64 operator /(Rational64 left, Rational64 right) => new(left._value / right._value);

        /// <inheritdoc/>
        public static Rational64 operator %(Rational64 left, Rational64 right) => new(left._value % right._value);

        /// <inheritdoc/>
        public static Rational64 operator ++(Rational64 value) => new(value._value + Rational<int>.One);

        /// <inheritdoc/>
        public static Rational64 operator --(Rational64 value) => new(value._value - Rational<int>.One);

        /// <inheritdoc/>
        public static bool operator ==(Rational64 left, Rational64 right) => left._value == right._value;

        /// <inheritdoc/>
        public static bool operator !=(Rational64 left, Rational64 right) => left._value != right._value;

        /// <inheritdoc/>
        public static bool operator <(Rational64 left, Rational64 right) => left._value < right._value;

        /// <inheritdoc/>
        public static bool operator >(Rational64 left, Rational64 right) => left._value > right._value;

        /// <inheritdoc/>
        public static bool operator <=(Rational64 left, Rational64 right) => left._value <= right._value;

        /// <inheritdoc/>
        public static bool operator >=(Rational64 left, Rational64 right) => left._value >= right._value;

        /// <inheritdoc/>
        public int CompareTo(Rational64 other) => _value.CompareTo(other._value);

        /// <inheritdoc/>
        public int CompareTo(object? obj)
        {
            return obj switch
            {
                null => 1,
                Rational64 other => CompareTo(other),
                _ => throw new ArgumentException($"Object must be of type {nameof(Rational64)}", nameof(obj)),
            };
        }

        /// <inheritdoc/>
        public bool Equals(Rational64 other) => _value.Equals(other._value);

        /// <inheritdoc/>
        public override bool Equals([NotNullWhen(true)] object? obj) => obj is Rational64 other && Equals(other);

        /// <inheritdoc/>
        public override int GetHashCode() => _value.GetHashCode();

        /// <inheritdoc/>
        public static Rational64 Abs(Rational64 value) => new(Rational<int>.Abs(value._value));

        /// <inheritdoc/>
        public static bool IsCanonical(Rational64 value) => true;

        /// <inheritdoc/>
        public static bool IsComplexNumber(Rational64 value) => false;

        /// <inheritdoc/>
        public static bool IsEvenInteger(Rational64 value) => Rational<int>.IsEvenInteger(value._value);

        /// <inheritdoc/>
        public static bool IsFinite(Rational64 value) => Rational<int>.IsFinite(value._value);

        /// <inheritdoc/>
        public static bool IsImaginaryNumber(Rational64 value) => false;

        /// <inheritdoc/>
        public static bool IsInfinity(Rational64 value) => Rational<int>.IsInfinity(value._value);

        /// <inheritdoc/>
        public static bool IsInteger(Rational64 value) => Rational<int>.IsInteger(value._value);

        /// <inheritdoc/>
        public static bool IsNaN(Rational64 value) => Rational<int>.IsNaN(value._value);

        /// <inheritdoc/>
        public static bool IsNegative(Rational64 value) => Rational<int>.IsNegative(value._value);

        /// <inheritdoc/>
        public static bool IsNegativeInfinity(Rational64 value) => Rational<int>.IsNegativeInfinity(value._value);

        /// <inheritdoc/>
        public static bool IsNormal(Rational64 value) => Rational<int>.IsNormal(value._value);

        /// <inheritdoc/>
        public static bool IsOddInteger(Rational64 value) => Rational<int>.IsOddInteger(value._value);

        /// <inheritdoc/>
        public static bool IsPositive(Rational64 value) => Rational<int>.IsPositive(value._value);

        /// <inheritdoc/>
        public static bool IsPositiveInfinity(Rational64 value) => Rational<int>.IsPositiveInfinity(value._value);

        /// <inheritdoc/>
        public static bool IsRealNumber(Rational64 value) => Rational<int>.IsRealNumber(value._value);

        /// <inheritdoc/>
        public static bool IsSubnormal(Rational64 value) => Rational<int>.IsSubnormal(value._value);

        /// <inheritdoc/>
        public static bool IsZero(Rational64 value) => Rational<int>.IsZero(value._value);

        /// <inheritdoc/>
        public static Rational64 MaxMagnitude(Rational64 x, Rational64 y) => new(Rational<int>.MaxMagnitude(x._value, y._value));

        /// <inheritdoc/>
        public static Rational64 MaxMagnitudeNumber(Rational64 x, Rational64 y) => new(Rational<int>.MaxMagnitudeNumber(x._value, y._value));

        /// <inheritdoc/>
        public static Rational64 MinMagnitude(Rational64 x, Rational64 y) => new(Rational<int>.MinMagnitude(x._value, y._value));

        /// <inheritdoc/>
        public static Rational64 MinMagnitudeNumber(Rational64 x, Rational64 y) => new(Rational<int>.MinMagnitudeNumber(x._value, y._value));

        /// <inheritdoc/>
        public static Rational64 Round(Rational64 x, int digits, MidpointRounding mode) => new(Rational<int>.Round(x._value, digits, mode));

        /// <inheritdoc/>
        public static Rational64 Round(Rational64 x) => new(Rational<int>.Round(x._value));

        /// <inheritdoc/>
        public static Rational64 Round(Rational64 x, int digits) => new(Rational<int>.Round(x._value, digits));

        /// <inheritdoc/>
        public static Rational64 Round(Rational64 x, MidpointRounding mode) => new(Rational<int>.Round(x._value, mode));

        /// <inheritdoc/>
        public static Rational64 Ceiling(Rational64 x) => new(Rational<int>.Ceiling(x._value));

        /// <inheritdoc/>
        public static Rational64 Floor(Rational64 x) => new(Rational<int>.Floor(x._value));

        /// <inheritdoc/>
        public static Rational64 Truncate(Rational64 x) => new(Rational<int>.Truncate(x._value));

        int IFloatingPoint<Rational64>.GetExponentByteCount() => ((IFloatingPoint<Rational<int>>)_value).GetExponentByteCount();

        int IFloatingPoint<Rational64>.GetExponentShortestBitLength() => ((IFloatingPoint<Rational<int>>)_value).GetExponentShortestBitLength();

        int IFloatingPoint<Rational64>.GetSignificandBitLength() => ((IFloatingPoint<Rational<int>>)_value).GetSignificandBitLength();

        int IFloatingPoint<Rational64>.GetSignificandByteCount() => ((IFloatingPoint<Rational<int>>)_value).GetSignificandByteCount();

        bool IFloatingPoint<Rational64>.TryWriteExponentBigEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<int>>)_value).TryWriteExponentBigEndian(destination, out bytesWritten);

        bool IFloatingPoint<Rational64>.TryWriteExponentLittleEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<int>>)_value).TryWriteExponentLittleEndian(destination, out bytesWritten);

        bool IFloatingPoint<Rational64>.TryWriteSignificandBigEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<int>>)_value).TryWriteSignificandBigEndian(destination, out bytesWritten);

        bool IFloatingPoint<Rational64>.TryWriteSignificandLittleEndian(Span<byte> destination, out int bytesWritten) => ((IFloatingPoint<Rational<int>>)_value).TryWriteSignificandLittleEndian(destination, out bytesWritten);

        static bool INumberBase<Rational64>.TryConvertFromChecked<TOther>(TOther value, out Rational64 result) => TryConvertFrom(value, out result);

        static bool INumberBase<Rational64>.TryConvertFromSaturating<TOther>(TOther value, out Rational64 result) => TryConvertFrom(value, out result);

        static bool INumberBase<Rational64>.TryConvertFromTruncating<TOther>(TOther value, out Rational64 result) => TryConvertFrom(value, out result);

        static bool INumberBase<Rational64>.TryConvertToChecked<TOther>(Rational64 value, [MaybeNullWhen(false)] out TOther result) => value._value.TryConvertTo(RationalConversionMode.Checked, out result);

        static bool INumberBase<Rational64>.TryConvertToSaturating<TOther>(Rational64 value, [MaybeNullWhen(false)] out TOther result) => value._value.TryConvertTo(RationalConversionMode.Saturating, out result);

        static bool INumberBase<Rational64>.TryConvertToTruncating<TOther>(Rational64 value, [MaybeNullWhen(false)] out TOther result) => value._value.TryConvertTo(RationalConversionMode.Truncating, out result);

        private static bool TryConvertFrom<TOther>(TOther value, out Rational64 result)
            where TOther : INumberBase<TOther>
        {
            var success = Rational<int>.TryConvertFrom(value, out var converted);
            result = new(converted);
            return success;
        }

        /// <summary>
        /// Converts the string representation of a rational number to its equivalent Rational64 value.
        /// </summary>
        /// <param name="s">The string to parse.</param>
        /// <returns>A Rational64 value equivalent to <paramref name="s"/>.</returns>
        public static Rational64 Parse(string s) => Parse(s, null);

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational64 Parse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider) => new(Rational<int>.Parse(s, style, provider));

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational64 Parse(string s, NumberStyles style, IFormatProvider? provider) => new(Rational<int>.Parse(s, style, provider));

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational64 Parse(ReadOnlySpan<char> s, IFormatProvider? provider) => new(Rational<int>.Parse(s, provider));

        /// <inheritdoc cref="Rational{TInt}.Parse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?)"/>
        public static Rational64 Parse(string s, IFormatProvider? provider) => new(Rational<int>.Parse(s, provider));

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse(ReadOnlySpan<char> s, NumberStyles style, IFormatProvider? provider, out Rational64 result)
        {
            var success = Rational<int>.TryParse(s, style, provider, out var parsed);
            result = new(parsed);
            return success;
        }

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse([NotNullWhen(true)] string? s, NumberStyles style, IFormatProvider? provider, out Rational64 result)
        {
            var success = Rational<int>.TryParse(s, style, provider, out var parsed);
            result = new(parsed);
            return success;
        }

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out Rational64 result) => TryParse(s, NumberStyles.Float, provider, out result);

        /// <inheritdoc cref="Rational{TInt}.TryParse(ReadOnlySpan{char}, NumberStyles, IFormatProvider?, out Rational{TInt})"/>
        public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out Rational64 result) => TryParse(s, NumberStyles.Float, provider, out result);

        /// <inheritdoc/>
        public override string ToString() => _value.ToString();

        /// <inheritdoc cref="Rational{TInt}.ToString(string?, IFormatProvider?)"/>
        public string ToString(string? format, IFormatProvider? formatProvider) => _value.ToString(format, formatProvider);

        /// <inheritdoc/>
        public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider? provider) => _value.TryFormat(destination, out charsWritten, format, provider);

         /// <inheritdoc />
        public static Rational64 Cbrt(Rational64 x) => Rational<int>.Cbrt(x._value);

        /// <inheritdoc />
        public static Rational64 Hypot(Rational64 x, Rational64 y) => Rational<int>.Hypot(x._value, y._value);

        /// <inheritdoc />
        public static Rational64 RootN(Rational64 x, int n) => Rational<int>.RootN(x._value, n);

        /// <inheritdoc />
        public static Rational64 Sqrt(Rational64 x) => Rational<int>.Sqrt(x._value);

        /// <inheritdoc />
        public static Rational64 Acos(Rational64 x) => Rational<int>.Acos(x._value);

        /// <inheritdoc />
        public static Rational64 AcosPi(Rational64 x) => Rational<int>.AcosPi(x._value);

        /// <inheritdoc />
        public static Rational64 Asin(Rational64 x) => Rational<int>.Asin(x._value);

        /// <inheritdoc />
        public static Rational64 AsinPi(Rational64 x) => Rational<int>.AsinPi(x._value);

        /// <inheritdoc />
        public static Rational64 Atan(Rational64 x) => Rational<int>.Atan(x._value);

        /// <inheritdoc />
        public static Rational64 AtanPi(Rational64 x) => Rational<int>.AtanPi(x._value);

        /// <inheritdoc />
        public static Rational64 Cos(Rational64 x) => Rational<int>.Cos(x._value);

        /// <inheritdoc />
        public static Rational64 CosPi(Rational64 x) => Rational<int>.CosPi(x._value);

        /// <inheritdoc />
        public static Rational64 Sin(Rational64 x) => Rational<int>.Sin(x._value);

        /// <inheritdoc />
        public static (Rational64 Sin, Rational64 Cos) SinCos(Rational64 x) => Rational<int>.SinCos(x._value);

        /// <inheritdoc />
        public static (Rational64 SinPi, Rational64 CosPi) SinCosPi(Rational64 x) => Rational<int>.SinCosPi(x._value);

        /// <inheritdoc />
        public static Rational64 SinPi(Rational64 x) => Rational<int>.SinPi(x._value);

        /// <inheritdoc />
        public static Rational64 Tan(Rational64 x) => Rational<int>.Tan(x._value);

        /// <inheritdoc />
        public static Rational64 TanPi(Rational64 x) => Rational<int>.TanPi(x._value);

        /// <inheritdoc />
        public static Rational64 Exp(Rational64 x) => Rational<int>.Exp(x._value);

        /// <inheritdoc />
        public static Rational64 Exp10(Rational64 x) => Rational<int>.Exp10(x._value);

        /// <inheritdoc />
        public static Rational64 Exp2(Rational64 x) => Rational<int>.Exp2(x._value);

        /// <inheritdoc />
        public static Rational64 Log(Rational64 x) => Rational<int>.Log(x._value);

        /// <inheritdoc />
        public static Rational64 Log(Rational64 x, Rational64 newBase) => Rational<int>.Log(x._value, newBase._value);

        /// <inheritdoc />
        public static Rational64 Log10(Rational64 x) => Rational<int>.Log10(x._value);

        /// <inheritdoc />
        public static Rational64 Log2(Rational64 x) => Rational<int>.Log2(x._value);

        /// <inheritdoc />
        public static Rational64 Pow(Rational64 x, Rational64 y) => Rational<int>.Pow(x._value, y._value);

        /// <inheritdoc />
        public static Rational64 Atan2(Rational64 y, Rational64 x) => Rational<int>.Atan2(y._value, x._value);

        /// <inheritdoc />
        public static Rational64 Atan2Pi(Rational64 y, Rational64 x) => Rational<int>.Atan2Pi(y._value, x._value);

        /// <inheritdoc />
        public static Rational64 BitDecrement(Rational64 x) => Rational<int>.BitDecrement(x._value);

        /// <inheritdoc />
        public static Rational64 BitIncrement(Rational64 x) => Rational<int>.BitIncrement(x._value);

        /// <inheritdoc />
        public static Rational64 FusedMultiplyAdd(Rational64 left, Rational64 right, Rational64 addend) => Rational<int>.FusedMultiplyAdd(left._value, right._value, addend._value);

        /// <inheritdoc />
        public static Rational64 Ieee754Remainder(Rational64 left, Rational64 right) => Rational<int>.Ieee754Remainder(left._value, right._value);

        /// <inheritdoc />
        public static int ILogB(Rational64 x) => Rational<int>.ILogB(x._value);

        /// <inheritdoc />
        public static Rational64 ScaleB(Rational64 x, int n) => Rational<int>.ScaleB(x._value, n);

        /// <inheritdoc />
        public static Rational64 Acosh(Rational64 x) => Rational<int>.Acosh(x._value);

        /// <inheritdoc />
        public static Rational64 Asinh(Rational64 x) => Rational<int>.Asinh(x._value);

        /// <inheritdoc />
        public static Rational64 Atanh(Rational64 x) => Rational<int>.Atanh(x._value);

        /// <inheritdoc />
        public static Rational64 Cosh(Rational64 x) => Rational<int>.Cosh(x._value);

        /// <inheritdoc />
        public static Rational64 Sinh(Rational64 x) => Rational<int>.Sinh(x._value);

        /// <inheritdoc />
        public static Rational64 Tanh(Rational64 x) => Rational<int>.Tanh(x._value);
    }
}
