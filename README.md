![alt text](SolutionItems/Quantify.NET_Social.png)

# Quantify.NET

A library to make usages of quantities easier and safer. 

## Key Features

- **Strongly typed quantities and units**: Quantify.NET uses a strongly typed approach to quantities and units. This means, for example, that you can't pass a length to a mass parameter. Reducing the risk of errors in your code.
- **Extensive quantity support**: Quantify.NET supports more than 100 quantities out-of-the-box. This includes common quantities like length, mass, time, temperature, and many more. See the [supported quantities](#supported-quantities) section for a complete list.
- **Extensive unit support**: Quantify.NET supports almost all imaginable units for each supported quantity. This includes common units like meter, kilogram, second, and many more. Using the unit builders, almost all units can dynamically be build. Still missing a unit? Just create a new unit by calling for example `LengthUnit.CreateCustomUnit` and pass the unit name and the conversion factor to the base unit. Or alternatively create an issue to add the unit to the library.
- **Complex unit builders**: Quantify.NET supports building complex units. For example, the SI unit of Power can be described as kg * m^2 / s\^-3 and can be build using Quantify.NET using `PowerUnit.Kilo.Gram.Meter.Squared.Per.Second.Cubed`.
- **Unit conversion**: Quantify.NET can convert quantities to other units. This is done by using the `ConvertTo` method.
- **High precision**: Quantify.NET uses rational numbers to represent quantities. This means that quantities can be represented with high precision and without rounding errors.
- **Parsing**: Quantify.NET supports parsing of quantities and units. This can be done using the `Parse` or `TryParse` methods.
- **Arithmetic operations**: Quantities support arithmetic operations on quantities. This includes addition, subtraction, multiplication and division.
- **Comparison**: Quantities can be compared with each other with respect to units. (e.g. 5 cm == 0.05 m)
- **Formatting**: Quantities and units can be formatted using standard .NET formatting strings. This includes formatting of the value and the unit.

## Installation

### NuGet
```
Install-Package Quantify.NET
```

## Usage

### Basic usage
```csharp
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

// Create a new quantity
Length meters = Length.Of(5, LengthUnit.Meter);

// Convert the quantity to another unit
Length lengthInFeet = meters.ConvertTo(LengthUnit.Foot);

```

### More complex units
```csharp

using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

// Create more complex units (1 Watt == 1 kg * m^2 / s^3))
Power power = Power.Of(5, PowerUnit.Kilo.Gram.Meter.Squared.Per.Second.Cubed);

// Convert the quantity to another unit (in logarithmic scale for example)
Power powerInDecibelMilliwatts = power.ConvertTo(PowerUnit.DecibelMilliwatt);

```
### Parsing

```csharp
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

// Parse a quantity
Length length = Length.Parse("5 m");

// Parse a unit
LengthUnit lengthUnit = LengthUnit.Parse("cm");
PowerUnit powerUnit = PowerUnit.Parse("kg.m².s⁻³");

```

### Arithmetic operations
```csharp

using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

// Create a new quantity
Length length1 = Length.Of(500, LengthUnit.Mile);
Length length2 = Length.Of(10, LengthUnit.Meter);

// Add two quantities
Length length3 = length1 + length2;

// Subtract two quantities
Length length4 = length1 - length2;

// Substract or add non-absolute quantities
Temperature t = Temperature.Of(10, TemperatureUnit.DegreesCelsius) + TemperatureDifference.Of(32, TemperatureDifferenceUnit.DegreesFahrenheit);

// Multiply a quantity with a scalar
Length length5 = length1 * 5;

// Divide a quantity by a scalar
Length length6 = length1 / 5;

// Arithmetics between two quantities can result in a new quantity type
Area area = length1 * length2;
Velocity velocity = length1 / Time.Of(10, TimeUnit.Minute);

```

### Formatting

Quantities and units implement `IFormattable`, so they can be formatted using `ToString(format, provider)` or string interpolation.

```csharp
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

var acceleration = Acceleration.Of(9.81, AccelerationUnit.Meter.Per.Second.Squared);

// Default
acceleration.ToString();                    // "9.81 m.s⁻²"

// Template with value ({V}) and unit ({U}) placeholders
acceleration.ToString("{V:F1} {U}");        // "9.8 m.s⁻²"
acceleration.ToString("{V} {U:n}");         // "9.81 meter per second squared"
acceleration.ToString("{V:F1} {U:af}");     // "9.8 m/s^2"

// Shorthand: "<valueFormat>|<unitFormat>"
acceleration.ToString("F1");                // "9.8 m.s⁻²"
acceleration.ToString("F1|af");             // "9.8 m/s^2"
acceleration.ToString("|f");                // "9.81 m/s²"

// Units can be formatted directly as well
var pressure = PressureUnit.Parse("kg.m⁻¹.s⁻²");
pressure.ToString("f", null);               // "kg/(m.s²)"
pressure.ToString("fd", null);              // "kg/(m·s²)"
pressure.ToString("af*", null);             // "kg/(m*s^2)"
FrequencyUnit.Per.Second.ToString("f", null); // "1/s"
```

The value format (`{V:...}` or the part before `|`) accepts any standard or custom .NET numeric format string (e.g. `F2`, `N0`, `E3`).

The unit format (`{U:...}` or the part after `|`) accepts the following flags, which can be combined:

|Flag|Description|Example (kg.m⁻¹.s⁻²)
|---|---|---
|`u` (default)|Abbreviation|`kg.m⁻¹.s⁻²`
|`n`|Full unit name|`kilogram per meter per second squared`
|`a`|Plain ASCII: powers as `^n`, `µ` as `u`|`kg.m^-1.s^-2`
|`f`|Fraction (non-reciprocal) notation|`kg/(m.s²)`
|`d`|Middle dot (`·`) as separator|`kg·m⁻¹·s⁻²`
|`*`|Asterisk (`*`) as separator|`kg*m⁻¹*s⁻²`

can be parsed back using `Parse`/`TryParse`, including `µ` prefixes written as `u` (e.g. `um`, `m/us^2`).

### JSON serialization

Register the System.Text.Json converters once on your options:

```csharp
using Quantify.NET.Serialization;

var options = new JsonSerializerOptions().AddQuantifyConverters();
JsonSerializer.Serialize(Length.Of(5, LengthUnit.Meter), options);   // {"value":5,"unit":"m"}

var compact = new JsonSerializerOptions().AddQuantifyConverters(QuantityJsonFormat.String);
JsonSerializer.Serialize(Length.Of(5, LengthUnit.Meter), compact);    // "5 m"
```

When reading, both forms are accepted regardless of the configured output format. Units are parsed like `Parse`, so ASCII notation such as `"m/s^2"` works. Unit properties (e.g. `LengthUnit`) are serialized as their abbreviation. Invalid input throws a `JsonException`.

### Comparison
```csharp

using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

// Create quantities
var length1 = Length.Of(5, LengthUnit.Meter);
var length2 = Length.Of(5, LengthUnit.Centi.Meter);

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
|Action|J/Hz|Action is a quantity that describes how the balance of kinetic versus potential energy of a physical system changes with trajectory. | [link](https://en.wikipedia.org/wiki/Action_%28physics%29) 
|AmountOfSubstance|mol|Represents the quantity of amount of substance, the number of particles in a sample.|[link](https://en.wikipedia.org/wiki/Amount_of_substance)
|Angle|rad|The ratio of circular arc length to radius|[link](https://en.wikipedia.org/wiki/Angle)
|AngularAcceleration|rad.s^-2|The time rate of change of angular velocity|[link](https://en.wikipedia.org/wiki/Angular_acceleration)
|AngularFrequency|rad.s^-1|Angular frequency is the change of an angle per unit of time.|[link](https://en.wikipedia.org/wiki/Angular_frequency)
|AngularMomentum|kg.m^2.s^-1|Angular momentum describes the rotary intertia of an object or system about an axis.|[link](https://en.wikipedia.org/wiki/Angular_momentum)
|AngularVelocity|rad.s^-1|Angular velocity is the rate of change of angular displacement with respect to time.|[link](https://en.wikipedia.org/wiki/Angular_velocity)
|Area|m^2|Area is the quantity that expresses the extent of a two-dimensional surface or shape in the plane.|[link](https://en.wikipedia.org/wiki/Area)
|AreaDensity|kg.m^-2|Area density is the mass per unit area.|[link](https://en.wikipedia.org/wiki/Area_density)
|Capacitance|F|Capacitance is the ability of a body to store an electrical charge.|[link](https://en.wikipedia.org/wiki/Capacitance)
|CentrifugalForce|N.rad| Centrifugal force is a fictitious force that appears to act on an object moving in a circular path.|[link](https://en.wikipedia.org/wiki/Centrifugal_force)
|ChemicalPotential|J.mol^-1|Chemical potential is a measure of the energy that is stored in a substance due to the arrangement of its atoms or molecules.|[link](https://en.wikipedia.org/wiki/Chemical_potential)
|Compressibility|Pa^-1|Compressibility is a measure of the relative volume change of a fluid or solid as a response to a pressure (or mean stress) change.|[link](https://en.wikipedia.org/wiki/Compressibility)
|Crackle|m.s^-5|Crackle is the fifth time derivative of position|[link](https://en.wikipedia.org/wiki/Fourth,_fifth,_and_sixth_derivatives_of_position)
|Curvature|m^-1|Curvature is a measure of how quickly a curve changes direction at a given point.|[link](https://en.wikipedia.org/wiki/Curvature)
|DeltaTemperature|K|The difference in temperature|[link](https://en.wikipedia.org/wiki/Temperature)
|Density|kg.m^-3|Density is a measure of the amount of mass in a given volume.|[link](https://en.wikipedia.org/wiki/Density)
|DynamicViscosity|Pa.s|Dynamic viscosity is a measure of a fluid's resistance to deformation.|[link](https://en.wikipedia.org/wiki/Viscosity)
|ElectricalConductance|S|The electrical conductance of an object is a measure of its ability to conduct an electric current.|[link](https://en.wikipedia.org/wiki/Electrical_resistance_and_conductance)
|ElectricalConductivity|S.m^-1|The electrical conductance of an object is a measure of its ability to conduct an electric current per unit of length.|[link](https://en.wikipedia.org/wiki/Electrical_resistivity_and_conductivity)
|ElectricalResistance|Ω| The electrical resistance of an object is a measure of its opposition to the flow of electric current.|[link](https://en.wikipedia.org/wiki/Electrical_resistance_and_conductance)
|ElectricalResistivity|Ω.m|The electrical resistivity of an object is a measure of its opposition to the flow of electric current per unit of length.|[link](https://en.wikipedia.org/wiki/Electrical_resistivity_and_conductivity)
|ElectricCharge|C|Electric charge is a physical property of matter that causes it to experience a force when placed in an electromagnetic field|[link](https://en.wikipedia.org/wiki/Electric_charge)
|ElectricChargeDensity|C.m^-3|The electric charge density is a measure of the electric charge per unit volume.|[link](https://en.wikipedia.org/wiki/Charge_density)
|ElectricCurrent|A|Electric current is the rate of flow of electric charge past a point or region.|[link](https://en.wikipedia.org/wiki/Electric_current)
|ElectricCurrentDensity|A.m^-2|Electric current density is the electric current per unit area.|[link](https://en.wikipedia.org/wiki/Current_density)
|ElectricDipoleMoment|C.m|The electric dipole moment is a measure of the separation of positive and negative electrical charges within a system: that is, a measure of the system's overall polarity.|[link](https://en.wikipedia.org/wiki/Electric_dipole_moment)
|ElectricDisplacementField|C.m^-2|The electric displacement field, also called electric flux density, is a vector field that appears in Maxwell's equations. It accounts for the electromagnetic effects of polarization and that of an electric field, combining the two in an auxiliary field.|[link](https://en.wikipedia.org/wiki/Electric_displacement_field)
|ElectricPotential|V|Electric potential is defined as the amount of work/energy needed per unit of electric charge to move the charge from a reference point to a specific point in an electric field.|[link](https://en.wikipedia.org/wiki/Electric_potential)
|ElectricPotentialDifference (Voltage)|V|Electric potential difference is the difference in electric potential between two points|[link](https://en.wikipedia.org/wiki/Voltage)
|ElectricFieldStrength|V.m^-1|The electric field strength is a measure of the electric force per unit charge.|[link](https://en.wikipedia.org/wiki/Electric_field)
|Energy|J| Energy is the capacity to do work, where work is the action of a force through a distance.|[link](https://en.wikipedia.org/wiki/Energy)
|EnergyDensity|J.m^-3|Energy density is the amount of energy stored in a given system or region of space per unit volume.|[link](https://en.wikipedia.org/wiki/Energy_density)
|Entropy|J.K^-1|Entropy is a scientific concept, most commonly associated with states of disorder, randomness, or uncertainty. It is a measure of the amount of energy in a physical system that is not available to do work.|[link](https://en.wikipedia.org/wiki/Entropy)
|EquivalentDose|Sv|Equivalent dose is a measure of the biological effect of ionizing radiation.|[link](https://en.wikipedia.org/wiki/Equivalent_dose)
|Force|N|Force is the push or pull exerted on an object to change its motion.|[link](https://en.wikipedia.org/wiki/Force)
|Frequency|Hz|Frequency is the number of occurrences of a repeating event per unit of time.|[link](https://en.wikipedia.org/wiki/Frequency)
|HalfLife|s|Half-life is the time required for a quantity to reduce to half its initial value.|[link](https://en.wikipedia.org/wiki/Half-life)
|Heat|J|Heat is a form of energy that is transferred between systems or objects with different temperatures (or energy states) and is often referred to as thermal energy.|[link](https://en.wikipedia.org/wiki/Heat)
|HeatCapacity|J.K^-1|Heat capacity is the amount of heat energy required to raise the temperature of a substance by a certain amount.|[link](https://en.wikipedia.org/wiki/Heat_capacity)
|HeatFlux|W.m^-2|The heat flux is the rate of heat energy transfer through a surface per unit area.|[link](https://en.wikipedia.org/wiki/Heat_flux)
|Illuminance|lx|Illuminance is the total luminous flux incident on a surface, per unit area|[link](https://en.wikipedia.org/wiki/Illuminance)
|Impedance|Ω|impedance is the opposition to alternating current presented by the combined effect of resistance and reactance in a circuit|[link](https://en.wikipedia.org/wiki/Electrical_impedance)
|Impulse|N.s|Impulse is the integral of force with respect to time, representing the change in momentum of an object.|[link](https://en.wikipedia.org/wiki/Impulse_%28physics%29)
|Inductance|H|Inductance is the tendency of an electrical conductor to oppose a change in the electric current flowing through it.|[link](https://en.wikipedia.org/wiki/Inductance)
|Intensity|W.m^-2|In physics and many other areas of science and engineering the intensity or flux of radiant energy is the power transferred per unit area, where the area is measured on the plane perpendicular to the direction of propagation of the energy.|[link](https://en.wikipedia.org/wiki/Intensity_%28physics%29)
|Irradiance|W.m^-2|In radiometry, irradiance is the radiant flux received by a surface per unit area.|[link](https://en.wikipedia.org/wiki/Irradiance)
|Jerk|m.s^-3|The rate of change of acceleration over time.|[link](https://en.wikipedia.org/wiki/Jerk_%28physics%29)
|KinematicViscosity|m\^2.s^-1|Kinematic viscosity is defined as the ratio of dynamic viscosity to density.|[link](https://en.wikipedia.org/wiki/Kinematic_viscosity)
|Length|m|Length is a measure of distance between two points.|[link](https://en.wikipedia.org/wiki/Length)
|LinearDensity|kg.m^-1|linear density is a measure of mass per unit of length|[link](https://en.wikipedia.org/wiki/Linear_density)
|LuminousFlux|lm|luminous flux is the measure of the perceived power of light|[link](https://en.wikipedia.org/wiki/Luminous_flux)
|LuminousIntensity|cd|Luminous intensity is a measure of the wavelength-weighted power emitted by a light source in a particular direction per unit solid angle, based on the luminosity function, a standardized model of the sensitivity of the human eye.|[link](https://en.wikipedia.org/wiki/Luminous_intensity)
|MagneticFieldStrength|A.m^-1|The strenght of a magnetic field|[link](https://en.wikipedia.org/wiki/Magnetic_field#The_H-field)
|MagneticFlux|Wb|Magnetic flux is the measure of the quantity of magnetism, taking into account the strength and the extent of a magnetic field.|[link](https://en.wikipedia.org/wiki/Magnetic_flux)
|MagneticFluxDensity|T|Magnetic flux density is a measure of the strength of a magnetic field over a given area.|[link](https://en.wikipedia.org/wiki/Magnetic_field#The_B-field)
|MagneticMoment|A.m^2|Magnetic moment is a measure of the strength and orientation of a magnetic source.|[link](https://en.wikipedia.org/wiki/Magnetic_moment)
|MagneticReluctance|H^-1|Magnetic reluctance measures the opposition to magnetic flux in a magnetic circuit.|[link](https://en.wikipedia.org/wiki/Magnetic_reluctance)
|Magnetization|A.m^-1|Magnetization is the vector field that expresses the density of permanent or induced magnetic dipole moments in a magnetic material.|[link](https://en.wikipedia.org/wiki/Magnetization)
|Mass|kg|Mass is a measure of the amount of matter in an object.|[link](https://en.wikipedia.org/wiki/Mass)
|MassConcentration|kg/kg|Mass concentration is the ratio of mass of a constituent to the total mass of a mixture.|[link](https://en.wikipedia.org/wiki/Concentration#Mass_concentration)
|MassFlow|kg.s^-1|MassFlow is a measure of the mass of a substance passing per unit of time.|[link](https://en.wikipedia.org/wiki/Mass_flow_rate)
|MolarConcentration|mol.m^-3|Molar concentration is the amount of substance per unit volume.|[link](https://en.wikipedia.org/wiki/Concentration#Molar_concentration)
|MolarEnergy|J.mol^-1|Molar energy is the amount of energy per amount of substance.|[link](https://en.wikipedia.org/wiki/Molar_quantity)
|MomentOfInertia|kg.m^2|Moment of inertia is a physical quantity that describes how much torque is required for a desired angular acceleration about a rotational axis. It depends on the mass distribution of the object relative to the axis of rotation.|[link](https://en.wikipedia.org/wiki/Moment_of_inertia)
|Momentum|kg.m.s^-1|Momentum is the product of the mass and velocity of an object.|[link](https://en.wikipedia.org/wiki/Momentum)
|OpticalPower|dpt|Optical power is the degree to which a lens, mirror, or other optical system converges or diverges light.|[link](https://en.wikipedia.org/wiki/Optical_power)
|Permeability|H.m^-1|Permeability is a measure of how easily a material allows magnetic field lines to pass through it.|[link](https://en.wikipedia.org/wiki/Permeability_(electromagnetism))
|Permittivity|F.m^-1|Permittivity is a measure of how much electric field is 'permitted' to pass through a material.|[link](https://en.wikipedia.org/wiki/Permittivity)
|Pop|m.s^-6|Pop is the sixth derivative of position|[link](https://en.wikipedia.org/wiki/Fourth,_fifth,_and_sixth_derivatives_of_position#Sixth_derivative)
|Power|W|Power is the rate at which work is done or energy is transferred.|[link](https://en.wikipedia.org/wiki/Power_%28physics%29)
|Pressure|Pa|Pressure is the force applied perpendicular to the surface of an object per unit area over which that force is distributed.|[link](https://en.wikipedia.org/wiki/Pressure)
|PressureGradient|Pa.m^-1|Pressure gradient is the change of pressure per unit of length.|[link](https://en.wikipedia.org/wiki/Pressure_gradient)
|Radiance|W.sr^-1.m^-2|Radiance is the radiant flux emitted per unit solid angle per unit projected area.|[link](https://en.wikipedia.org/wiki/Radiance)
|RadiantIntensity|W.sr^-1|Radiant intensity is the radiant flux emitted per unit solid angle.|[link](https://en.wikipedia.org/wiki/Radiant_intensity)
|Radioactivity|Bq|Radioactivity is the number of nuclear decays per unit of time.|[link](https://en.wikipedia.org/wiki/Becquerel)
|ReactionRate|mol.m^-3.s^-1|Reaction rate is the amount of substance converted per unit volume per unit time.|[link](https://en.wikipedia.org/wiki/Reaction_rate)
|Snap|m.s^-4|Snap is the fourth time derivative of position.|[link](https://en.wikipedia.org/wiki/Fourth,_fifth,_and_sixth_derivatives_of_position#Sixth_derivative)
|SolidAngle|sr|In geometry, a solid angle is a measure of the amount of the field of view from some particular point that a given object covers. That is, it is a measure of how large the object appears to an observer looking from that point.|[link](https://en.wikipedia.org/wiki/Solid_angle)
|SpecificHeatCapacity|J.K^-1.kg^-1|Specific heat capacity is the heat required to raise the temperature of a unit mass by one unit of temperature.|[link](https://en.wikipedia.org/wiki/Specific_heat_capacity)
|Temperature|K| Temperature is a physical quantity that quantitatively expresses the attribute of hotness or coldness. It reflects the average kinetic energy of the vibrating and colliding atoms making up a substance.|[link](https://en.wikipedia.org/wiki/Temperature)
|TemperatureGradient|K.m^-1|Temperature gradient is the change of temperature per unit of length.|[link](https://en.wikipedia.org/wiki/Temperature_gradient)
|ThermalConductivity|W.m^-1.K^-1|Thermal conductivity is the ability of a material to conduct heat.|[link](https://en.wikipedia.org/wiki/Thermal_conductivity_and_resistivity)
|ThermalInsulance|m^2.K.W^-1|Thermal insulance (R-value) is the temperature difference required to drive one unit of heat flux.|[link](https://en.wikipedia.org/wiki/R-value_(insulation))
|ThermalResistance|K.W^-1|Thermal resistance is the temperature difference required to drive one unit of heat flow.|[link](https://en.wikipedia.org/wiki/Thermal_resistance)
|ThermalResistivity|K.m.W^-1|Thermal resistivity is the reciprocal of thermal conductivity.|[link](https://en.wikipedia.org/wiki/Thermal_conductivity_and_resistivity)
|Time|s|Time is the indefinite continued progress of existence and events that occur in an apparently irreversible succession from the past, through the present, into the future.|[link](https://en.wikipedia.org/wiki/Time)
|Torque|N.m|Torque is a measure of the force that can cause an object to rotate about an axis.|[link](https://en.wikipedia.org/wiki/Torque)
|Velocity|m.s^-1|Velocity is the rate of change of the position of an object with respect to a frame of reference.|[link](https://en.wikipedia.org/wiki/Velocity)
|Volume|m^3|Volume is the quantity that expresses the three-dimensional space occupied by a substance or enclosed by a surface.|[link](https://en.wikipedia.org/wiki/Volume)
|VolumeConcentration|m\^3/m^3|Volume concentration is a measure of the volume of a constituent (solute) divided by the total volume of the mixture (solution).|[link](https://en.wikipedia.org/wiki/Concentration#Volume_concentration)
|VolumeFlow|m^3^.s^-1^|Volume flow is the movement of a volume per unit of time.|[link](https://en.wikipedia.org/wiki/Volumetric_flow_rate)
|Weight|N|Weight is the force exerted on an object due to gravity. Not to be confused with mass, which is the amount of matter in an object.|[link](https://en.wikipedia.org/wiki/Weight)
|Work|J|Work is a measure of energy transfer that occurs when an object is moved over a distance by an external force.|[link](https://en.wikipedia.org/wiki/Work_(physics))

### Roadmap

- Add all quantities from https://en.wikipedia.org/wiki/List_of_physical_quantities
- Add more unit tests
- Add more parsing and serialization features
- Add multi-language support

## License

Quantify.NET is licensed under the MIT License. See [LICENSE](LICENSE.md) for details.


## Benchmarks

### Rational number types

``` ini
BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9448/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 255H 2.00GHz, 1 CPU, 16 logical and 16 physical cores
.NET SDK 10.0.400
  [Host]     : .NET 10.0.13 (10.0.13, 10.0.1326.50504), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.13 (10.0.13, 10.0.1326.50504), X64 RyuJIT x86-64-v3
```

Rational16
| Method     | Mean      | Error    | StdDev   | Gen0   | Allocated |
|----------- |----------:|---------:|---------:|-------:|----------:|
| Add        | 194.04 ns | 2.994 ns | 2.654 ns |      - |         - |
| Multiply   | 131.47 ns | 1.504 ns | 1.407 ns |      - |         - |
| Divide     | 127.42 ns | 2.527 ns | 2.482 ns |      - |         - |
| Compare    |  25.02 ns | 0.490 ns | 0.819 ns |      - |         - |
| FromDouble | 413.65 ns | 5.340 ns | 4.459 ns | 0.0319 |     402 B |
| ToDouble   |  12.97 ns | 0.256 ns | 0.314 ns |      - |         - |
| Format     | 483.91 ns | 7.613 ns | 7.121 ns | 0.0029 |      40 B |

Rational32
| Method     | Mean      | Error    | StdDev   | Gen0   | Allocated |
|----------- |----------:|---------:|---------:|-------:|----------:|
| Add        |  25.73 ns | 0.507 ns | 0.623 ns |      - |         - |
| Multiply   | 212.00 ns | 3.068 ns | 2.870 ns | 0.0036 |      46 B |
| Divide     | 179.06 ns | 3.502 ns | 3.276 ns | 0.0029 |      37 B |
| Compare    |  23.86 ns | 0.404 ns | 0.378 ns |      - |         - |
| FromDouble | 460.56 ns | 5.455 ns | 4.835 ns | 0.0391 |     492 B |
| ToDouble   |  11.88 ns | 0.237 ns | 0.253 ns |      - |         - |
| Format     | 245.95 ns | 2.487 ns | 2.205 ns | 0.0038 |      51 B |

Rational64
| Method     | Mean      | Error     | StdDev    | Gen0   | Allocated |
|----------- |----------:|----------:|----------:|-------:|----------:|
| Add        |  25.36 ns |  0.481 ns |  0.450 ns |      - |         - |
| Multiply   | 348.59 ns |  5.344 ns |  4.999 ns | 0.0215 |     271 B |
| Divide     | 295.65 ns |  4.793 ns |  4.483 ns | 0.0186 |     234 B |
| Compare    |  23.69 ns |  0.452 ns |  0.444 ns |      - |         - |
| FromDouble | 324.23 ns |  5.201 ns |  4.865 ns | 0.0215 |     273 B |
| ToDouble   |  11.90 ns |  0.182 ns |  0.162 ns |      - |         - |
| Format     | 642.41 ns | 12.738 ns | 24.542 ns | 0.0048 |      64 B |

Rational128
| Method     | Mean        | Error     | StdDev     | Gen0   | Allocated |
|----------- |------------:|----------:|-----------:|-------:|----------:|
| Add        |    26.09 ns |  0.518 ns |   0.822 ns |      - |         - |
| Multiply   |   992.23 ns | 18.624 ns |  20.701 ns |      - |         - |
| Divide     |   184.65 ns |  3.669 ns |   4.899 ns | 0.0031 |      39 B |
| Compare    |    24.98 ns |  0.447 ns |   0.374 ns |      - |         - |
| FromDouble |    81.96 ns |  1.128 ns |   0.942 ns |      - |         - |
| ToDouble   |    12.23 ns |  0.244 ns |   0.343 ns |      - |         - |
| Format     | 3,261.76 ns | 64.469 ns | 109.474 ns | 0.1945 |    2480 B |

Rational256
| Method     | Mean        | Error     | StdDev    | Gen0   | Allocated |
|----------- |------------:|----------:|----------:|-------:|----------:|
| Add        |    33.53 ns |  0.635 ns |  0.594 ns |      - |         - |
| Multiply   |   243.45 ns |  4.284 ns |  4.008 ns |      - |         - |
| Divide     |   229.93 ns |  4.231 ns |  4.527 ns |      - |         - |
| Compare    |    38.22 ns |  0.723 ns |  0.774 ns |      - |         - |
| FromDouble |    84.39 ns |  1.196 ns |  1.060 ns |      - |         - |
| ToDouble   |    17.36 ns |  0.341 ns |  0.531 ns |      - |         - |
| Format     | 3,231.67 ns | 63.358 ns | 70.422 ns | 0.1945 |    2480 B |


### Quantities
``` ini

BenchmarkDotNet=v0.13.1, OS=Windows 10.0.26100
13th Gen Intel Core i7-13700K, 1 CPU, 24 logical and 16 physical cores
.NET SDK=9.0.201
  [Host]     : .NET 9.0.3 (9.0.325.11113), X64 RyuJIT
  DefaultJob : .NET 9.0.3 (9.0.325.11113), X64 RyuJIT


```
|      Method |  UnitFrom |    unitTo |     Mean |    Error |   StdDev |    Rank | Allocated |
|------------ |---------- |---------- |---------:|---------:|---------:|--------:|----------:|
| **ConvertUnit** |     **J.s⁻¹** |     **J.s⁻¹** | **32.51 ns** | **0.273 ns** | **0.256 ns** |    ******** |         **-** |
| **ConvertUnit** |     **J.s⁻¹** |         **W** | **31.49 ns** | **0.190 ns** | **0.178 ns** |     ******* |         **-** |
| **ConvertUnit** |     **J.s⁻¹** |        **hp** | **32.43 ns** | **0.113 ns** | **0.105 ns** |    ******** |         **-** |
| **ConvertUnit** |     **J.s⁻¹** | **kg.m².s⁻³** | **34.38 ns** | **0.159 ns** | **0.148 ns** |  ********** |         **-** |
| **ConvertUnit** |         **W** |     **J.s⁻¹** | **31.56 ns** | **0.187 ns** | **0.175 ns** |     ******* |         **-** |
| **ConvertUnit** |         **W** |         **W** | **28.43 ns** | **0.115 ns** | **0.108 ns** |       ***** |         **-** |
| **ConvertUnit** |         **W** |        **hp** | **30.42 ns** | **0.128 ns** | **0.114 ns** |      ****** |         **-** |
| **ConvertUnit** |         **W** | **kg.m².s⁻³** | **32.95 ns** | **0.228 ns** | **0.213 ns** |    ******** |         **-** |
| **ConvertUnit** |        **hp** |     **J.s⁻¹** | **32.16 ns** | **0.246 ns** | **0.230 ns** |    ******** |         **-** |
| **ConvertUnit** |        **hp** |         **W** | **30.12 ns** | **0.183 ns** | **0.171 ns** |      ****** |         **-** |
| **ConvertUnit** |        **hp** |        **hp** | **30.28 ns** | **0.171 ns** | **0.152 ns** |      ****** |         **-** |
| **ConvertUnit** |        **hp** | **kg.m².s⁻³** | **34.83 ns** | **0.312 ns** | **0.291 ns** |  ********** |         **-** |
| **ConvertUnit** | **kg.m².s⁻³** |     **J.s⁻¹** | **34.76 ns** | **0.305 ns** | **0.285 ns** |  ********** |         **-** |
| **ConvertUnit** | **kg.m².s⁻³** |         **W** | **33.63 ns** | **0.114 ns** | **0.101 ns** |   ********* |         **-** |
| **ConvertUnit** | **kg.m².s⁻³** |        **hp** | **32.95 ns** | **0.162 ns** | **0.144 ns** |    ******** |         **-** |
| **ConvertUnit** | **kg.m².s⁻³** | **kg.m².s⁻³** | **36.40 ns** | **0.314 ns** | **0.294 ns** | *********** |         **-** |


|          Method |                 func |           str |     Mean |    Error |   StdDev | Rank |  Gen 0 | Allocated |
|---------------- |--------------------- |-------------- |---------:|---------:|---------:|-----:|-------:|----------:|
|       **ParseUnit** | **Syste(...)Unit] [79]** |        **Gy.s⁻¹** | **13.51 ns** | **0.140 ns** | **0.131 ns** |   ****** | **0.0020** |      **32 B** |
|       **ParseUnit** | **Syste(...)Unit] [79]** |       **Gy.wk⁻¹** | **14.02 ns** | **0.117 ns** | **0.103 ns** |  ******* | **0.0020** |      **32 B** |
|       **ParseUnit** | **Syste(...)Unit] [79]** |        **J.cs⁻¹** | **13.45 ns** | **0.117 ns** | **0.104 ns** |   ****** | **0.0020** |      **32 B** |
|       **ParseUnit** | **Syste(...)Unit] [79]** | **dat.Gpc².ns⁻¹** | **13.58 ns** | **0.176 ns** | **0.165 ns** |   ****** | **0.0020** |      **32 B** |
|       **ParseUnit** | **Syste(...)Unit] [79]** |     **kg.m².s⁻³** | **13.11 ns** | **0.123 ns** | **0.115 ns** |    ***** | **0.0020** |      **32 B** |
|       **ParseUnit** | **Syste(...)Unit] [79]** |         **r.m⁻¹** | **12.74 ns** | **0.099 ns** | **0.083 ns** |    ***** | **0.0020** |      **32 B** |
|       **ParseUnit** | **Syste(...)Unit] [79]** |           **s⁻¹** | **13.20 ns** | **0.186 ns** | **0.174 ns** |    ***** | **0.0020** |      **32 B** |
|       **ParseUnit** | **Syste(...)Unit] [79]** |         **°.s⁻¹** | **12.86 ns** | **0.191 ns** | **0.179 ns** |    ***** | **0.0020** |      **32 B** |
