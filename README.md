![Quantify.NET](https://raw.githubusercontent.com/kgroener/Quantify.NET/development/SolutionItems/Quantify.NET_Social.png)

# Quantify.NET

A library to make usages of quantities easier and safer. 

## Table of Contents

- [Key Features](#key-features)
- [Installation](#installation)
- [Usage](#usage)
  - [Basic usage](#basic-usage)
  - [Complex units](#more-complex-units)
  - [Fluent quantity builders](#fluent-quantity-builders)
  - [Unit metadata and composition](#unit-metadata-and-composition)
  - [Enumerating quantities and units](#enumerating-quantities-and-units)
  - [Parsing](#parsing)
  - [Arithmetic operations](#arithmetic-operations)
  - [Formatting](#formatting)
  - [JSON serialization](#json-serialization)
  - [Comparison](#comparison)
- [Supported Quantities](#supported-quantities)
  - [Pressure References (Absolute, Gauge and Differential)](#pressure-references-absolute-gauge-and-differential)
  - [Normal and Standard Volumes](#normal-and-standard-volumes)
  - [Ratios](#ratios)
- [Examples](#examples)
- [License](#license)
- [Benchmarks](#benchmarks)

## Key Features

- **Strongly typed quantities and units**: Quantify.NET uses a strongly typed approach to quantities and units. This means, for example, that you can't pass a length to a mass parameter. Reducing the risk of errors in your code.
- **Extensive quantity support**: Quantify.NET supports more than 100 quantities out-of-the-box. This includes common quantities like length, mass, time, temperature, and many more. See the [supported quantities](#supported-quantities) section for a complete list.
- **Extensive unit support**: Quantify.NET supports almost all imaginable units for each supported quantity. This includes common units like meter, kilogram, second, and many more. Using the unit builders, almost all units can dynamically be build. Still missing a unit? Just create a new unit by calling for example `LengthUnit.CreateCustomUnit` and pass the unit name and the conversion factor to the base unit. Or alternatively create an issue to add the unit to the library.
- **Complex unit builders**: Quantify.NET supports building complex units. For example, the SI unit of Power can be described as kg * m^2 / s\^-3 and can be build using Quantify.NET using `PowerUnit.Kilo.Gram.Meter.Squared.Per.Second.Cubed`.
- **Unit conversion**: Quantify.NET can convert quantities to other units. This is done by using the `ConvertTo` method.
- **High precision**: Quantify.NET uses rational numbers to represent quantities. This means that quantities can be represented with high precision and without rounding errors.
- **Parsing**: Quantify.NET supports parsing of quantities and units. This can be done using the `Parse` or `TryParse` methods, optionally customized with [parsing options](#parsing-options).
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

### Fluent quantity builders

As an alternative to `Quantity.Of(value, unit)`, Quantify.NET generates a fluent builder API on top of numeric types, so quantities can be built by simply "reading" the unit off a number:

```csharp
using Quantify.NET.Extensions.Builders;
using Quantify.NET.Quantities;

// Equivalent to Length.Of(100, LengthUnit.Meter)
Length<double> length = 100d.Meter;

// A non-generic quantity is also implicitly available
Length defaultLength = 100d.Meter;

// Metric prefixes are supported too (Kilo, Centi, Milli, Nano, ...)
Length distance = 100d.Kilo.Meter;

// Derived/composite units can be built by chaining Squared, Cubed and Per
Area<double> area = 100d.Meter.Squared;
Volume<double> volume = 100d.Meter.Cubed;
Velocity<double> velocity = 100d.Meter.Per.Second;
Acceleration<double> acceleration = 100d.Meter.Per.Second.Squared;

// Which composes just like PowerUnit.Gram.Meter.Squared.Per.Second.Cubed
Power<double> power = 100d.Gram.Meter.Squared.Per.Second.Cubed;

// Units composed of a named unit and one other dimension are available for every unit combination
Impulse<double> impulse = 100d.Kip.Second;
Torque<double> torque = 100d.Kilo.Newton.Meter;
Velocity<double> speed = 100d.Foot.Per.Minute;
```

Requires importing the `Quantify.NET.Extensions.Builders` namespace. Chains spanning more than two dimensions (e.g. `Gram.Meter.Per.Second`) are only available in the unit's SI base unit and base unit form; any other combination can be built through the unit builders, e.g. `Impulse.Of(100, ImpulseUnit.Pound.Foot.Per.Hour)`.

### Unit metadata and composition

Every unit exposes runtime metadata for its quantity type, including its unit type, dimensions, base units, and an immutable catalog of registered units:

```csharp
using System.Collections.Generic;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base.Contracts;

// Get static metadata
FrequencyUnit siBaseUnit = FrequencyUnit.SIBaseUnit; // FrequencyUnit.Per.Second
FrequencyUnit baseUnit = FrequencyUnit.BaseUnit;     // FrequencyUnit.Hertz
Dimensions dimensions = FrequencyUnit.Dimensions; // time⁻¹
IReadOnlyList<FrequencyUnit> frequencyUnits = FrequencyUnit.AllUnits; // Strongly typed immutable catalog

// Get the metadata via a unit instance
IUnitMetadata metadata = FrequencyUnit.RevolutionsPerMinute.Metadata;

metadata.UnitType;    // typeof(FrequencyUnit)
metadata.SIBaseUnit;  // FrequencyUnit.Per.Second
metadata.BaseUnit;    // FrequencyUnit.Hertz
metadata.Dimensions;  // time⁻¹
metadata.Units;       // immutable IReadOnlyList<IUnit>

```

Composite units can be inspected without knowing their arity. Components are flattened to the units used by the canonical composition:

```csharp
using System.Collections.Generic;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base.Contracts;

ForceUnit forceUnit = ForceUnit.Kilo.Gram.Meter.Per.Second.Squared;

forceUnit.IsComposite; // true
forceUnit.Components;  // kg, m, s
forceUnit.TryGetComponents(out IReadOnlyList<IUnit>? components);
```

The arity-specific `ICompositeUnit<...>.CreateFrom` factories are public static abstract members, so generic algorithms can create composite units while retaining compile-time component types.

### Enumerating quantities and units

`QuantityList.GetQuantities()` returns a list of all quantity types known to the library. Each quantity descriptor exposes its name, create method, and can enumerate its units.
`EnumerateUnits()` lazily enumerates every unit known for a quantity: not only the registered units, but also all metric-prefixed and composite variants. It is available on every unit type, on every quantity type and on the runtime quantity descriptors returned by `QuantityList.GetQuantities()`:

```csharp
using System.Collections.Generic;
using System.Linq;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base.Contracts;

// Strongly typed, via the unit type
IEnumerable<AreaUnit> areaUnits = AreaUnit.EnumerateUnits();

// Weakly typed, via the quantity type (IQuantity.EnumerateUnits)
IEnumerable<IUnit> lengthUnits = Length.EnumerateUnits();

// At runtime, without knowing the quantity type at compile time
foreach (QuantityList.Quantity quantity in QuantityList.GetQuantities())
{
    IEnumerable<IUnit> units = quantity.EnumerateUnits().Take(100);
    IQuantity<double> q = quantity.Create<double>(1, units.First());
}
```

Units are yielded from least to most complex:

1. The declared units and any registered custom units (e.g. `AreaUnit.Acre`).
2. Metric-prefixed variants of those units that allow metric prefixes, ordered by the magnitude of the prefix power (e.g. `deca`/`deci` before `kilo`/`milli`).
3. Composite units, ordered by their number of components, built from every combination of the component units (e.g. `AreaUnit.CreateFrom(LengthUnit.Kilo.Meter)`, `ForceUnit.Kilo.Gram.Meter.Per.Second.Squared`). Component units are in turn enumerated recursively.

Because composite units are combined recursively, the sequence can be very large. It is generated lazily, so always limit it (e.g. with `Take`, `First` or `Where`) instead of materializing it with `ToList()`. Use `RegisteredUnits` when only the finite catalog of registered units is needed.

### Parsing

```csharp
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

// Parse a quantity
Length length = Length.Parse("5 m");

// Parse a unit
LengthUnit lengthUnit = LengthUnit.Parse("cm");
PowerUnit powerUnit = PowerUnit.Parse("kg·m²·s⁻³"); // "kg.m².s⁻³", "kg*m^2/s^3" are accepted as well
LengthUnit namedUnit = LengthUnit.Parse("kilometer");

```

Unit and quantity parsing accepts the abbreviations and default English names of declared units, their metric-prefixed variants, and registered custom units. Custom units can also be used as components of composite units (e.g. `"myunit·s⁻¹"`). Names are compared case-sensitively using the supplied `CultureInfo` (or the current culture when none is supplied). Declared units and their metric-prefixed variants take precedence over custom units, and a custom abbreviation takes precedence over a custom name; if custom names match each other, the unit with the first abbreviation in ordinal order is selected.

Plurals, spelling variants, localized names, and general composite-name expressions are not guaranteed to parse. Use abbreviations for reliable interchange; formatting a unit with `n` is intended for display and does not guarantee a parse round trip.

#### Parsing options

The `Parse` and `TryParse` overloads of units (e.g. `LengthUnit.Parse`, `Unit.Parse`) and quantities (`Quantity.Parse`) accept an optional `ParsingOptions` (namespace `Quantify.NET.Parsing`). When no options are supplied, `ParsingOptions.Default` is used. Options are immutable records, so use a `with` expression to derive new options:

```csharp
using Quantify.NET.Parsing;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units;

// Only accept abbreviations, plain Unicode notation and parenthesized denominators
var options = ParsingOptions.Default with
{
    Mode = ParsingOptions.ParseMode.ByAbbreviation,
    AllowAsciiSubstitution = false,
    AcceptedDenominators = ParsingOptions.DenominatorNotations.Canonical | ParsingOptions.DenominatorNotations.GroupedDenominator,
};

ThermalConductivityUnit.TryParse("W/(m·K)", null, options, out var unit);   // true
ThermalConductivityUnit.TryParse("W/m/K", null, options, out _);            // false, solidus notation is not accepted
LengthUnit.TryParse("kilometer", null, options, out _);                     // false, names are not accepted

// Throw an AmbiguousUnitException when a unit has several readings
ThermalConductivityUnit.Parse("kcal/(m·h·°C)", null, ParsingOptions.Strict); // m: meter or minute, h: hour or hand
Quantity.Parse("5 cs", null, ParsingOptions.Strict);                        // centisecond of Time or HalfLife
```

|Option|Description|Default
|---|---|---
|`Mode`|Parse units `ByAbbreviation` (e.g. `km`), `ByName` (e.g. `kilometer`) or `ByAbbreviationOrName`. Composite units are parsed by abbreviation only.|`ByAbbreviationOrName`
|`AllowAsciiSubstitution`|Accept ASCII substitutes for Unicode characters: `.` and `*` as separator, exponents such as `m2`, `m^2` or `s-1`, `u` for the micro prefix (`um`) and the ASCII postfix of [normal and standard volumes](#normal-and-standard-volumes) (e.g. `m3n`).|`true`
|`AcceptedDenominators`|The accepted notations for the denominator of a composite unit (flags, see below).|`All`
|`AmbiguousUnitResolver`|Selects the unit when the input matches several units (see below).|`PreferMetric`

The `DenominatorNotations` flags can be combined:

|Flag|Description|Example
|---|---|---
|`Canonical`|Reciprocal exponents|`W·m⁻¹·K⁻¹`
|`Solidus`|Read from left to right, each solidus divides by the next term only|`W/m/K`
|`GroupedDenominator`|The denominator is enclosed in parentheses|`W/(m·K)`
|`UngroupedDenominator`|All terms after the solidus form the denominator (common in engineering)|`W/m·K`
|`All`|All of the above|

Units without a denominator (e.g. `m` or `kW·h`) are accepted in every notation, and a single-term denominator (e.g. `m/s²`) is accepted by each of the solidus notations (`Solidus`, `GroupedDenominator` and `UngroupedDenominator`).

A unit can be ambiguous: it can belong to several quantities (e.g. `cs` is a centisecond of both `Time` and `HalfLife`), or a composite unit can have several readings (e.g. in `kcal/(m·h·°C)`, `m` can mean meter or minute and `h` can mean hour or hand). The `AmbiguousUnitResolver` picks one of the candidates. Candidates are offered in order of preference, starting with the least complex quantity and the reading with the fewest non-metric units. The following resolvers are predefined, each with matching preset options:

|Resolver|Preset options|Behavior
|---|---|---
|`AmbiguousUnitResolver.PreferMetric`|`ParsingOptions.Default`, `ParsingOptions.PreferMetric`|Selects the candidate with the fewest non-metric units; when several are equally metric, the first one is selected
|`AmbiguousUnitResolver.FirstMatch`|`ParsingOptions.FirstMatch`|Selects the first candidate
|`AmbiguousUnitResolver.Strict`|`ParsingOptions.Strict`|Throws an `AmbiguousUnitException`. The `Strict` preset also only parses abbreviations and disables ASCII substitution

To create a custom resolver, derive from `AmbiguousUnitResolver` and override `GetPreferredUnit`. It is called for each candidate `b`, with the currently preferred unit `a` (`null` for the first candidate). Return `Preference.For(unit)` to keep a preference and continue, `Preference.StopWith(unit)` to select a unit immediately, or `Preference.None` to reject the ambiguity, which throws an `AmbiguousUnitException`:

```csharp
using Quantify.NET.Parsing;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base.Contracts;

sealed class PreferHalfLifeResolver : AmbiguousUnitResolver
{
    public override Preference GetPreferredUnit(string s, IUnit? a, IUnit b) =>
        b is HalfLifeUnit ? Preference.StopWith(b) : Preference.For(a ?? b);
}

var options = ParsingOptions.Default with { AmbiguousUnitResolver = new PreferHalfLifeResolver() };
var quantity = Quantity.Parse("5 cs", null, options); // HalfLife
```

### Arithmetic operations
```csharp

using Quantify.NET.Extensions.Builders;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

// Create a new quantity
Length length1 = 500d.Mile;
Length length2 = 10d.Meter;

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

// Scale a quantity by a ratio (see Ratios)
Length length7 = length1 * 25d.Percent;
Length length8 = length1 / 25d.Percent;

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
acceleration.ToString();                    // "9.81 m·s⁻²"

// Template with value ({V}) and unit ({U}) placeholders
acceleration.ToString("{V:F1} {U}");        // "9.8 m·s⁻²"
acceleration.ToString("{V} {U:n}");         // "9.81 meter per second squared"
acceleration.ToString("{V:F1} {U:af}");     // "9.8 m/s^2"

// Shorthand: "<valueFormat>|<unitFormat>"
acceleration.ToString("F1");                // "9.8 m·s⁻²"
acceleration.ToString("F1|af");             // "9.8 m/s^2"
acceleration.ToString("|f");                // "9.81 m/s²"

// Units can be formatted directly as well
var pressure = PressureUnit.Parse("kg·m⁻¹·s⁻²");
pressure.ToString("f", null);               // "kg/(m·s²)"
pressure.ToString("af*", null);             // "kg/(m*s^2)"
FrequencyUnit.Per.Second.ToString("f", null); // "1/s"
```

The value format (`{V:...}` or the part before `|`) accepts any standard or custom .NET numeric format string (e.g. `F2`, `N0`, `E3`).

The unit format (`{U:...}` or the part after `|`) accepts the following flags, which can be combined:

|Flag|Description|Example (kg·m⁻¹·s⁻²)
|---|---|---
|`u` (default)|Abbreviation, with a middle dot (`·`) as separator|`kg·m⁻¹·s⁻²`
|`n`|Full unit name|`kilogram per meter second squared`
|`a`|Plain ASCII: powers as `^n`, `µ` as `u`, `·` as `.`|`kg.m^-1.s^-2`
|`f`|Fraction (non-reciprocal) notation|`kg/(m·s²)`
|`*`|Asterisk (`*`) as separator|`kg*m⁻¹*s⁻²`

The abbreviation formats can be parsed back using `Parse`/`TryParse`, including `µ` prefixes written as `u` (e.g. `um`, `m/us^2`). Besides the middle dot (`·`), a period (`.`), asterisk (`*`) or multiplication sign (`×`) is accepted as separator when parsing (e.g. `kg.m⁻¹.s⁻²`). A parenthesized denominator such as `W/(m·K)` is accepted, as is the common engineering notation `W/m·K` (or `W/m.K`), where all terms after the solidus belong to the denominator; the latter is only applied when the strict left-to-right reading (`W·K/m`) is not a valid unit of the requested type. The accepted ASCII substitutes and denominator notations can be restricted with [parsing options](#parsing-options). The `n` format is for display and is not guaranteed to parse back; see [Parsing](#parsing).

#### Localized unit names

The format provider determines the language of full unit names (`n`); abbreviations are culture-independent and never localized. The localizer for a culture is resolved as follows:

1. A `UnitFormatInfo` passed as format provider (or returned by its `GetFormat`) is used as is.
2. Otherwise a localizer registered via `UnitFormatInfo.Register` for the culture, or for the nearest parent culture, is used.
3. Otherwise `DefaultUnitNameLocalizer.ForCulture` provides the built-in names from the resource file of the culture, or of the nearest parent culture that has one (e.g. `nl-BE` uses `nl`).
4. Without a resource file (and always for `CultureInfo.InvariantCulture`) the built-in English names are used.

Built-in languages (might contain translation errors, if so please report them):

|Culture|Resource file|Example
|-|-|-
|`nl` or derived cultures (e.g. `nl-NL`, `nl-BE`)|`nl.resx`|`kilometer per uur`, `meter per seconde kwadraat`, `kubieke meter`, `kilo-ohm`
|`de` or derived cultures (e.g. `de-DE`, `de-AT`, `de-CH`)|`de.resx`|`Kilometer pro Stunde`, `Meter pro Sekunde zum Quadrat`, `Kubikmeter`, `Newtonmeter`
|`fr` or derived cultures (e.g. `fr-FR`, `fr-BE`, `fr-CA`)|`fr.resx`|`kilomètre par heure`, `mètre par seconde au carré`, `mètre cube`, `newton-mètre`

```csharp
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

var acceleration = Acceleration.Of(9.81, AccelerationUnit.Meter.Per.Second.Squared);
acceleration.ToString("|n", new CultureInfo("nl-NL")); // "9,81 meter per seconde kwadraat"
acceleration.ToString("|n", CultureInfo.InvariantCulture); // "9.81 meter per second squared"

// Dutch names with other number formatting, for a single call
var dutchNames = new UnitFormatInfo(CultureInfo.InvariantCulture, DefaultUnitNameLocalizer.ForCulture(new CultureInfo("nl-NL")));
acceleration.ToString("|n", dutchNames); // "9.81 meter per seconde kwadraat"

// Use the nl-NL names for en-US as well
UnitFormatInfo.Register(new CultureInfo("en-US"), DefaultUnitNameLocalizer.ForCulture(new CultureInfo("nl-NL")));
```

##### Custom localizers

To add or replace a language in your own application, register a localizer for a culture via `UnitFormatInfo.Register`; this takes precedence over the built-in resource files, and `UnitFormatInfo.Unregister` removes it again. 
The easiest way to add a localizer is by creating a custom resource file and passing it to `DefaultUnitNameLocalizer.FromResource`,
Alternatively, you can implement your own localizer by subclassing `UnitNameLocalizer` or implementing `IUnitNameLocalizer` directly. The following example shows how to derive from `UnitNameLocalizer`. 
It builds names from the structure of each unit (`IUnit.NameParts`), so you only translate the declared units and the prefixes; prefixed and composite units (e.g. `kilometer per hour`) are composed automatically. 
Everything that is not overridden falls back to English:

```csharp
sealed class SpanishUnitNames : UnitNameLocalizer
{
    // Declared units are identified by a stable key: "{UnitType}.{Property}", e.g. "LengthUnit.Meter"
    protected override bool TryGetDeclaredName(string key, [NotNullWhen(true)] out string? name)
    {
        name = key switch
        {
            "TimeUnit.Second" => "segundo",
            "TimeUnit.Hour" => "hora",
            _ => null
        };
        return name is not null;
    }

    // Grammar of composite units: the word for "per" and powers written after ("squared") or before ("cubic") the unit
    protected override string PerWord => "por";
    protected override string GetPowerSuffix(uint power) => power == 2 ? "al cuadrado" : $"a la potencia {power}";
}

UnitFormatInfo.Register(new CultureInfo("es"), new SpanishUnitNames());

acceleration.ToString("|n", new CultureInfo("es-ES")); // "9,81 meter por segundo al cuadrado"
```

Override `GetPrefixName` to translate metric and binary prefixes (`kilo`, `kibi`, ...), `GetPrefixedName` or `GetTermName` to change how prefixes and powers are combined with a unit, `GetConditionsName` to translate units at reference conditions (e.g. `normal cubic meter`), or `GetCompositeName` for a completely different word order. For full control, implement `IUnitNameLocalizer` directly. `IUnit.NameParts` describes each name as a `SimpleUnitName` (declared or custom unit, with its key), a `PrefixedUnitName` (prefix + unit), a `CompositeUnitName` (units with their powers, negative in the denominator) or a `ConditionsUnitName` (conditions + unit, e.g. `normal` + `cubic meter`).

In a resource file, units at reference conditions are translated with the `Conditions.normal` and `Conditions.standard` entries, in which `{0}` is replaced by the unit name, e.g. `{0} normal` (`mètre cube normal`) or `Norm{0}` (compounded to `Normkubikmeter`).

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
|Information|b|Information is the amount of (digital) data, expressed in bits, bytes, octets or their metric (kB) and binary (KiB) multiples.|[link](https://en.wikipedia.org/wiki/Units_of_information)
|InformationRate|b.s^-1|Information rate (bit rate) is the amount of information transferred or processed per unit of time.|[link](https://en.wikipedia.org/wiki/Bit_rate)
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
|NormalVolume|m^3ₙ|Normal volume is the volume of a gas at normal conditions (0 °C and 1 atm), see [normal and standard volumes](#normal-and-standard-volumes).|[link](https://en.wikipedia.org/wiki/Standard_cubic_meter)
|NormalVolumeFlow|m^3ₙ.s^-1|Normal volume flow is the movement of a normal volume per unit of time, see [normal and standard volumes](#normal-and-standard-volumes).|[link](https://en.wikipedia.org/wiki/Volumetric_flow_rate)
|OpticalPower|dpt|Optical power is the degree to which a lens, mirror, or other optical system converges or diverges light.|[link](https://en.wikipedia.org/wiki/Optical_power)
|Permeability|H.m^-1|Permeability is a measure of how easily a material allows magnetic field lines to pass through it.|[link](https://en.wikipedia.org/wiki/Permeability_(electromagnetism))
|Permittivity|F.m^-1|Permittivity is a measure of how much electric field is 'permitted' to pass through a material.|[link](https://en.wikipedia.org/wiki/Permittivity)
|Pop|m.s^-6|Pop is the sixth derivative of position|[link](https://en.wikipedia.org/wiki/Fourth,_fifth,_and_sixth_derivatives_of_position#Sixth_derivative)
|Power|W|Power is the rate at which work is done or energy is transferred.|[link](https://en.wikipedia.org/wiki/Power_%28physics%29)
|Pressure|Pa|Pressure is the force applied perpendicular to the surface of an object per unit area over which that force is distributed. Absolute, gauge and differential pressures are supported through `Pressure<TValue, TReference>`, see [pressure references](#pressure-references-absolute-gauge-and-differential).|[link](https://en.wikipedia.org/wiki/Pressure)
|PressureGradient|Pa.m^-1|Pressure gradient is the change of pressure per unit of length.|[link](https://en.wikipedia.org/wiki/Pressure_gradient)
|Radiance|W.sr^-1.m^-2|Radiance is the radiant flux emitted per unit solid angle per unit projected area.|[link](https://en.wikipedia.org/wiki/Radiance)
|RadiantIntensity|W.sr^-1|Radiant intensity is the radiant flux emitted per unit solid angle.|[link](https://en.wikipedia.org/wiki/Radiant_intensity)
|Radioactivity|Bq|Radioactivity is the number of nuclear decays per unit of time.|[link](https://en.wikipedia.org/wiki/Becquerel)
|Ratio|:1|A ratio is a dimensionless quantity that expresses the relative size of two quantities, e.g. as a percentage or in parts per million. Dividing two quantities of the same type results in a `Ratio`, see [ratios](#ratios).|[link](https://en.wikipedia.org/wiki/Ratio)
|ReactionRate|mol.m^-3.s^-1|Reaction rate is the amount of substance converted per unit volume per unit time.|[link](https://en.wikipedia.org/wiki/Reaction_rate)
|Snap|m.s^-4|Snap is the fourth time derivative of position.|[link](https://en.wikipedia.org/wiki/Fourth,_fifth,_and_sixth_derivatives_of_position#Sixth_derivative)
|SolidAngle|sr|In geometry, a solid angle is a measure of the amount of the field of view from some particular point that a given object covers. That is, it is a measure of how large the object appears to an observer looking from that point.|[link](https://en.wikipedia.org/wiki/Solid_angle)
|SpecificHeatCapacity|J.K^-1.kg^-1|Specific heat capacity is the heat required to raise the temperature of a unit mass by one unit of temperature.|[link](https://en.wikipedia.org/wiki/Specific_heat_capacity)
|StandardVolume|m^3ₛ|Standard volume is the volume of a gas at standard conditions (20 °C and 1 atm), see [normal and standard volumes](#normal-and-standard-volumes).|[link](https://en.wikipedia.org/wiki/Standard_cubic_foot)
|StandardVolumeFlow|m^3ₛ.s^-1|Standard volume flow is the movement of a standard volume per unit of time, see [normal and standard volumes](#normal-and-standard-volumes).|[link](https://en.wikipedia.org/wiki/Volumetric_flow_rate)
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

### Pressure references (absolute, gauge and differential)

Pressures are often measured relative to a reference. `Pressure<TValue, TReference>` stores the reference in the type, so pressures with different references can't be mixed by accident:

|Reference|Postfix|Referenced to|
|---|---|---|
|`Absolute`|`(a)`|A perfect vacuum (0 Pa)|
|`Gauge`|`(g)`|Standard atmospheric pressure (1 atm = 101325 Pa)|
|`Differential`|`(d)`|Another, unknown pressure (a pressure difference)|

Referenced units are created from any `PressureUnit` with the `Absolute()`, `Gauge()`, `Differential()` or `ReferencedTo<TReference>()` extension methods:

```csharp
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

PressureUnit<Gauge> barGauge = PressureUnit.Bar.Gauge();          // "bar (g)"
PressureUnit<Absolute> pascalAbsolute = PressureUnit.Pascal.Absolute(); // "Pa (a)"
PressureUnit<Differential> barDifferential = PressureUnit.Bar.ReferencedTo<Differential>(); // "bar (d)"
PressureUnit unreferenced = barGauge.BaseForm;                   // PressureUnit.Bar

var tyre = Pressure<double, Gauge>.Of(2.2, PressureUnit.Bar.Gauge());

// Unit conversions keep the reference
Pressure<double, Gauge> tyreInPascal = tyre.ConvertTo(PressureUnit.Pascal.Gauge()); // 220000 Pa (g)

// Differential pressures are the delta type: they can be added to or subtracted from any referenced pressure.
// The result keeps the unit and reference of the left operand.
var drop = Pressure<double, Differential>.Of(30000, PressureUnit.Pascal.Differential());
Pressure<double, Gauge> afterLeak = tyre - drop;                // 1.9 bar (g)

// Casting to an unreferenced Pressure<TValue> ignores the reference pressure, the value is reinterpreted.
var atm = Pressure<double, Gauge>.Of(0, PressureUnit.Bar.Gauge());
Pressure<double> unreferenced = (Pressure<double>)atm;          // 0 bar
```

To convert between references, use the `ConvertTo<TReferenceTo>` method of `Pressure<TValue, TReference>`.

```csharp
var absoluteTyre = tyre.ConvertTo<Absolute>();   // 3.21325 bar (a)
var gaugeTyre = absoluteTyre.ConvertTo<Gauge>(); // 2.2 bar (g)
```

A differential pressure has no known reference, so converting it to or from `Absolute` or `Gauge` throws an `InvalidOperationException`.

### Normal and standard volumes

The volume of a gas depends on its temperature and pressure, so gas volumes and flows are often specified at reference conditions. `NormalVolume` and `StandardVolume` (and the corresponding `NormalVolumeFlow` and `StandardVolumeFlow`) store these conditions in their unit type, `VolumeUnit<TConditions>` and `VolumeFlowUnit<TConditions>`, so they can't be mixed with each other or with an actual `Volume` by accident:

|Conditions|Postfix|ASCII postfix|Temperature|Pressure|
|---|---|---|---|---|
|`NormalConditions`|`ₙ` (subscript n)|`n`|0 °C|1 atm (101325 Pa)|
|`StandardConditions`|`ₛ` (subscript s)|`s`|20 °C|1 atm (101325 Pa)|

Units at conditions are created from any `VolumeUnit` or `VolumeFlowUnit` with the `Normal()`, `Standard()` or `AtConditions<TConditions>()` extension methods:

```csharp
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

VolumeUnit<NormalConditions> normalCubicMeter = VolumeUnit.SIBaseUnit.Normal();      // "m³ₙ"
VolumeUnit<StandardConditions> standardLiter = VolumeUnit.Liter.Standard();          // "lₛ"
VolumeFlowUnit<NormalConditions> normalCubicMeterPerHour = VolumeFlowUnit.CreateFrom(LengthUnit.Meter, TimeUnit.Hour).Normal(); // "m³ₙ·h⁻¹"
VolumeUnit actual = standardLiter.BaseForm;                                          // VolumeUnit.Liter

var gas = NormalVolume.Parse("1200 m³ₙ");

NormalVolumeFlow flow = gas / Time.Of(4, TimeUnit.Hour);                            // 300 m³ₙ·h⁻¹
NormalVolume perDay = flow * Time.Of(1, TimeUnit.Day);                              // 7200 m³ₙ
Time duration = gas / flow;                                                         // 14400 s

// Converting between conditions for generic volume flows uses the ideal gas law:
// V₂ = V₁ · (p₁ / p₂) · (T₂ / T₁)
var normalFlow = VolumeFlow<double, NormalConditions>.Of(300, VolumeFlowUnit<NormalConditions>.SIBaseUnit);
VolumeFlow<double, StandardConditions> standardFlow = normalFlow.ConvertUsingIdealGasLaw<NormalConditions, StandardConditions>();   // ≈ 321.97 m³·s⁻¹
```

The gas flow units of mass flow controllers are available in `NormalVolumeFlowUnits`. Although their names say "standard", they are specified at normal conditions (0 °C and 1 atm), so they are units of `NormalVolumeFlow`:

|Unit|Abbreviation|Equal to|
|---|---|---|
|`NormalVolumeFlowUnits.SCCM`|`sccm`|ccₙ·m⁻¹|
|`NormalVolumeFlowUnits.SLPM`|`slpm`|lₙ·m⁻¹|
|`NormalVolumeFlowUnits.SLM`|`slm`|lₙ·m⁻¹ (alias of `slpm`)|

```csharp
NormalVolumeFlow flow = NormalVolumeFlow.Parse("500 sccm");                         // 500 sccm
NormalVolumeFlow slpm = flow.ConvertTo(NormalVolumeFlowUnits.SLPM);                  // 0.5 slpm
NormalVolume volume = flow * Time.Of(1, TimeUnit.Hour);                             // 30000 ccₙ
```

The plain ASCII postfix can be used instead of the subscript: the units parse from e.g. `m^3n`, `m^3n/h` or `m³s/h`, and the ASCII format (`a`) writes it, e.g. `m^3n.h^-1` (or `m^3n/h` with `af`).

### Ratios

`Ratio` is a dimensionless quantity with its own `RatioUnit`, so it can be converted, compared, parsed and formatted like any other quantity:

|Unit|Abbreviation|Factor|
|---|---|---|
|`RatioUnit.ToOne` (base unit)|`:1`|1|
|`RatioUnit.PerUnit`|`pu`|1|
|`RatioUnit.Percent`|`%`|10^-2|
|`RatioUnit.PerMille`|`‰`|10^-3|
|`RatioUnit.Permyriad`|`‱`|10^-4|
|`RatioUnit.PartsPerMillion`|`ppm`|10^-6|
|`RatioUnit.PartsPerBillion`|`ppb`|10^-9|
|`RatioUnit.PartsPerTrillion`|`ppt`|10^-12|

```csharp
using Quantify.NET.Extensions.Builders;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

Ratio share = Ratio.Of(25, RatioUnit.Percent);       // "25 %"
Ratio<double> impurity = 150d.PartsPerMillion;        // "150 ppm"
Ratio odds = Ratio.Of(2, RatioUnit.ToOne);           // "2:1", or "2 to 1" with the "|n" format

Ratio parsed = Ratio.Parse("25 %");
Ratio oddsInPercent = odds.ConvertTo(RatioUnit.Percent); // "200 %"
bool equal = share == Ratio.Of(0.25, RatioUnit.ToOne); // true
```

Dividing two quantities of the same type results in a `Ratio<TValue>` (implicitly convertible to `Ratio`). The units of both operands are kept in the composite ratio unit, so no precision is lost until the ratio is converted:

```csharp
Ratio<double> ratio = Length.Of(1, LengthUnit.Centi.Meter) / Length.Of(2, LengthUnit.Meter); // "0.5 cm/m"

Ratio percentage = ratio.ConvertTo(RatioUnit.Percent);     // "0.5 %"
Ratio toOne = ratio.ConvertTo(RatioUnit.ToOne);            // "0.005:1"

Ratio content = Mass.Of(250, MassUnit.Gram) / Mass.Of(1, MassUnit.Kilo.Gram); // "250 g/kg" (25 %)
```

Quantities can be scaled by multiplying or dividing them by a ratio. The ratio is converted to `RatioUnit.ToOne` and the result keeps the unit of the quantity:

```csharp
Length scaled = Length.Of(10, LengthUnit.Meter) * share;          // "2.5 m"
Length whole = scaled / share;                                    // "10 m"
Mass trace = impurity * Mass.Of(200, MassUnit.Gram);             // "0.03 g"
Length<float> doubledLength = Length<float>.Of(10, LengthUnit.Meter) * Ratio<float>.Of(2, RatioUnit.ToOne); // "20 m"
Ratio compound = share * Ratio.Of(20, RatioUnit.Percent);        // "5 %"
```

Double based quantities accept both `Ratio` and `Ratio<double>`, generic quantities accept `Ratio<TValue>`. Dividing a ratio by a ratio is the division of two quantities of the same type, so it results in a composite ratio (e.g. `%/%`) just like `a / b` above. Quantities relative to a reference point (`Temperature`, `ElectricPotential` and referenced pressures `Pressure<TValue, TReference>`) can't be multiplied or divided by a ratio, because the result would depend on that reference point; scale their difference types (e.g. `TemperatureDifference`) instead.

`ratio.Value` and the explicit `(double)ratio` cast return the value in the ratio's *current* unit (`0.5` for `0.5 cm/m`). Convert to `RatioUnit.ToOne` first when the ratio is needed as a plain number:

```csharp
double factor = (double)share.ConvertTo(RatioUnit.ToOne);   // 0.25
```

> **Migrating from `Quantify.NET.Values.Ratio`**: the former `Ratio<T>` and `Ratio<TQuantity, T>` value types in the `Quantify.NET.Values` namespace are obsolete. They are implicitly convertible from the `Ratio<T>` quantity (converted to `RatioUnit.ToOne`), so existing code like `Ratio<Length, double> r = a / b;` keeps compiling and returns the same value. Note that code using `var r = a / b;` now gets the `Ratio<T>` quantity, whose `Value` is expressed in the composite unit (e.g. `cm/m`).

## Examples

The repository contains runnable example projects:

|Project|Description
|---|---
|[UnitConversionExample.Wpf](UnitConversionExample.Wpf)|WPF unit converter for every supported quantity. Units can be picked from a list or typed freely (parsing), and the conversion is shown side by side for `float`, `double` and all `Rational` backing types.
|[PhysicsSimulationExample](PhysicsSimulationExample)|Console app simulating a projectile and a car accelerating from 0-100 km/h. Shows the fluent builders, mixed input units and type-safe quantity arithmetic (e.g. `Mass * Acceleration → Force`, `Power / Velocity → Force`, `Force * Length → Energy`), validated against the analytic solution.
|[PrecisionShowcase](PrecisionShowcase)|Console app running the same generic quantity calculations (accumulation, unit round trips, catastrophic cancellation, ...) for every backing type, and reporting the exact relative error and the time taken.

Run a console example with `dotnet run --project PhysicsSimulationExample` or `dotnet run -c Release --project PrecisionShowcase`.

## License

Quantify.NET is licensed under the MIT License. See [LICENSE](LICENSE.md) for details.


## Benchmarks

``` ini
BenchmarkDotNet v0.15.8, Windows 11 (10.0.26200.9911/25H2/2025Update/HudsonValley2)
Intel Core Ultra 7 255H 2.00GHz, 1 CPU, 16 logical and 16 physical cores
.NET SDK 11.0.100
  [Host]     : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.15 (10.0.15, 10.0.1526.53008), X64 RyuJIT x86-64-v3
```

### Numeric types (mean time / allocated)

| Method     | double   | Rational32 | Rational64 | Rational128 | Rational256 |
|----------- |---------:|-----------:|-----------:|------------:|------------:|
| Add        | 0.43 ns  | 26.98 ns   | 26.96 ns   | 26.25 ns    | 33.48 ns    |
| Multiply   | 0.44 ns  | 214.33 ns / 46 B | 345.06 ns / 271 B | 949.28 ns | 230.46 ns |
| Divide     | 0.82 ns  | 184.66 ns / 37 B | 289.87 ns / 234 B | 165.95 ns / 39 B | 229.72 ns |
| Compare    | 0.45 ns  | 24.33 ns   | 24.09 ns   | 25.24 ns    | 41.94 ns    |
| FromDouble | 0.27 ns  | 452.04 ns / 492 B | 355.50 ns / 273 B | 78.13 ns | 82.81 ns |
| ToDouble   | 0.36 ns  | 14.06 ns   | 14.59 ns   | 24.49 ns / 64 B | 34.13 ns / 64 B |
| Format     | 96.07 ns / 64 B | 236.13 ns / 51 B | 603.60 ns / 64 B | 3,024.79 ns / 2480 B | 3,155.27 ns / 2480 B |

Values without an allocation have no heap allocations.

### Quantity backing types (mean time / allocated)

| Method          | double   | float    | Rational64 | Rational128 |
|---------------- |---------:|---------:|-----------:|------------:|
| Add_SameUnit    | 2.43 ns  | 2.80 ns  | 150.9 ns   | 226.4 ns    |
| Add_MixedUnit   | 2.91 ns  | 2.99 ns / 32 B | 567.3 ns / 32 B | 1,733.4 ns |
| ConvertTo       | 2.33 ns  | 2.40 ns / 32 B | 301.0 ns / 32 B | 520.9 ns   |
| Multiply_ToArea | 3.06 ns  | 3.28 ns / 32 B | 597.0 ns / 32 B | 1,776.9 ns |
| Compare         | 6.52 ns  | 7.54 ns  | 708.3 ns / 185 B | 1,882.4 ns / 277 B |

### Quantity arithmetic (mean time, grouped by operation)

| Method                | Category    | Mean      | Allocated |
|---------------------- |------------ |----------:|----------:|
| Add_Double            | Add         | 0.46 ns   | -         |
| Add_SameUnit          | Add         | 1.46 ns   | -         |
| Add_MixedUnit         | Add         | 1.98 ns   | -         |
| Subtract_Double       | Subtract    | 0.46 ns   | -         |
| Subtract_MixedUnit    | Subtract    | 1.91 ns   | -         |
| MultiplyScalar_Double | Scalar      | 0.47 ns   | -         |
| MultiplyScalar        | Scalar      | 0.57 ns   | -         |
| Divide_Double         | NewQuantity | 0.92 ns   | -         |
| LengthTimesLength     | NewQuantity | 2.14 ns   | -         |
| MassDividedByVolume   | NewQuantity | 15.44 ns  | -         |

All quantity arithmetic is allocation-free, typically within 2-4x of the raw primitive (`double`) operation.

### Quantity comparison (mean time)

| Method           | Same unit | Mixed units |
|----------------- |----------:|------------:|
| LessThan_Double  | 0.59 ns   | 0.61 ns     |
| LessThan         | 4.30 ns   | 5.25 ns     |
| Equality         | 8.66 ns   | 11.89 ns    |
| CompareTo        | 3.12 ns   | 5.47 ns     |

### Composite unit creation (mean time / allocated)

| Method             | Mean     | Allocated |
|------------------- |---------:|----------:|
| Fluent_Density     | 82.4 ns  | 272 B     |
| Fluent_Power       | 88.1 ns  | 464 B     |
| CreateFrom_Density | 8.1 ns   | -         |
| CreateFrom_Pop     | 7.8 ns   | -         |


### Unit conversion (`ConvertUnit`, mean time)

| Quantity                    | Simple   | Prefixed | Composite | Mixed    |
|---------------------------- |---------:|---------:|----------:|---------:|
| Density                     | 2.22 ns  | 2.22 ns  | 7.35 ns   | 7.41 ns  |
| ElectricPotentialDifference | 7.01 ns  | 11.13 ns | 8.15 ns   | 8.53 ns  |
| Mass                        | 7.40 ns  | 10.75 ns | 2.25 ns   | 10.31 ns |
| Pop                         | 2.22 ns  | 2.20 ns  | 7.63 ns   | 7.24 ns  |
| Power                       | 10.05 ns | 841.9 ns / 1230 B | 7.99 ns | 115.1 ns / 155 B |

All linear conversions are allocation-free and run in single-digit nanoseconds. `Power`'s `Prefixed` and
`Mixed` cases involve a non-linear (affine) conversion step, which allocates.

### Unit conversion linearity (mean time / allocated)

| Method              | Mean         | Allocated |
|-------------------- |-------------:|----------:|
| ConvertTo_Linear    | 1.58 ns      | -         |
| ConvertTo_NonLinear | 11,871.2 ns  | 15,246 B  |

Linear conversions (the overwhelming majority of unit conversions) are ~7,500x faster than non-linear/affine
ones, which require building an intermediate composite expression.

### Unit parsing (`ParseUnit`, mean time / allocated)

| Unit                            | Simple           | Prefixed         | Composite        | Mixed            |
|-------------------------------- |-----------------:|-----------------:|------------------:|------------------:|
| DensityUnit                     | 199.6 ns / 88 B   | 197.9 ns / 88 B   | 9,418.1 ns / 2096 B | 9,808.3 ns / 2096 B |
| ElectricPotentialDifferenceUnit | 33.0 ns / -       | 645.1 ns / -      | 6,349.3 ns / 1574 B | 5,902.0 ns / 1444 B |
| MassUnit                        | 55.2 ns / -       | 676.3 ns / -      | 324.5 ns / -       | 676.4 ns / -       |
| PopUnit                         | 195.5 ns / 88 B   | 193.0 ns / 88 B   | 6,561.7 ns / 2040 B | 6,540.8 ns / 2040 B |
| PowerUnit                       | 237.8 ns / 171 B  | 850.0 ns / 384 B  | 7,011.6 ns / 2757 B | 6,622.3 ns / 2449 B |

### Quantity parsing (`Parse`, mean time)

| Quantity | Culture   | Simple   | Prefixed   | Composite   | Mixed      |
|--------- |---------- |---------:|-----------:|------------:|-----------:|
| Density  | invariant | 563.2 ns | 565.5 ns   | 5,904.8 ns  | 6,052.1 ns |
| Density  | nl-NL     | 572.6 ns | 598.7 ns   | 6,305.4 ns  | 6,211.7 ns |
| Density  | de-DE     | 416.6 ns | 422.2 ns   | 4,332.2 ns  | 4,268.5 ns |
| Density  | fr-FR     | 408.3 ns | 555.9 ns   | 6,009.7 ns  | 6,011.9 ns |
| Length   | invariant | 242.0 ns | 1,088.5 ns | 62.1 ns     | 848.1 ns   |
| Length   | nl-NL     | 249.4 ns | 1,072.7 ns | 59.6 ns     | 835.5 ns   |
| Length   | de-DE     | 249.6 ns | 1,103.3 ns | 61.5 ns     | 868.5 ns   |
| Length   | fr-FR     | 248.3 ns | 1,065.0 ns | 61.4 ns     | 837.9 ns   |
| Mass     | invariant | 90.6 ns  | 712.6 ns   | 353.9 ns    | 683.8 ns   |
| Mass     | nl-NL     | 93.0 ns  | 724.0 ns   | 509.8 ns    | 960.9 ns   |
| Mass     | de-DE     | 90.1 ns  | 742.1 ns   | 357.1 ns    | 699.3 ns   |
| Mass     | fr-FR     | 91.6 ns  | 730.0 ns   | 362.9 ns    | 689.6 ns   |
| Power    | invariant | 372.0 ns | 1,264.8 ns | 11,310.9 ns | 9,879.2 ns |
| Power    | nl-NL     | 260.3 ns | 905.0 ns   | 7,597.8 ns  | 6,625.5 ns |
| Power    | de-DE     | 366.9 ns | 1,239.7 ns | 7,750.6 ns  | 6,750.7 ns |
| Power    | fr-FR     | 269.1 ns | 882.4 ns   | 7,789.8 ns  | 6,650.3 ns |

Parsing is allocation-free. The culture only affects number parsing (unit abbreviations are culture-invariant),
so the differences between cultures are mostly run-to-run variance of the randomly selected input units.

### Span-based parsing (mean time)

| Method                   | Category         | Mean     | Ratio vs. string |
|------------------------- |----------------- |---------:|------------------:|
| Quantity_Parse_String    | QuantityParse    | 56.8 ns  | 1.00              |
| Quantity_Parse_Span      | QuantityParse    | 58.0 ns  | 1.02              |
| Quantity_TryParse_String | QuantityTryParse | 51.0 ns  | 1.00              |
| Quantity_TryParse_Span   | QuantityTryParse | 44.0 ns  | 0.86              |
| Unit_Parse_String        | UnitParse        | 8.0 ns   | 1.00              |
| Unit_Parse_Span          | UnitParse        | 15.1 ns  | 1.89              |
| Unit_TryParse_String     | UnitTryParse     | 7.2 ns   | 1.00              |
| Unit_TryParse_Span       | UnitTryParse     | 7.1 ns   | 0.99              |

### Quantity formatting (mean time / allocated, `Length`, simple unit)

| Format       | ToString         | Interpolated  | TryFormat (span) |
|------------- |-----------------:|--------------:|------------------:|
| (default)    | 93.8 ns / 66 B    | 90.9 ns / 66 B  | 80.6 ns / -       |
| `{V:F1} {U}` | 518.7 ns / 1621 B | 90.9 ns / 66 B  | 529.5 ns / 1669 B |
| `{V} {U:n}`  | 554.5 ns / 1735 B | 94.4 ns / 66 B  | 559.7 ns / 1775 B |
| `\|f`        | 104.2 ns / 90 B   | 90.7 ns / 66 B  | 87.3 ns / -       |
| `F1`         | 68.4 ns / 42 B    | 91.3 ns / 66 B  | 59.1 ns / -       |
| `F1\|af`     | 158.6 ns / 106 B  | 110.7 ns / 66 B | 93.1 ns / -       |

### Localized unit names (`n` format, `PowerUnit`, mean time / allocated)

| Culture   | Method                      | Simple           | Prefixed         | Composite         | Mixed             |
|---------- |---------------------------- |-----------------:|-----------------:|------------------:|------------------:|
| invariant | `unit.ToString("n")`        | 4.2 ns / -       | 4.2 ns / -       | 4.3 ns / -        | 4.3 ns / -        |
| invariant | `quantity.ToString("\|n")`  | 100.4 ns / 117 B | 99.8 ns / 104 B  | 113.8 ns / 148 B  | 112.0 ns / 143 B  |
| nl-NL     | `unit.ToString("n")`        | 14.4 ns / -      | 50.3 ns / 133 B  | 236.0 ns / 819 B  | 198.3 ns / 688 B  |
| nl-NL     | `quantity.ToString("\|n")`  | 109.2 ns / 126 B | 144.7 ns / 237 B | 503.8 ns / 1394 B | 436.0 ns / 1155 B |
| de-DE     | `unit.ToString("n")`        | 14.3 ns / -      | 51.3 ns / 164 B  | 246.3 ns / 904 B  | 209.7 ns / 761 B  |
| de-DE     | `quantity.ToString("\|n")`  | 107.5 ns / 125 B | 144.0 ns / 268 B | 505.4 ns / 1424 B | 406.6 ns / 1182 B |
| fr-FR     | `unit.ToString("n")`        | 14.2 ns / -      | 47.2 ns / 133 B  | 209.6 ns / 776 B  | 178.5 ns / 656 B  |
| fr-FR     | `quantity.ToString("\|n")`  | 109.5 ns / 115 B | 140.0 ns / 237 B | 406.4 ns / 1185 B | 369.5 ns / 1003 B |

The invariant culture returns the stored English name. Other cultures look up simple unit names in their
resources, and compose prefixed and composite names from their parts on each call.

### JSON serialization (mean time / allocated)

| Method             | Object format            | String format            |
|------------------- |-------------------------:|-------------------------:|
| Serialize_Single   | 189.1 ns / 104 B         | 146.0 ns / 136 B         |
| Deserialize_Single | 1,028.7 ns / 96 B        | 798.6 ns / 64 B          |
| Serialize_Array    | 15,907.5 ns / 11288 B    | 14,723.0 ns / 15544 B    |
| Deserialize_Array  | 353,653.3 ns / 103536 B  | 325,231.0 ns / 100688 B  |

### Cold start (mean time)

| Scenario            | Mean     |
|-------------------- |---------:|
| ConvertTo           | 15.37 ms |
| ParseQuantity       | 20.88 ms |
| Units_Length        | 29.38 ms |
| FluentCompositeUnit | 36.37 ms |
| ParseUnit_Composite | 40.88 ms |
| Units_Power         | 50.76 ms |
| FormatLocalizedName | 92.28 ms |

`FormatLocalizedName` formats `5 km` with its German name, which includes loading the `de-DE` culture data and
the embedded unit name resources.
