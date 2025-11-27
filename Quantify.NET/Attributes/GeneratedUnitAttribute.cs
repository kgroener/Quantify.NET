namespace Quantify.NET.Attributes
{
    [System.AttributeUsage(System.AttributeTargets.Class | System.AttributeTargets.Struct)]
    internal class GeneratedUnitAttribute : System.Attribute
    {
        public GeneratedUnitAttribute()
        {
            ValueType = typeof(double);
        }

        public System.Type ValueType { get; set; }
    }
}
