using Apocalibs.Units.Contracts;
using Apocalibs.Units.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace Apocalibs.Units.Types.Metadata
{
    internal class AreaMetadata : IUnitMetadata
    {
        public Expression<Func<IUnitContainer, double>> CompoundExpression => (c) => c.UnitOf<Length>() ^ 2;

        public string SI => "m^2";

        public IReadOnlyDictionary<string, UnitDefinition> Units => Length.Units.ToDictionary(
                k => $"{k}^2",
                k => new UnitDefinition($"{Length.Metadata.Units[k].FullName} squared", Length.Metadata.Units[k].Flags,
                    (v) => Length.Metadata.Units[k].ConvertToSI(Length.Metadata.Units[k].ConvertToSI(v)),
                    (si) => Length.Metadata.Units[k].ConvertFromSI(Length.Metadata.Units[k].ConvertFromSI(si)))
            );
    }
}