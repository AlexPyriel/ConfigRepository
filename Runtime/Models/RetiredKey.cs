using System;
using UnityEngine;

namespace GDF.ConfigRepository
{
    /// <summary>
    /// Baked outcome of a key that left a repository: renamed to another key or removed. Importers write it from the
    /// tombstones of a sheet with rename chains already collapsed, so the runtime never walks a chain.
    /// </summary>
    /// <typeparam name="TKey">Type of the repository key.</typeparam>
    [Serializable]
    public sealed class RetiredKey<TKey>
    {
        [SerializeField]
        private bool _removed;

        [SerializeField]
        private TKey _renamedTo;

        /// <summary>Creates an empty outcome; Unity serialization uses it.</summary>
        public RetiredKey()
        {
        }

        private RetiredKey(bool removed, TKey renamedTo)
        {
            _removed = removed;
            _renamedTo = renamedTo;
        }

        /// <summary><see langword="true"/> when the key was removed; <see langword="false"/> when it was renamed.</summary>
        public bool IsRemoved => _removed;

        /// <summary>The key a renamed key became; not meaningful for a removed key.</summary>
        public TKey RenamedTo => _renamedTo;

        /// <summary>Creates the outcome of a renamed key.</summary>
        /// <param name="renamedTo">Final key in the repository.</param>
        /// <returns>The outcome.</returns>
        public static RetiredKey<TKey> Renamed(TKey renamedTo)
        {
            return new RetiredKey<TKey>(false, renamedTo);
        }

        /// <summary>Creates the outcome of a removed key.</summary>
        /// <returns>The outcome.</returns>
        public static RetiredKey<TKey> Removed()
        {
            return new RetiredKey<TKey>(true, default);
        }
    }
}
