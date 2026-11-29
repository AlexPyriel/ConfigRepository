using System.Collections.Generic;

namespace GDF.ConfigRepository
{
    /// <summary>
    /// Combined read/write config repository contract.
    /// </summary>
    /// <typeparam name="TKey">Type of the repository key.</typeparam>
    /// <typeparam name="TConfig">Type of the stored config wrapper.</typeparam>
    public interface IConfigProvider<TKey, TConfig> : IConfigReader<TKey, TConfig>, IConfigWriter<TKey, TConfig>
        where TConfig : Config<TKey>
    {
        /// <summary>
        /// Gets the total number of stored entries.
        /// </summary>
        int Count { get; }

        /// <summary>
        /// Enumerates stored key/config pairs as a read-only sequence.
        /// </summary>
        IEnumerable<KeyValuePair<TKey, TConfig>> Enumerate();
    }
}
