using System.Collections.Generic;
using Quantify.NET.Metadata.Contracts;

namespace Quantify.NET.Metadata.Models
{
    internal struct SIDimensions
    {
        public int AmountOfSubstance { get; set; }
        public int ElectricalCurrent { get; set; }
        public int Length { get; set; }
        public int LuminousIntensity { get; set; }
        public int Mass { get; set; }
        public int Temperature { get; set; }
        public int Time { get; set; }

        public static SIDimensions operator -(SIDimensions a, SIDimensions b)
        {
            return new SIDimensions
            {
                AmountOfSubstance = a.AmountOfSubstance - b.AmountOfSubstance,
                ElectricalCurrent = a.ElectricalCurrent - b.ElectricalCurrent,
                Length = a.Length - b.Length,
                LuminousIntensity = a.LuminousIntensity - b.LuminousIntensity,
                Mass = a.Mass - b.Mass,
                Temperature = a.Temperature - b.Temperature,
                Time = a.Time - b.Time
            };
        }

        public static SIDimensions operator +(SIDimensions a, SIDimensions b)
        {
            return new SIDimensions
            {
                AmountOfSubstance = a.AmountOfSubstance + b.AmountOfSubstance,
                ElectricalCurrent = a.ElectricalCurrent + b.ElectricalCurrent,
                Length = a.Length + b.Length,
                LuminousIntensity = a.LuminousIntensity + b.LuminousIntensity,
                Mass = a.Mass + b.Mass,
                Temperature = a.Temperature + b.Temperature,
                Time = a.Time + b.Time
            };
        }

        public SIDimensions AsBaseDimensions()
        {
            return new SIDimensions
            {
                AmountOfSubstance = AmountOfSubstance == 0 ? 0 : 1,
                ElectricalCurrent = ElectricalCurrent == 0 ? 0 : 1,
                Length = Length == 0 ? 0 : 1,
                LuminousIntensity = LuminousIntensity == 0 ? 0 : 1,
                Mass = Mass == 0 ? 0 : 1,
                Temperature = Temperature == 0 ? 0 : 1,
                Time = Time == 0 ? 0 : 1
            };
        }

        public bool Contains(SIDimensions other)
        {
            var a = other.AmountOfSubstance == 0 || other.AmountOfSubstance == AmountOfSubstance;
            var e = other.ElectricalCurrent == 0 || other.ElectricalCurrent == ElectricalCurrent;
            var le = other.Length == 0 || other.Length == Length;
            var lu = other.LuminousIntensity == 0 || other.LuminousIntensity == LuminousIntensity;
            var m = other.Mass == 0 || other.Mass == Mass;
            var te = other.Temperature == 0 || other.Temperature == Temperature;
            var ti = other.Time == 0 || other.Time == Time;

            return a && e && le && lu && m && te && ti;
        }

        public IEnumerable<IQuantityMetadata> GetDimensionMetadatas()
        {
            if (Mass != 0)
            {
                yield return Quantify.NET.Quantities.Mass.Metadata;
            }

            if (Length != 0)
            {
                yield return Quantify.NET.Quantities.Length.Metadata;
            }

            if (Time != 0)
            {
                yield return Quantify.NET.Quantities.Time.Metadata;
            }

            if (Temperature != 0)
            {
                yield return Quantify.NET.Quantities.Temperature.Metadata;
            }

            if (ElectricalCurrent != 0)
            {
                yield return Quantify.NET.Quantities.ElectricalCurrent.Metadata;
            }

            if (AmountOfSubstance != 0)
            {
                yield return Quantify.NET.Quantities.AmountOfSubstance.Metadata;
            }

            if (LuminousIntensity != 0)
            {
                yield return Quantify.NET.Quantities.LuminousIntensity.Metadata;
            }
        }

        public IEnumerable<SIDimensions> GetDimensionParts()
        {
            if (Mass != 0)
            {
                yield return new SIDimensions { Mass = Mass };
            }

            if (Length != 0)
            {
                yield return new SIDimensions { Length = Length };
            }

            if (Time != 0)
            {
                yield return new SIDimensions { Time = Time };
            }

            if (Temperature != 0)
            {
                yield return new SIDimensions { Temperature = Temperature };
            }

            if (ElectricalCurrent != 0)
            {
                yield return new SIDimensions { ElectricalCurrent = ElectricalCurrent };
            }

            if (AmountOfSubstance != 0)
            {
                yield return new SIDimensions { AmountOfSubstance = AmountOfSubstance };
            }

            if (LuminousIntensity != 0)
            {
                yield return new SIDimensions { LuminousIntensity = LuminousIntensity };
            }
        }
    }
}