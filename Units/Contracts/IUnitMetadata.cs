using Apocalibs.Units.Models;
using System;
using System.Linq.Expressions;

namespace Apocalibs.Units.Contracts
{
    internal interface IUnitMetadata
    {
        Expression<Func<IUnitContainer, double>> CompoundExpression { get; }

        string SI { get; }

        UnitDefinition[] Units { get; }
    }
}