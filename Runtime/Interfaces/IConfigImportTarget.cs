using System;
using System.Collections.Generic;

namespace GDF.ConfigRepository
{
    /// <summary>
    /// Non-generic bridge for editor-time import pipelines that need to write into a strongly-typed
    /// <see cref="ConfigRepository{TKey, TConfig}"/> without knowing its generic parameters at compile time.
    /// Importers depend on this interface instead of reflecting on the base type's generic arguments.
    /// </summary>
    public interface IConfigImportTarget
    {
        /// <summary>Compile-time type of the repository key (<c>TKey</c>).</summary>
        public Type KeyType { get; }

        /// <summary>Compile-time type of the stored config wrapper (<c>TConfig</c>).</summary>
        public Type ConfigType { get; }

        /// <summary>Clears all stored entries. Equivalent to the strongly-typed <c>Clear()</c>.</summary>
        public void Clear();

        /// <summary>
        /// Adds or replaces an entry via boxed arguments. The caller is responsible for passing values
        /// assignable to <see cref="KeyType"/> and <see cref="ConfigType"/>; an invalid cast throws
        /// <see cref="InvalidCastException"/>.
        /// </summary>
        /// <param name="key">Repository key (must be assignable to <see cref="KeyType"/>).</param>
        /// <param name="config">Config wrapper (must be assignable to <see cref="ConfigType"/>).</param>
        /// <returns><see langword="true"/> when the write succeeded; otherwise <see langword="false"/>.</returns>
        public bool TrySet(object key, object config);

        /// <summary>
        /// Reads the entry stored under a boxed key. Importers use it to keep the values of fields that the source
        /// does not provide.
        /// </summary>
        /// <param name="key">Repository key (must be assignable to <see cref="KeyType"/>); <see langword="null"/> finds nothing.</param>
        /// <param name="config">Stored config wrapper when found; otherwise <see langword="null"/>.</param>
        /// <returns><see langword="true"/> when an entry exists for the key.</returns>
        public bool TryGet(object key, out object config);

        /// <summary>
        /// Keys stored now, boxed. Importers compare them with the new rows to find the keys an import would drop.
        /// </summary>
        public IEnumerable<object> Keys { get; }

        /// <summary>
        /// Renamed and removed keys stored now, boxed: the value is the final key of a renamed key and
        /// <see langword="null"/> for a removed one. Importers compare them with the tombstones to skip unchanged writes.
        /// </summary>
        public IEnumerable<KeyValuePair<object, object>> RetiredKeys { get; }

        /// <summary>Forgets every renamed and removed key, before an importer writes the tombstones again.</summary>
        public void ClearRetired();

        /// <summary>Records that a key was renamed; the target is the final key, with rename chains collapsed.</summary>
        /// <param name="key">Old key (must be assignable to <see cref="KeyType"/>).</param>
        /// <param name="renamedTo">Final key (must be assignable to <see cref="KeyType"/>).</param>
        /// <returns><see langword="false"/> when either key is missing or of another type; otherwise <see langword="true"/>.</returns>
        public bool TrySetRenamed(object key, object renamedTo);

        /// <summary>Records that a key was removed on purpose.</summary>
        /// <param name="key">Old key (must be assignable to <see cref="KeyType"/>).</param>
        /// <returns><see langword="false"/> when the key is missing or of another type; otherwise <see langword="true"/>.</returns>
        public bool TrySetRemoved(object key);

#if UNITY_EDITOR
        /// <summary>Runs the repository's own checks of an import before anything is written.</summary>
        /// <param name="batch">Everything the run will write.</param>
        /// <param name="issues">Receives the problems; any error stops the import.</param>
        public void ValidateImport(IConfigImportBatch batch, IConfigImportIssues issues);

        /// <summary>Lets the repository store data of its own after the run wrote the configs.</summary>
        /// <param name="batch">Everything the run wrote.</param>
        public void ApplyImport(IConfigImportBatch batch);
#endif
    }
}
