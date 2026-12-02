using System.Collections.Generic;
using UnityEngine;

namespace GDF.ConfigRepository
{
    /// <summary>
    /// ScriptableObject for a sheet whose rows have no key, such as weather presets or reward tiers: the rows in sheet
    /// order. A sheet whose rows are looked up by an ID belongs in a <see cref="ConfigRepository{TKey, TConfig}"/>.
    /// Reading with <c>for</c> and the indexer allocates nothing.
    /// </summary>
    /// <typeparam name="TRow">Unity-serializable type of one row.</typeparam>
    public abstract class ConfigTable<TRow> : ScriptableObject
#if UNITY_EDITOR
        , IConfigRowsImportTarget
#endif
        where TRow : class
    {
        [SerializeField]
        private List<TRow> _rows = new();

        /// <summary>Number of rows.</summary>
        public int Count => _rows?.Count ?? 0;

        /// <summary>Gets a row by its position in the sheet.</summary>
        /// <param name="index">Zero-based position, from 0 to <see cref="Count"/> - 1.</param>
        public TRow this[int index] => _rows[index];

        /// <summary>All rows in sheet order.</summary>
        public IReadOnlyList<TRow> Rows => _rows ??= new List<TRow>();

#if UNITY_EDITOR
        System.Type IConfigRowsImportTarget.RowType => typeof(TRow);

        bool IConfigRowsImportTarget.IsSingleRow => false;

        IReadOnlyList<object> IConfigRowsImportTarget.Rows => (_rows ??= new List<TRow>()).ConvertAll(row => (object)row);

        bool IConfigRowsImportTarget.TrySetRows(IReadOnlyList<object> rows)
        {
            if (!ConfigRows.TryCast(rows, out List<TRow> typed))
            {
                return false;
            }

            _rows = typed;
            UnityEditor.EditorUtility.SetDirty(this);
            return true;
        }
#endif
    }
}
