![alt text](SolutionItems/Quantify.NET_Social.png)

# Quantify.NET

A library to make usage of quantities and unit conversions easier. 

## Strongly typed
This library provides a strongly typed way of using quantities and units.
This helps to show intent and also reduces the possibility of mistakes where one could pass the wrong quantity or unit into a method or member.

Every quantity has its own type and units:

```csharp
// Creating quantities and units
Length l = new Length(1.23, LengthUnit.Meter);
Time t = new Time(2.34, TimeUnit.Minute);
Velocity v = new Velocity(4.56, VelocityUnit.Kilo.Meter.Per.Hour);

//Cannot asign incompatible quantity, throws compile error
Acceleration a = v; 

//Cannot asign incompatible unit, throws compile error
Acceleration b = new Acceleration(9.82, VelocityUnit.Meter.Per.Second);


``` 

## Units

### Strongly typed
The library allows to create any unit without having to use strings, so no parsing is required:

```csharp
// Basic units
LengthUnit meter = LengthUnit.Meter;
AreaUnit meterSquared = AreaUnit.MeterSquared;
VelocityUnit meterPerSecond = VelocityUnit.Meter.Per.Second;
DensityUnit gramPerMeterCubed = DensityUnit.Gram.Per.MeterCubed; 

// Units with prefixes
LengthUnit milliMeter = LengthUnit.Milli.Meter;
AreaUnit kilometerSquared = AreaUnit.Kilo.MeterSquared;
VelocityUnit centimeterPerMilliSecond = VelocityUnit.Centi.Meter.Per.Milli.Second;
DensityUnit microgramPerDecaLiter = DensityUnit.Micro.Gram.Per.Deca.Liter;
```

### Parsing
Ofcourse parsing is still available:

```csharp
// Parsing of units
DensityUnit d1 = DensityUnit.Parse("kg/m3");

if (DensityUnit.TryParse("kg/m3", out DensityUnit d2))
{
  Console.WriteLine("kg/m3 is a valid density unit.");
}
```

### Formatting
Units also contain some useful formatting:
```csharp

DensityUnit d = DensityUnit.Kilo.Gram.Per.MeterCubed;

Console.WriteLine(d.ToString()); // Prints "kg.m^-3"
Console.WriteLine(d.ToString("S")); // Prints "kg/m^3"
Console.WriteLine(d.ToString("s")); // Prints "kg/m³"
Console.WriteLine(d.ToString("L")); // Prints "kilogram per meter cubed"
Console.WriteLine(d.ToString("RS")); // Prints "kg.m^-3"
Console.WriteLine(d.ToString("Rs")); // Prints "kg·m^⁻³"

```

Valid formattings for the unit part are:
| Format      | Description                                             | Example
| ----------- | ------------------------------------------------------- | -------
| empty or D  | **D**efault                                             | Same value as at creation time (Units from static properties are default RS)
| S           | **S**hort unit                                          | m/s^2
| s           | Short unit with **s**uperscript                         | m/s²
| L           | **L**ong unit (unit name)                               | meter per second squared
| RS          | **R**eciprocal **S**hort format                         | m.s^-2
| Rs          | **R**eciprocal short format with **s**uperscript        | m·s⁻²

## Quantities

### Conversions
This library allows for easy conversion between units

```csharp
Length centimeters = new Length(42, LengthUnit.Centi.Meter);

// convert to a specified other unit
Length millimeters = centimeters.AsUnit(LengthUnit.Milli.Meter); 

//prints "420 mm"
Console.WriteLine(millimeters.ToString()); 

// convert to the SI unit of this quantity (For length this is meters)
Length si = centimeters.AsSI(); 

//prints "0.42 m"
Console.WriteLine(si.ToString()); 
```

### Formatting
Every quantity supports string formatting to multiple representations by combining format options for floating point numbers with the format options of units.
Note that some floating point format options are not allowed (e.g. "C" (Currency) and "P" (Percentage))

```csharp
Acceleration a = new Acceleration(1.23456, AccelerationUnit.Meter.Per.SecondSquared);

//default ToString formats the quantity using the given unit abbreviation at creation time
//prints "1.23456 m.s^-2"
Console.WriteLine(a.ToString())

//ToString allows for double formatting the quantity value in the same way a normal double can be formatted
//prints "1.235 m.s^-2"
Console.WriteLine(a.ToString("0.0##"))

//ToString allows for representing the unit using it's full name 
//prints "1.23456 meter per second squared"
Console.WriteLine(a.ToString("L"))

//ToString allows for representing the unit using superscript numbers
//prints "1.23456 m·s⁻²"
Console.WriteLine(a.ToString("s"))

//double formatting and unit formatting can be combined
//prints "01.23 meter per second squared"
Console.WriteLine(a.ToString("00.00:L"))
//prints "1.2346 m.s^-2"
Console.WriteLine(a.ToString("G5:RS"))
```

### Arithmetics
TODO

### Equality
TODO

## Benchmarks
The conversion time depends on a number of factors, of wich one is the complexity of the unit.
The more complex the unit, the longer the conversion takes.

Below the difference is shown between conversion times vs the amount of unit 'parts'.
For example, the unit 'N' consists of only 1 part, but the equivalent unit expressed in SI dimensions 'kg.m.s^-2' consists of 3 parts (kg, m, and s^-2)
Conversions to and from 'kg.m.s^-2' will take longer than conversions to and from 'N'.

``` ini
Based on Quantify.NET V0.0.0-Preview-001

BenchmarkDotNet=v0.13.1, OS=Windows 10.0.19042.1466 (20H2/October2020Update)
Intel Core i7-4790K CPU 4.00GHz (Haswell), 1 CPU, 8 logical and 4 physical cores
.NET SDK=6.0.101
  [Host]     : .NET 6.0.1 (6.0.121.56705), X64 RyuJIT
  DefaultJob : .NET 6.0.1 (6.0.121.56705), X64 RyuJIT


```
|                         Method |        Mean |       Error |      StdDev | Ratio | RatioSD |   Gen 0 | Allocated |
|------------------------------- |------------:|------------:|------------:|------:|--------:|--------:|----------:|
| &#39;Quantity composed of 4 units&#39; | 71,442.9 ns |   723.29 ns |   641.18 ns | 84.14 |    1.22 | 15.3809 |     63 KB |
| &#39;Quantity composed of 3 units&#39; | 54,710.6 ns | 1,032.35 ns | 1,104.60 ns | 64.31 |    1.46 | 11.8408 |     49 KB |
| &#39;Quantity composed of 2 units&#39; | 25,340.3 ns |   187.27 ns |   166.01 ns | 29.84 |    0.30 |  5.8289 |     24 KB |
|  &#39;Quantity composed of 1 unit&#39; |    848.7 ns |     7.76 ns |     7.26 ns |  1.00 |    0.00 |  0.4015 |      2 KB |



## Precision
TODO


