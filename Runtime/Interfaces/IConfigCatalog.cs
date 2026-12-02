namespace GDF.ConfigRepository
{
    /// <summary>
    /// Read-only access to a config repository: what the game gets. Writing is the importer's and the editor's job, so
    /// no runtime code can change configs behind another system's back.
    /// </summary>
    /// <typeparam name="TKey">Type of the repository key.</typeparam>
    /// <typeparam name="TConfig">Type of the stored config wrapper.</typeparam>
    public interface IConfigCatalog<TKey, TConfig>
        where TConfig : Config<TKey>
    {
        /// <summary>Number of stored configs.</summary>
        public int Count { get; }

        /// <summary>Tries to get the config stored under a key.</summary>
        /// <param name="key">Lookup key; a <see langword="null"/> or empty key finds nothing.</param>
        /// <param name="config">Matched config when the key exists; otherwise <see langword="null"/>.</param>
        /// <returns><see langword="true"/> when the key exists.</returns>
        public bool TryGet(TKey key, out TConfig config);

        /// <summary>Checks whether a config is stored under a key.</summary>
        /// <param name="key">Lookup key; a <see langword="null"/> or empty key finds nothing.</param>
        /// <returns><see langword="true"/> when the key exists.</returns>
        public bool Contains(TKey key);

        /// <summary>
        /// Enumerates the key/config pairs without allocating, in dictionary order: after the asset loads, the order of
        /// its serialized list, which an import writes in sheet order.
        /// </summary>
        /// <returns>A read-only view of the pairs.</returns>
        public ConfigEnumerable<TKey, TConfig> Enumerate();

        /// <summary>
        /// Tells what happened to a key stored earlier, for example in a player's save. A renamed key resolves to the
        /// key it became, as long as that key is in the repository.
        /// </summary>
        /// <param name="key">Key to resolve.</param>
        /// <param name="current">The key to use now for <see cref="EConfigKeyState.Current"/> and
        /// <see cref="EConfigKeyState.Renamed"/>; otherwise the default value.</param>
        /// <returns>The state of the key.</returns>
        public EConfigKeyState Resolve(TKey key, out TKey current);
    }
}
