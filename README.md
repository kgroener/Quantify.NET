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

|Quantity|SI unit|Description|Link
|---|---:|---:|:---
|Absackle|m.s^6|Absackle is the sixth time-integral of displacement|[link](https://en.wikipedia.org/wiki/Absement#Higher_integrals)
|Abseleration|m.s^3|Abseleration is the third time-integral of displacement|[link](https://en.wikipedia.org/wiki/Absement#Higher_integrals)
|Absement|m.s|Absement is the first time-integral of displacement|[link](https://en.wikipedia.org/wiki/Absement#Higher_integrals)
|Abserk|m.s^4|Abserk is the fourth time-integral of displacement|[link](https://en.wikipedia.org/wiki/Absement#Higher_integrals)
|Absity|m.s^2|Absity is the second time-integral of displacement|[link](https://en.wikipedia.org/wiki/Absement#Higher_integrals)
|Absnap|m.s^5|Absnap is the fifth time-integral of displacement|[link](https://en.wikipedia.org/wiki/Absement#Higher_integrals)
|Absop|m.s^7|Absop is the seventh time-integral of displacement|[link](https://en.wikipedia.org/wiki/Absement#Higher_integrals)
|AbsorbedDose|Gy|Absorbed dose represents the energy per unit of mass deposited by ionizing radiation in living matter|[link](https://en.wikipedia.org/wiki/Absorbed_dose)
|AbsorbedDoseRate|Gy.s^-1|Absorbed dose rate is the absorbed dose per unit of time|[link](https://en.wikipedia.org/wiki/Absorbed_dose)
|Acceleration|m.s^-2|Acceleration is the rate of change of the velocity of an object with respect to time.|[link](https://en.wikipedia.org/wiki/Acceleration)
|Action|J/Hz|Action is a quantity that describes how the balance of kinetic versus potential energy of a physical system changes with trajectory. | [link](https://en.wikipedia.org/wiki/Action_(physics)) 
|AmountOfSubstance|mol|Represents the quantity of amount of substance, the number of particles in a sample.|[link](https://en.wikipedia.org/wiki/Amount_of_substance)
|Angle|rad|The ratio of circular arc length to radius|[link](https://en.wikipedia.org/wiki/Angle)
|AngularAcceleration|rad.s^-2|The time rate of change of angular velocity|[link](https://en.wikipedia.org/wiki/Angular_acceleration)
|AngularMomentum|kg.m^2.s^-1|Angular momentum describes the rotary intertia of an object or system about an axis.|[link](https://en.wikipedia.org/wiki/Angular_momentum)
|AngularVelocity|rad.s^-1|description|TODO
|Area|m^2|description|link
|AreaDensity|kg.m^-2|description|TODO
|CentrifugalForce|N.rad|description|TODO
|ChemicalPotential|J.mol^-1|description|TODO
|Compressibility|Pa^-1|description|TODO
|Crackle|m.s^-5|description|TODO
|Density|kg.l^-1|description|TODO
|DynamicViscosity|Pa.s|description|TODO
|ElectricalCapacitance|F|description|TODO
|ElectricalConductance|S|description|TODO
|ElectricalConductivity|S.m^-1|description|TODO
|ElectricalFieldStrength|V.m^-1|description|TODO
|ElectricalInductance|H|description|TODO
|ElectricalResistance|Ω|description|TODO
|ElectricalResistivity|Ω.m|description|TODO
|ElectricCharge|C|description|TODO
|ElectricChargeDensity|C.m^-3|description|TODO
|ElectricCurrent|A|description|link
|ElectricCurrentDensity|A.m^-2|description|TODO
|ElectricDisplacementField|C.m^-2|description|TODO
|ElectricPotential|V|description|TODO
|Energy|J|description|link
|EnergyDensity|J.m^-3|description|TODO
|Entropy|J.K^-1|description|TODO
|EquivalentDose|Sv|description|TODO
|Force|N|description|link
|Frequency|Hz|description|link
|HalfLife|s|description|TODO
|Heat|J|description|TODO
|HeatCapacity|J.K^-1|description|TODO
|HeatFluxDensity|W.m^-2|description|TODO
|Illuminance|lx|description|TODO
|Impedance|Ω|description|TODO
|Impulse|N.s|description|TODO
|Intensity|W.m^-2|description|TODO
|Irradiance|W.m^-2|description|TODO
|Jerk|m.s^-3|description|TODO
|KinematicViscosity|m^2.s^-1|description|TODO
|Length|m|description|link
|LinearDensity|kg.m^-1|description|TODO
|LuminousFlux|lm|description|TODO
|LuminousIntensity|cd|description|TODO
|MagneticFieldStrength|A.m^-1|description|TODO
|MagneticFlux|Wb|description|TODO
|MagneticFluxDensity|T|description|TODO
|MagneticReluctance|H^-1|description|TODO
|Magnetization|A.m^-1|description|TODO
|Mass|kg|description|link
|MassConcentration|kg/kg|description|link
|MassFlow|kg.s^-1|description|link
|MolarConcentration|mol.m^-3|description|TODO
|MolarEnergy|J.mol^-1|description|TODO
|MolarEntropy|J.K^-1.mol|description|TODO
|MolarHeatCapacity|J.K^-1.mol^-1|description|TODO
|MomentOfInertia|kg.m^2|description|TODO
|Momentum|kg.m.s^-1|description|TODO
|OpticalPower|dpt|description|TODO
|Permeability|H.m^-1|description|TODO
|Permittivity|F.m^-1|description|TODO
|Pop|m.s^-6|description|TODO
|Power|W|description|link
|Pressure|Pa|description|TODO
|Radiance|W.sr^-1.m^-2|description|TODO
|RadiantIntensity|W.sr^-1|description|TODO
|Radioactivity|Bq|description|TODO
|ReactionRate|mol.m^-3.s^-1|description|TODO
|Snap|m.s^-4|description|TODO
|SolidAngle|sr|description|TODO
|SpecificHeatCapacity|J.K^-1.kg^-1|description|TODO
|Temperature|K|description|link
|ThermalConductivity|W.m^-1.K^-1|description|TODO
|ThermalInsulance|m^2.K.W^-1|description|TODO
|ThermalResistance|K.W^-1|description|TODO
|ThermalResistivity|K.m.W^-1|description|TODO
|Time|s|description|link
|Velocity|m.s^-1|description|link
|Volume|m^3|description|link
|VolumeConcentration|m\^3/m^3|description|TODO
|VolumeFlow|m^3^.s^-1^|description|TODO
|Work|J|description|TODO

### Roadmap

- Add all quantities from https://en.wikipedia.org/wiki/List_of_physical_quantities


## License

Quantify.NET is licensed under the MIT License. See [LICENSE](LICENSE.md) for details.