using System.Collections.Generic;
using UnityEngine;

namespace GDF.ConfigRepository
{
    /// <summary>
    /// ScriptableObject for a sheet of exactly one row: the settings of one system, such as raid timings or interaction
    /// distances. The importer rejects a sheet with zero or several rows.
    /// </summary>
    /// <typeparam name="TSettings">Unity-serializable type of the row.</typeparam>
    public abstract class ConfigSettings<TSettings> : ScriptableObject
#if UNITY_EDITOR
        , IConfigRowsImportTarget
#endif
        where TSettings : class, new()
    {
        [SerializeField]
        private TSettings _value = new();

        /// <summary>The settings row.</summary>
        public TSettings Value => _value ??= new TSettings();

#if UNITY_EDITOR
        System.Type IConfigRowsImportTarget.RowType => typeof(TSettings);

        bool IConfigRowsImportTarget.IsSingleRow => true;

        IReadOnlyList<object> IConfigRowsImportTarget.Rows => new object[] { Value };

        bool IConfigRowsImportTarget.TrySetRows(IReadOnlyList<object> rows)
        {
            if (rows == null || rows.Count != 1 || !ConfigRows.TryCast(rows, out List<TSettings> typed))
            {
                return false;
            }

            _value = typed[0];
            UnityEditor.EditorUtility.SetDirty(this);
            return true;
        }
#endif
    }
}
