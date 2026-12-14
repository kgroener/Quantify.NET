namespace Quantify.NET.Attributes
{
    [System.AttributeUsage(System.AttributeTargets.Class | System.AttributeTargets.Struct)]
    internal class GeneratedQuantityAttribute : System.Attribute
    {
        /// <summary>
        /// Priority used to pick a quantity when parsing input that matches multiple quantities with the same dimensions
        /// (e.g. <c>1 s</c> for both Time and HalfLife). Higher values are preferred. Defaults to 0.
        /// </summary>
        public int ParsePriority { get; set; }
    }
}
