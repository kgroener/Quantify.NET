using Quantify.NET.Extensions.Builders;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace PhysicsSimulationExample.Simulations
{
    /// <summary>
    /// Simulates a car accelerating from standstill to 100 km/h. At low speed the tyres limit the drive force
    /// (traction limited), at higher speed the engine power does (F = P / v).
    /// </summary>
    internal static class CarAccelerationSimulation
    {
        public static void Run()
        {
            Console.WriteLine("2. Car acceleration (0-100 km/h)");
            Console.WriteLine("--------------------------------");

            Mass mass = 1450d.Kilo.Gram;
            Power enginePower = Power.Of(190, PowerUnit.Horsepower);
            double drivetrainEfficiency = 0.85;
            double tyreFriction = 1.0;
            double rollingResistanceCoefficient = 0.012;
            Acceleration gravity = 9.80665d.Meter.Per.Second.Squared;
            Velocity targetSpeed = Velocity.Of(100, VelocityUnit.Kilo.Meter.Per.Hour);
            Time timeStep = 10d.Milli.Second;

            Console.WriteLine($"Vehicle mass        : {mass} ({mass.ConvertTo(MassUnit.Pound):N0})");
            Console.WriteLine($"Engine power        : {enginePower} ({enginePower.ConvertTo(PowerUnit.Kilo.Watt):F1})");
            Console.WriteLine($"Drivetrain eff.     : {drivetrainEfficiency:P0}");
            Console.WriteLine($"Target speed        : {targetSpeed} ({targetSpeed.ConvertTo(VelocityUnit.MilesPerHour):F1})");
            Console.WriteLine();

            Power wheelPower = enginePower * drivetrainEfficiency;
            Force weight = mass * gravity;                          // Mass × Acceleration → Force
            Force tractionLimit = weight * tyreFriction;
            Force rollingResistance = weight * rollingResistanceCoefficient;

            Velocity speed = 0d.Meter.Per.Second;
            Length distance = 0d.Meter;
            Time elapsed = 0d.Second;
            Energy workDone = 0d.Joule;
            Impulse impulse = 0d.Kip.Second;
            Time? tractionLimitedUntil = null;

            while (speed < targetSpeed)
            {
                // Power ÷ Velocity → Force. Below a crawl the power limited force would be unbounded.
                Force powerLimited = speed > 0.1d.Meter.Per.Second ? wheelPower / speed : tractionLimit;
                Force driveForce = powerLimited < tractionLimit ? powerLimited : tractionLimit;
                Force netForce = driveForce - rollingResistance;

                if (tractionLimitedUntil is null && powerLimited < tractionLimit)
                {
                    tractionLimitedUntil = elapsed;
                }

                Acceleration acceleration = netForce / mass;            // Force ÷ Mass → Acceleration
                speed += acceleration * timeStep;                       // Acceleration × Time → Velocity
                Length step = speed * timeStep;                         // Velocity × Time → Length
                distance += step;
                workDone += netForce * step;                            // Force × Length → Energy
                impulse += netForce * timeStep;                         // Force × Time → Impulse
                elapsed += timeStep;
            }

            Momentum momentum = mass * speed;                           // Mass × Velocity → Momentum
            Power averagePower = workDone / elapsed;                    // Energy ÷ Time → Power
            Acceleration averageAcceleration = speed / elapsed;         // Velocity ÷ Time → Acceleration

            Console.WriteLine($"Traction limited    : first {tractionLimitedUntil?.ConvertTo(TimeUnit.Second):F2} (max {tractionLimit.ConvertTo(ForceUnit.Kilo.Newton):F2})");
            Console.WriteLine($"Time to 100 km/h    : {elapsed.ConvertTo(TimeUnit.Second):F2}");
            Console.WriteLine($"Distance covered    : {distance.ConvertTo(LengthUnit.Meter):F1} ({distance.ConvertTo(LengthUnit.Foot):N0})");
            Console.WriteLine($"Average acceleration: {averageAcceleration.ConvertTo(AccelerationUnit.Meter.Per.Second.Squared):F2} ({(averageAcceleration / gravity).Value:F2} g)");
            Console.WriteLine($"Work done (ΣF·Δs)   : {workDone.ConvertTo(EnergyUnit.Kilo.Joule):F1} ({workDone.ConvertTo(EnergyUnit.Kilo.Calorie):F1}) = kinetic energy");
            Console.WriteLine($"Average net power   : {averagePower.ConvertTo(PowerUnit.Kilo.Watt):F1} ({averagePower.ConvertTo(PowerUnit.Horsepower):F1})");
            Console.WriteLine();

            // Impulse (N·s) and momentum (kg·m/s) are distinct quantity types with the same dimensions,
            // so comparing them is an explicit, deliberate step rather than an accident.
            Console.WriteLine("Impulse-momentum theorem (Σ F·Δt = Δp):");
            Console.WriteLine($"  Impulse  : {impulse.ConvertTo(ImpulseUnit.Newton.Second):F1}");
            Console.WriteLine($"  Momentum : {momentum.ConvertTo(MomentumUnit.Kilo.Gram.Meter.Per.Second):F1}");
            Console.WriteLine();
        }
    }
}
