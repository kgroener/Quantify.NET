![alt text](SolutionItems/Quantify.NET_Social.png)

# Quantify.NET

A library to make usages of quantities easier and safer. 

## Key Features

- **Strongly typed quantities and units**: Quantify.NET uses a strongly typed approach to quantities and units. This means, for example, that you can't pass a length to a mass parameter. Reducing the risk of errors in your code.
- **Unit conversion**: Quantify.NET can convert quantities to other units. This is done by using the `ConvertTo` method.
- **Complex unit builders**: Quantify.NET supports building complex units. For example, the SI unit of Power can be described as kg * m^2 / s\^-3 and can be build using Quantify.NET using `PowerUnit.Kilo.Gram.Meter.Squared.Per.Second.Cubed`.
- **Parsing**: Quantify.NET supports parsing of quantities and units. This can be done using the `Parse` or `TryParse` methods.
- **Arithmetic operations**: Quantities support arithmetic operations on quantities. This includes addition, subtraction, multiplication and division. 
- **Comparison**: Quantities can be compared with each other with respect to units. (e.g. 5 cm == 0.05 m)

## Installation

### NuGet
```
Install-Package Quantify.NET
```

## Usage

### Basic usage
```csharp
using Quantify.Quantities;
using Quantify.Quantities.Units;

// Create a new quantity
var length = new Length(5, LengthUnit.Meter);

// Convert the quantity to another unit
var lengthInFeet = length.ConvertTo(LengthUnit.Foot);
```

### Complex units
```csharp

using Quantify.Quantities;
using Quantify.Quantities.Units;

// Create more complex units (1 Watt == 1 kg * m^2 / s^3))
var power = new Power(5, PowerUnit.Kilo.Gram.Meter.Squared.Per.Second.Cubed);

// Convert the quantity to another unit in logarithmic scale (dBm)
var powerInDecibelMilliwatts = power.ConvertTo(PowerUnit.DecibelMilliwatt);

```
### Parsing
```csharp
using Quantify.Quantities;
using Quantify.Quantities.Units;

// Parse a quantity
var length = Length.Parse("5 m");

// Parse a unit
var lengthUnit = LengthUnit.Parse("m");
var powerUnit = PowerUnit.Parse("kg.m².s⁻³");

```

### Arithmetic operations
```csharp

using Quantify.Quantities;
using Quantify.Quantities.Units;

// Create a new quantity
var length1 = new Length(5, LengthUnit.Meter);
var length2 = new Length(10, LengthUnit.Meter);

// Add two quantities
var length3 = length1 + length2;

// Subtract two quantities
var length4 = length1 - length2;

// Multiply a quantity with a scalar
var length5 = length1 * 5;

// Divide a quantity by a scalar
var length6 = length1 / 5;

```

### Comparison
```csharp

using Quantify.Quantities;
using Quantify.Quantities.Units;

// Create quantities
var length1 = new Length(5, LengthUnit.Meter);
var length2 = new Length(5, LengthUnit.Centi.Meter);

// Compare two quantities with respect of the unit
var isLength1GreaterThanLength2 = length1 > length2; // true
var isLength1LessThanLength2 = length1 < length2; // false
var isLength1EqualToLength2 = length1 == length2; // false

```

## Supported quantities

### SI
- Amount of substance
- Electric current
- Length
- Luminous intensity
- Mass
- Temperature
- Time

### Derived quantities
- Acceleration
- Energy
- Force
- Mass flow
- Power
- Velocity

### Roadmap

- Add all quantities from https://en.wikipedia.org/wiki/List_of_physical_quantities


## License

Quantify.NET is licensed under the Apache License 2 License. See [LICENSE](LICENSE.md) for details.