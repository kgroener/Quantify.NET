using System;
using System.Collections.Generic;
using System.Text;

namespace Quantify.NET.Contracts
{
    public interface IQuantityUnit
    {
        string Abbreviation { get; }
        string Name { get; }
    }
}