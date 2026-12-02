#if UNITY_EDITOR
using System;
using System.Collections.Generic;

namespace GDF.ConfigRepository
{
    /// <summary>
    /// Non-generic bridge for importers that fill a sheet without keys: a <see cref="ConfigTable{TRow}"/> (rows in
    /// sheet order) or a <see cref="ConfigSettings{TSettings}"/> (exactly one row). Editor only.
    /// </summary>
    public interface IConfigRowsImportTarget
    {
        /// <summary>Type of one row (<c>TRow</c> or <c>TSettings</c>).</summary>
        public Type RowType { get; }

        /// <summary><see langword="true"/> when the target takes exactly one row.</summary>
        public bool IsSingleRow { get; }

        /// <summary>Rows stored now, in order, boxed. Importers compare them with the new rows to skip unchanged writes.</summary>
        public IReadOnlyList<object> Rows { get; }

        /// <summary>Replaces every row.</summary>
        /// <param name="rows">New rows in sheet order; each must be a non-null <see cref="RowType"/>.</param>
        /// <returns><see langword="false"/> and nothing written when a row is <see langword="null"/> or of another
        /// type, or when a single-row target gets a count other than one; otherwise <see langword="true"/>.</returns>
        public bool TrySetRows(IReadOnlyList<object> rows);
    }
}
#endif
