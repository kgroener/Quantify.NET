using System.Numerics;

namespace PrecisionShowcase.Experiments
{
    /// <summary>
    /// A calculation that is executed once per numeric backing type and compared against an exactly known answer.
    /// </summary>
    internal interface IExperiment
    {
        string Title { get; }

        /// <summary>
        /// The exact expected answer, as an invariant decimal string.
        /// </summary>
        string Expected { get; }

        /// <summary>
        /// The unit the expected answer and the returned value are expressed in.
        /// </summary>
        string Unit { get; }

        /// <summary>
        /// Runs the calculation using <typeparamref name="TValue"/> as the quantity backing type and returns the value in <see cref="Unit"/>.
        /// </summary>
        TValue Run<TValue>() where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>;
    }
}
