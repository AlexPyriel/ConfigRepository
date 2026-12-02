#if UNITY_EDITOR
using System.Collections.Generic;

namespace GDF.ConfigRepository
{
    /// <summary>Casts boxed import rows to their typed list for the keyless config assets.</summary>
    internal static class ConfigRows
    {
        public static bool TryCast<TRow>(IReadOnlyList<object> rows, out List<TRow> typed)
            where TRow : class
        {
            typed = null;
            if (rows == null)
            {
                return false;
            }

            List<TRow> result = new(rows.Count);
            for (int i = 0; i < rows.Count; i++)
            {
                if (rows[i] is not TRow row)
                {
                    return false;
                }

                result.Add(row);
            }

            typed = result;
            return true;
        }
    }
}
#endif
