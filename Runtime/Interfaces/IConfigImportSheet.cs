#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

namespace GDF.ConfigRepository
{
    /// <summary>
    /// One sheet of an import as a repository check sees it: the raw rows with their cell addresses, the entries that
    /// will be written and the keys that will disappear. Editor only.
    /// </summary>
    public interface IConfigImportSheet
    {
        /// <summary>Label of the sheet, for example <c>Items / items</c> (importer and tab).</summary>
        public string Label { get; }

        /// <summary>Repository the sheet fills.</summary>
        public ScriptableObject Repository { get; }

        /// <summary>Raw rows as read from the source, header first.</summary>
        public IReadOnlyList<IReadOnlyList<string>> Rows { get; }

        /// <summary>Key and config of every row that will be written, in sheet order.</summary>
        public IReadOnlyList<KeyValuePair<object, object>> Entries { get; }

        /// <summary>Keys in the repository now that the sheet no longer has.</summary>
        public IReadOnlyCollection<object> RemovedKeys { get; }

        /// <summary>Address of the cell of a column in the row of a key, for example <c>Items / items!C12</c>.</summary>
        /// <param name="key">Key of the row.</param>
        /// <param name="column">Header of the column, compared the way the importer matches headers.</param>
        /// <returns>The cell address; the row address when the column is unknown; the label when the key is unknown.</returns>
        public string AddressOf(object key, string column);
    }
}
#endif
