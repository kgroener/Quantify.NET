using Apocalibs.Units.Types.Metadata.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace Apocalibs.Units.Types.Metadata.Models
{
    internal class SIDimensions
    {
        public int Time { get; set; }
        public int Length { get; set; }
        public int Mass { get; set; }
        public int Temperature { get; set; }
        public int Luminosity { get; set; }
        public int Current { get; set; }
        public int AmountOfSubstance { get; set; }

        public IEnumerable<IUnitMetadata> GetDimensionMetadatas()
        {
            if (Mass != 0)
            {
                yield return Types.Mass.Metadata;
            }

            if (Length != 0)
            {
                yield return Types.Length.Metadata;
            }

            if (Time != 0)
            {
                yield return Types.Time.Metadata;
            }

            if (Temperature != 0)
            {
                yield return Types.Temperature.Metadata;
            }

            if (Current != 0)
            {
                //yield return Types.Current.Metadata;
                throw new NotImplementedException("Current support is not yet implemented");
            }

            if (AmountOfSubstance != 0)
            {
                //yield return Types.AmountOfSubstance.Metadata;
                throw new NotImplementedException("AmountOfSubstance support is not yet implemented");
            }

            if (Luminosity != 0)
            {
                //yield return Types.Luminosity.Metadata;
                throw new NotImplementedException("Luminosity support is not yet implemented");
            }
        }
    }
}