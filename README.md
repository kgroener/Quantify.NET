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

### Supported Quantities
The supported quantities are as follows, in alphabetical order:

Quantify.NET supports over 98 different quantities!
Below is a list of all supported quantities, alphabetically ordered:
|Quantity|SI unit|Description|Link
|---|---:|---:|---:
|Absackle|m.s^6|description|link
|Abseleration|m.s^3|description|link
|Absement|m.s|description|link
|Abserk|m.s^4|description|link
|Absity|m.s^2|description|link
|Absnap|m.s^5|description|link
|Absop|m.s^7|description|link
|AbsorbedDose|Gy|description|link
|AbsorbedDoseRate|Gy.s^-1|description|link
|Acceleration|m.s^-2|description|link
|AmountOfSubstance|mol|description|link
|Angle|rad|description|link
|AngularAcceleration|rad.s^-2|description|link
|AngularMomentum|kg.m^2.s^-1|description|link
|AngularVelocity|rad.s^-1|description|link
|Area|m^2|description|link
|AreaDensity|kg.m^-2|description|link
|CentrifugalForce|N.rad|description|link
|ChemicalPotential|J.mol^-1|description|link
|Crackle|m.s^-5|description|link
|Density|kg.l^-1|description|link
|DynamicViscosity|Pa.s|description|link
|ElectricalCapacitance|F|description|link
|ElectricalConductance|S|description|link
|ElectricalConductivity|S.m^-1|description|link
|ElectricalFieldStrength|V.m^-1|description|link
|ElectricalInductance|H|description|link
|ElectricalResistance|Ω|description|link
|ElectricalResistivity|Ω.m|description|link
|ElectricCharge|C|description|link
|ElectricChargeDensity|C.m^-3|description|link
|ElectricCurrent|A|description|link
|ElectricCurrentDensity|A.m^-2|description|link
|ElectricDisplacementField|C.m^-2|description|link
|ElectricPotential|V|description|link
|Energy|J|description|link
|EnergyDensity|J.m^-3|description|link
|Entropy|J.K^-1|description|link
|EquivalentDose|Sv|description|link
|Force|N|description|link
|Frequency|Hz|description|link
|HalfLife|s|description|link
|Heat|J|description|link
|HeatCapacity|J.K^-1|description|link
|HeatFluxDensity|W.m^-2|description|link
|Illuminance|lx|description|link
|Impedance|Ω|description|link
|Impulse|N.s|description|link
|Intensity|W.m^-2|description|link
|Irradiance|W.m^-2|description|link
|Jerk|m.s^-3|description|link
|KinematicViscosity|m^2.s^-1|description|link
|Length|m|description|link
|LinearDensity|kg.m^-1|description|link
|LuminousFlux|lm|description|link
|LuminousIntensity|cd|description|link
|MagneticFieldStrength|A.m^-1|description|link
|MagneticFlux|Wb|description|link
|MagneticFluxDensity|T|description|link
|MagneticReluctance|H^-1|description|link
|Magnetization|A.m^-1|description|link
|Mass|kg|description|link
|MassFlow|kg.s^-1|description|link
|MolarConcentration|mol.m^-3|description|link
|MolarEnergy|J.mol^-1|description|link
|MolarEntropy|J.K^-1.mol|description|link
|MolarHeatCapacity|J.K^-1.mol^-1|description|link
|MomentOfInertia|kg.m^2|description|link
|Momentum|kg.m.s^-1|description|link
|OpticalPower|dpt|description|link
|Permeability|H.m^-1|description|link
|Permittivity|F.m^-1|description|link
|Pop|m.s^-6|description|link
|Power|W|description|link
|Pressure|Pa|description|link
|Radiance|W.sr^-1.m^-2|description|link
|RadiantIntensity|W.sr^-1|description|link
|Radioactivity|Bq|description|link
|ReactionRate|mol.m^-3.s^-1|description|link
|Snap|m.s^-4|description|link
|SolidAngle|sr|description|link
|SpecificHeatCapacity|J.K^-1.kg^-1|description|link
|Temperature|K|description|link
|ThermalConductivity|W.m^-1.K^-1|description|link
|ThermalInsulance|m^2.K.W^-1|description|link
|ThermalResistance|K.W^-1|description|link
|ThermalResistivity|K.m.W^-1|description|link
|Time|s|description|link
|Velocity|m.s^-1|description|link
|Volume|m^3|description|link
|VolumeFlow|m^3.s^-1|description|link
|Work|J|description|link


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


