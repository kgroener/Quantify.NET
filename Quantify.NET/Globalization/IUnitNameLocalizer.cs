using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Globalization
{
    /// <summary>
    /// Provides the (localized) full names of units, used when formatting units with the <c>n</c> format flag.
    /// </summary>
    /// <remarks>
    /// Register an implementation for a culture using <see cref="UnitFormatInfo.Register"/>, or pass a
    /// <see cref="UnitFormatInfo"/> directly as format provider. Use <see cref="UnitFormatInfo.InvariantInfo"/>'s
    /// <see cref="UnitFormatInfo.NameLocalizer"/> to fall back to the default (English) names.
    /// </remarks>
    public interface IUnitNameLocalizer
    {
        /// <summary>
        /// Gets the full name of the specified unit.
        /// </summary>
        /// <param name="unit">The unit to get the name of.</param>
        /// <returns>The full name of the unit.</returns>
        string GetName(IUnit unit);
    }
}
