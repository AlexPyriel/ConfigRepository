using System;
using System.Diagnostics;

namespace GDF.ConfigRepository
{
    /// <summary>
    /// Allowed range of a numeric config field (int, long, float, double, or a list of them). The importer rejects the
    /// whole import when a cell falls outside it, so a typo such as 1000 instead of 100 never reaches the game. Read in
    /// the editor only; the attribute is not compiled into player builds.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, Inherited = true)]
    [Conditional("UNITY_EDITOR")]
    public sealed class ValueRangeAttribute : Attribute
    {
        /// <summary>Creates the range; both ends are allowed values.</summary>
        /// <param name="min">Smallest allowed value.</param>
        /// <param name="max">Largest allowed value.</param>
        public ValueRangeAttribute(double min, double max)
        {
            Min = min;
            Max = max;
        }

        /// <summary>Smallest allowed value.</summary>
        public double Min { get; }

        /// <summary>Largest allowed value.</summary>
        public double Max { get; }
    }
}
