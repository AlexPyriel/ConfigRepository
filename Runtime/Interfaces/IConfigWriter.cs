#if UNITY_EDITOR
namespace GDF.ConfigRepository
{
    /// <summary>
    /// Writable access to a config repository, for editor tools and tests. Editor only: a player build cannot change
    /// configs. The repository implements it explicitly, so code writes through a cast:
    /// <c>((IConfigWriter&lt;ItemId, ItemConfig&gt;)repository).TrySet(id, config)</c>.
    /// </summary>
    /// <typeparam name="TKey">Type of the repository key.</typeparam>
    /// <typeparam name="TConfig">Type of the stored config wrapper.</typeparam>
    public interface IConfigWriter<in TKey, in TConfig>
        where TConfig : Config<TKey>
    {
        /// <summary>Adds or replaces the config of a key and writes the key into the config's identity.</summary>
        /// <param name="key">Repository key.</param>
        /// <param name="config">Config wrapper instance to store.</param>
        /// <returns><see langword="true"/> when the write succeeded; <see langword="false"/> for a missing key or a
        /// <see langword="null"/> config.</returns>
        public bool TrySet(TKey key, TConfig config);

        /// <summary>Removes the config of a key.</summary>
        /// <param name="key">Repository key.</param>
        /// <returns><see langword="true"/> when an entry was removed; otherwise <see langword="false"/>, including for
        /// a missing key.</returns>
        public bool TryRemove(TKey key);

        /// <summary>Removes every config. Renamed and removed keys are kept.</summary>
        public void Clear();
    }
}
#endif
