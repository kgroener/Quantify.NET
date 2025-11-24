using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Quantify.NET.Attributes;
using System.Threading.Tasks;
using Quantify.NET.Quantities.Base.Contracts;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents a measurement of luminous flux, which quantifies the total amount of visible light emitted by a
    /// source.
    /// </summary>
    /// <remarks>Luminous flux is typically measured in lumens (lm) and is used to describe the perceived
    /// power of light. This struct provides type safety and unit association for luminous flux values in calculations
    /// and conversions.</remarks>
    [GeneratedQuantity]

    public readonly partial struct LuminousFlux : IQuantity<LuminousFlux, double, Units.LuminousFluxUnit>
    {
    }
}
