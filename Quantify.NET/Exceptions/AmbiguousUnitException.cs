using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Collections.Generic;

namespace Quantify.NET.Exceptions
{
    /// <summary>
    /// Exception thrown when a unit name or abbreviation is ambiguous.
    /// </summary>
    public class AmbiguousUnitException : ArgumentException
    {
        /// <summary>
        /// Creates a new instance of the <see cref="AmbiguousUnitException"/> class with a specified error message.
        /// </summary>
        /// <param name="message"></param>
        public AmbiguousUnitException(string message) : base(message)
        {
        }

        /// <summary>
        /// Creates a new instance of the <see cref="AmbiguousUnitException"/> class with a specified error message and the units that match.
        /// </summary>
        /// <param name="message">The error message.</param>
        /// <param name="candidates">The units that match the ambiguous unit text.</param>
        public AmbiguousUnitException(string message, IReadOnlyList<IUnit> candidates) : this(message, candidates, null)
        {
        }

        internal AmbiguousUnitException(string message, IReadOnlyList<IUnit> candidates, string? unitText) : base(message)
        {
            Candidates = candidates;
            UnitText = unitText;
        }

        /// <summary>
        /// The units that match the ambiguous unit text, in order of preference. Empty when not known.
        /// </summary>
        public IReadOnlyList<IUnit> Candidates { get; } = [];

        internal string? UnitText { get; }
    }
}
