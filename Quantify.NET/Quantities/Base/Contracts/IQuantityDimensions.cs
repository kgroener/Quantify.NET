using Quantify.NET.Quantities.SI;

namespace Quantify.NET.Quantities.Base.Contracts
{
    public interface IQuantityDimensions
    {
        /// <summary>
        /// The dimensions or powers, based on the SI base units, of the quantity.
        /// </summary>
        public static abstract Dimensions Dimensions { get; }

    }
}
