namespace Quantify.NET.Contracts
{
    public interface IQuantityUnit<out TUnit>
    {
        public static abstract TUnit BaseUnit { get; }

        public static abstract TUnit[] Units { get; }
    }
}