namespace Quantify.NET.Attributes
{
    [System.AttributeUsage(System.AttributeTargets.Property, AllowMultiple = true)]
    internal class UnitAliasAttribute : System.Attribute
    {
        public UnitAliasAttribute(string abbreviation, string? name = null)
        {
            Abbreviation = abbreviation;
            Name = name;
        }

        public string Abbreviation { get; }
        public string? Name { get; }
    }
}
