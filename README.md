# Quantify.NET

A library to make usage of quantities and unit conversions easier. 

## Strongly typed
This library provides a strongly typed way of using quantities.
This helps to show intent and also reduces the possibility of mistakes where one could pass the wrong quantity or unit into a method or member.

Every quantity has its own type and units:

```csharp
Length l = new Length(42, LengthUnit.Meter);
Time t = new Time(1337, TimeUnit.Minutes);
Velocity v = new Velocity(5, VelocityUnit.KilometerPerHour);

//Not allowed, throws compile error
Acceleration a = v; 
``` 

## Conversions
This library allows for easy conversion between units

```csharp
Length centimeters = new Length(42, LengthUnit.Centimeter);

// convert to a specified other unit
Length millimeters = centimeters.AsUnit(LengthUnit.Millimeter); 

//prints "420 mm"
Console.WriteLine(millimeters.ToString()); 

// convert to the SI unit of this quantity (For length this is meters)
Length si = centimeters.AsSI(); 

//prints "0.42 m"
Console.WriteLine(si.ToString()); 
```

## Formatting
Every quantity supports string formatting to multiple representations

```csharp
Acceleration a = new Acceleration(1.23456, AccelerationUnit.MeterPerSecondSquared);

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
//prints "1.23456 m.s⁻²"
Console.WriteLine(a.ToString("s"))

//double formatting and unit formatting can be combined
//prints "01.23 meter per second squared"
Console.WriteLine(a.ToString("00.00:L"))
```

Valid formattings for the unit part are:
| Format      | Description                                             | Example
| ----------- | ------------------------------------------------------- | -------
| empty or D  | **D**efault                                             | m/s^2 or m.s^-2 [1]
| S           | **S**hort unit                                          | m/s^2 or m.s^-2 [1]
| s           | Short unit with **s**uperscript                         | m/s² or m.s⁻² [1]
| L           | **L**ong unit                                           | meter per second squared
| RS          | Forces **R**eciprocal **S**hort format                  | m.s^-2
| Rs          | Forces **R**eciprocal short format with **s**uperscript | m.s⁻²

[1]: formatting depends on the input at creation time 

## Arithmetics
TODO

## Equality
TODO

## Benchmarks
TODO

## Precision
TODO


