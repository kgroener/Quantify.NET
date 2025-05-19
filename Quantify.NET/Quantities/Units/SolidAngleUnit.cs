using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SolidAngeFromAngleUnitBuilder = 
    Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
        Quantify.NET.Quantities.Units.AreaUnit,
        Quantify.NET.Quantities.Units.AngleUnit,
        Quantify.NET.Quantities.Units.AngleUnit.CompositeUnitBuilder<
            Quantify.NET.Quantities.Units.AreaUnit, 
            Quantify.NET.Quantities.Units.SolidAngleUnit>>;

namespace Quantify.NET.Quantities.Units
{
    [GeneratedUnit]
    public sealed partial record SolidAngleUnit : 
        ICompositeUnit<AreaUnit, AngleUnit>, AreaUnit.IStaticAreaUnits<SolidAngeFromAngleUnitBuilder>
    {
        public bool TryGetComponents([NotNullWhen(true)] out AreaUnit? unit1, [NotNullWhen(true)] out AngleUnit? unit2)
        {
            throw new NotImplementedException();
        }

        public bool TryGetComponents([NotNullWhen(true)] out LengthUnit? unit1, [NotNullWhen(true)] out AngleUnit? unit2)
        {
            throw new NotImplementedException();
        }
    }
}
