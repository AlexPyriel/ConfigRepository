using System;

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
        Type KeyType { get; }

        /// <summary>Compile-time type of the stored config wrapper (<c>TConfig</c>).</summary>
        Type ConfigType { get; }

        /// <summary>Clears all stored entries. Equivalent to the strongly-typed <c>Clear()</c>.</summary>
        void Clear();

        /// <summary>
        /// Adds or replaces an entry via boxed arguments. The caller is responsible for passing values
        /// assignable to <see cref="KeyType"/> and <see cref="ConfigType"/>; an invalid cast throws
        /// <see cref="InvalidCastException"/>.
        /// </summary>
        /// <param name="key">Repository key (must be assignable to <see cref="KeyType"/>).</param>
        /// <param name="config">Config wrapper (must be assignable to <see cref="ConfigType"/>).</param>
        /// <returns><see langword="true"/> when the write succeeded; otherwise <see langword="false"/>.</returns>
        bool TrySet(object key, object config);

        /// <summary>
        /// Reads the entry stored under a boxed key. Importers use it to keep the values of fields that the source
        /// does not provide.
        /// </summary>
        /// <param name="key">Repository key (must be assignable to <see cref="KeyType"/>); <see langword="null"/> finds nothing.</param>
        /// <param name="config">Stored config wrapper when found; otherwise <see langword="null"/>.</param>
        /// <returns><see langword="true"/> when an entry exists for the key.</returns>
        bool TryGet(object key, out object config);
    }
}
