using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Apocalibs.Units.Models;

namespace Apocalibs.Units.Contracts
{
    internal interface IUnitMetadata
    {
        Expression<Func<IUnitContainer, double>> CompoundExpression { get; }

        string SI { get; }

        IReadOnlyDictionary<string, UnitDefinition> Units { get; }
    }
}