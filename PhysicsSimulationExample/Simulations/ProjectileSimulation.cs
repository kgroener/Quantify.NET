using Quantify.NET.Extensions.Builders;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace PhysicsSimulationExample.Simulations
{
    /// <summary>
    /// Simulates a cannonball fired from the ground (no air resistance) by numerically integrating
    /// its motion, and compares the outcome with the closed-form solution.
    /// </summary>
    internal static class ProjectileSimulation
    {
        public static void Run()
        {
            Console.WriteLine("1. Projectile motion");
            Console.WriteLine("--------------------");

            // Inputs, deliberately in mixed units, built with the fluent builders or Quantity.Of(value, unit).
            Mass mass = 12d.Pound;
            Velocity muzzleVelocity = Velocity.Of(820, VelocityUnit.Foot.Per.Second);
            Angle elevation = Angle.Of(38, AngleUnit.Degree);
            Acceleration gravity = 9.80665d.Meter.Per.Second.Squared;
            Time timeStep = 5d.Milli.Second;

            Console.WriteLine($"Cannonball mass   : {mass} ({mass.ConvertTo(MassUnit.Kilo.Gram):F2})");
            Console.WriteLine($"Muzzle velocity   : {muzzleVelocity} ({muzzleVelocity.ConvertTo(VelocityUnit.Meter.Per.Second):F1})");
            Console.WriteLine($"Elevation         : {elevation}");
            Console.WriteLine($"Gravity           : {gravity}");
            Console.WriteLine($"Integration step  : {timeStep}");
            Console.WriteLine();

            double radians = elevation.ConvertTo(AngleUnit.Radian).Value;
            Velocity vx = muzzleVelocity * Math.Cos(radians);
            Velocity vy = muzzleVelocity * Math.Sin(radians);

            // Numerical (semi-implicit Euler) integration: v += a·dt, s += v·dt
            Length x = 0d.Meter;
            Length y = 0d.Meter;
            Length apex = y;
            Time elapsed = 0d.Second;
            Length ground = 0d.Meter;

            do
            {
                vy -= gravity * timeStep;   // Acceleration × Time → Velocity
                x += vx * timeStep;         // Velocity × Time → Length
                y += vy * timeStep;
                elapsed += timeStep;

                if (y > apex)
                {
                    apex = y;
                }
            }
            while (y > ground);

            // Closed-form solution, composed only from dimensionally valid operations.
            Velocity vy0 = muzzleVelocity * Math.Sin(radians);
            Time analyticFlightTime = vy0 / gravity * 2;    // Velocity ÷ Acceleration → Time
            Length analyticRange = vx * analyticFlightTime; // Velocity × Time → Length
            Length analyticApex = vy0 * (vy0 / gravity) / 2;

            Console.WriteLine($"{"",-18}{"Simulated",18}{"Analytic",18}{"Deviation",12}");
            PrintComparison("Flight time", elapsed.ConvertTo(TimeUnit.Second), analyticFlightTime.ConvertTo(TimeUnit.Second), elapsed / analyticFlightTime);
            PrintComparison("Range", x.ConvertTo(LengthUnit.Kilo.Meter), analyticRange.ConvertTo(LengthUnit.Kilo.Meter), x / analyticRange);
            PrintComparison("Apex height", apex.ConvertTo(LengthUnit.Meter), analyticApex.ConvertTo(LengthUnit.Meter), apex / analyticApex);
            Console.WriteLine();

            // Derived quantities.
            Force weight = mass * gravity;                  // Mass × Acceleration → Force
            Energy potentialEnergyAtApex = weight * apex;   // Force × Length → Energy
            Momentum launchMomentum = mass * muzzleVelocity;  // Mass × Velocity → Momentum

            Console.WriteLine($"Weight                 : {weight.ConvertTo(ForceUnit.Newton):F1} ({weight.ConvertTo(ForceUnit.PoundForce):F1})");
            Console.WriteLine($"Potential energy @apex : {potentialEnergyAtApex.ConvertTo(EnergyUnit.Kilo.Joule):F1} ({potentialEnergyAtApex.ConvertTo(EnergyUnit.FootPound):N0})");
            Console.WriteLine($"Launch momentum        : {launchMomentum.ConvertTo(MomentumUnit.Kilo.Gram.Meter.Per.Second):F1}");
            Console.WriteLine($"Range in other units   : {x.ConvertTo(LengthUnit.Mile):F3} | {x.ConvertTo(LengthUnit.Yard):N0} | {x.ConvertTo(LengthUnit.NauticalMile):F3}");
            Console.WriteLine();

            // None of these compile - the type system catches the physics mistakes:
            //   Length wrong1 = vx * mass;            // Velocity × Mass is a Momentum, not a Length
            //   Velocity wrong2 = x + vx;             // Cannot add a Velocity to a Length
            //   Energy wrong3 = weight * timeStep;    // Force × Time is an Impulse, not an Energy
        }

        private static void PrintComparison<TQuantity>(string label, TQuantity simulated, TQuantity analytic, double ratio)
            where TQuantity : IFormattable
        {
            Console.WriteLine($"{label,-18}{simulated.ToString("F3", null),18}{analytic.ToString("F3", null),18}{ratio - 1,12:P3}");
        }
    }
}
