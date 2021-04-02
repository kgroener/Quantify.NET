using System;
using System.Collections.Generic;
using System.Text;
using Apocalibs.Units.Metadata.Models;

namespace Apocalibs.Units.Contracts
{
    public interface IUnitFormatExtension
    {
        string FormatUnitAbbreviation(string abbreviation, UnitMetadataFlags flags, string format = null);
        string FormatUnitName(string name, UnitMetadataFlags flags, string format = null);
    }
}
