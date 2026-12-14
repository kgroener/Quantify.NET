using System.Threading;

namespace Quantify.NET.Quantities.Units.Base
{
    /// <summary>
    /// A version that changes whenever a custom unit of any unit type is registered. Caches that remember that something
    /// could not be parsed use it to detect that a newly registered unit may now make the parse succeed.
    /// </summary>
    internal static class UnitRegistryVersion
    {
        private static int _current;

        public static int Current => Volatile.Read(ref _current);

        public static void Increment()
        {
            Interlocked.Increment(ref _current);
        }
    }
}
