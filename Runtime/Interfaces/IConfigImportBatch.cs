#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEngine;

namespace GDF.ConfigRepository
{
    /// <summary>
    /// Everything one import run will write, as repository checks see it before the write and after it. Lets a
    /// repository check its rows against other sheets (a shop price against the economy) and read the extra columns
    /// of the tombstones. Editor only.
    /// </summary>
    public interface IConfigImportBatch
    {
        /// <summary>Sheets of the run that passed every check of the importer.</summary>
        public IReadOnlyList<IConfigImportSheet> Sheets { get; }

        /// <summary>Rows of every <c>_tombstones</c> tab of the run.</summary>
        public IReadOnlyList<IConfigImportTombstone> Tombstones { get; }

        /// <summary>Finds the sheet that fills a repository.</summary>
        /// <param name="repository">Repository asset.</param>
        /// <param name="sheet">The sheet when the repository is filled in this run.</param>
        /// <returns><see langword="true"/> when the run fills the repository.</returns>
        public bool TryGetSheet(ScriptableObject repository, out IConfigImportSheet sheet);

        /// <summary>
        /// Whether an ID exists after this import: in a repository of its key type filled by the run, or in such a
        /// repository in the project that the run does not fill.
        /// </summary>
        /// <param name="id">Typed ID to look up.</param>
        /// <returns><see langword="true"/> when the ID is a key of its catalog.</returns>
        public bool Contains(IConfigId id);
    }
}
#endif
