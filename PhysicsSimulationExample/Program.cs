using System.Globalization;
using PhysicsSimulationExample.Simulations;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Quantify.NET - Physics simulation example");
Console.WriteLine("==========================================");
Console.WriteLine("Every variable below is a strongly typed quantity. Mixing up dimensions (e.g. adding a");
Console.WriteLine("velocity to a length, or passing a force where a mass is expected) is a compile-time error.");
Console.WriteLine();

ProjectileSimulation.Run();
CarAccelerationSimulation.Run();
