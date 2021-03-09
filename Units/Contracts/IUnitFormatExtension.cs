using System;
using System.Collections.Generic;
using System.Text;
using Apocalibs.Units.Metadata.Models;

namespace Apocalibs.Units.Contracts
{
    public interface IUnitFormatExtension
    {
        string FormatUnit(string unit, UnitMetadataFlags flags, string format = "S");
    }
}
