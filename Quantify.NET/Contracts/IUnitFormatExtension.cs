using Quantify.NET.Quantities.Metadata.Models;

namespace Quantify.NET.Contracts
{
    public interface IUnitFormatExtension
    {
        string FormatUnitAbbreviation(string abbreviation, UnitMetadataFlags flags, string format = null);
        string FormatUnitName(string name, UnitMetadataFlags flags, string format = null);
    }
}
