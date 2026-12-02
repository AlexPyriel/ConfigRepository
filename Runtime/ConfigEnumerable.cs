using System.Collections;
using System.Collections.Generic;

namespace GDF.ConfigRepository
{
    /// <summary>
    /// Read-only view of the key/config pairs of a repository. A <c>foreach</c> over it allocates nothing: it uses the
    /// dictionary's struct enumerator. Pairs come in dictionary order, which after the asset loads is the order of its
    /// serialized list; an import writes that list in sheet order. LINQ works through <see cref="IEnumerable{T}"/>
    /// and allocates like any boxed enumerator.
    /// </summary>
    /// <typeparam name="TKey">Type of the repository key.</typeparam>
    /// <typeparam name="TConfig">Type of the stored config wrapper.</typeparam>
    public readonly struct ConfigEnumerable<TKey, TConfig> : IEnumerable<KeyValuePair<TKey, TConfig>>
        where TConfig : Config<TKey>
    {
        private readonly Dictionary<TKey, TConfig> _configs;

        internal ConfigEnumerable(Dictionary<TKey, TConfig> configs)
        {
            _configs = configs;
        }

        /// <summary>Number of pairs; 0 for a default view.</summary>
        public int Count => _configs?.Count ?? 0;

        /// <summary>Returns the dictionary's struct enumerator, so <c>foreach</c> does not allocate.</summary>
        /// <returns>The enumerator of the pairs.</returns>
        public Dictionary<TKey, TConfig>.Enumerator GetEnumerator()
        {
            return (_configs ?? EmptyConfigs.Instance).GetEnumerator();
        }

        IEnumerator<KeyValuePair<TKey, TConfig>> IEnumerable<KeyValuePair<TKey, TConfig>>.GetEnumerator()
        {
            return GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        private static class EmptyConfigs
        {
            public static readonly Dictionary<TKey, TConfig> Instance = new();
        }
    }
}
