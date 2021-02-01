using Apocalibs.Units.Contracts;
using Apocalibs.Units.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Types.Metadata
{
    internal class LengthMetadata : IUnitMetadata
    {
        public Expression<Func<IUnitContainer, double>> CompoundExpression => c => c.UnitOf<Length>();

        public string SI => "m";

        public IReadOnlyDictionary<string, UnitDefinition> Units => new Dictionary<string, UnitDefinition>
        {
            {
                "m", new UnitDefinition("meter", UnitMetadataFlags.SI,
                    v => v, si => si)
            },
            {
                "Å", new UnitDefinition("ångström", UnitMetadataFlags.None,
                    v => v / 1E+10, si => si * 1E+10)
            },
            {
                "mi", new UnitDefinition("mile", UnitMetadataFlags.Imperial,
                    v => v / 0.00062137119, si => si * 0.00062137119)
            },
            {
                "fur", new UnitDefinition("furlong", UnitMetadataFlags.Imperial,
                    v => v / 0.004970960, si => si * 0.004970960)
            },
            {
                "ch", new UnitDefinition("chain", UnitMetadataFlags.Imperial,
                    v => v / 0.049710, si => si * 0.049710)
            },
            {
                "rd", new UnitDefinition("rod", UnitMetadataFlags.Imperial,
                    v => v * (1D / 198D), si => si / (1D / 198D))
            },
            {
                "pole", new UnitDefinition("pole", UnitMetadataFlags.Imperial,
                    v => v / 0.19883878151594686, si => si * 0.19883878151594686)
            },
            {
                "perch", new UnitDefinition("perch", UnitMetadataFlags.Imperial,
                    v => v / 0.19883878151594686, si => si * 0.19883878151594686)
            },
            {
                "fathom", new UnitDefinition("fathom", UnitMetadataFlags.Imperial,
                    v => v / 0.5464480874, si => si * 0.5464480874)
            },
            {
                "yd", new UnitDefinition("yard", UnitMetadataFlags.Imperial,
                    v => v * 0.9144, si => si / 0.9144)
            },
            {
                "ft", new UnitDefinition("foot", UnitMetadataFlags.Imperial,
                    v => v * 0.3048, si => si / 0.3048)
            },
            {
                "h", new UnitDefinition("hand", UnitMetadataFlags.Imperial,
                    v => v / 9.842519685, si => si * 9.842519685)
            },
            {
                "in", new UnitDefinition("inch", UnitMetadataFlags.Imperial,
                    v => v * 0.0254, si => si / 0.0254)
            },
            {
                "nmi", new UnitDefinition("nautical mile", UnitMetadataFlags.Maritime | UnitMetadataFlags.Imperial,
                    v => v / 0.0005399568035, si => si * 0.0005399568035)
            },
            {
                "pc", new UnitDefinition("parsec", UnitMetadataFlags.None,
                    v => v / 3.24077885e-17, si => si * 3.24077885e-17)
            },
            {
                "ly", new UnitDefinition("light-year", UnitMetadataFlags.None,
                    v => v / 1.056998307e-16, si => si * 1.056998307e-16)
            },
            {
                "AU", new UnitDefinition("astronomical unit", UnitMetadataFlags.None,
                    v => v / 6.684578083e-12, si => si * 6.684578083e-12)
            },
            {
                "planck", new UnitDefinition("planck length", UnitMetadataFlags.None,
                    v => v * 1.616255E-35, si => si / 1.616255E-35)
            }
        };
    }
}