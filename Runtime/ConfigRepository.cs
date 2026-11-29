using System;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace GDF.ConfigRepository
{
    /// <summary>
    /// ScriptableObject-backed config repository that keeps repository keys and config identities synchronized.
    /// </summary>
    /// <typeparam name="TKey">Type of the repository key.</typeparam>
    /// <typeparam name="TConfig">Type of the stored config wrapper.</typeparam>
    public abstract class ConfigRepository<TKey, TConfig> : ScriptableObject, IConfigProvider<TKey, TConfig>, IConfigImportTarget
        where TConfig : Config<TKey>
    {
        [SerializeField, SerializedDictionary("Config Key", "Config")]
        private SerializedDictionary<TKey, TConfig> _configs = new();

        /// <summary>
        /// Gets the total number of stored entries.
        /// </summary>
        public int Count
        {
            get
            {
                EnsureConfigs();
                return _configs.Count;
            }
        }

        /// <summary>
        /// Tries to get the config registered for the specified key.
        /// </summary>
        /// <param name="key">Lookup key.</param>
        /// <param name="config">Matched config when the key exists; otherwise <see langword="null"/>.</param>
        /// <returns><see langword="true"/> when the key exists; <see langword="false"/> otherwise, including for a null key.</returns>
        public bool TryGet(TKey key, out TConfig config)
        {
            EnsureConfigs();
            if (key == null)
            {
                config = null;
                return false;
            }

            return _configs.TryGetValue(key, out config);
        }

        /// <summary>
        /// Enumerates stored key/config pairs as a read-only sequence.
        /// </summary>
        public IEnumerable<KeyValuePair<TKey, TConfig>> Enumerate()
        {
            EnsureConfigs();
            return _configs;
        }

        /// <summary>
        /// Adds or replaces a config for the specified key and synchronizes the hidden config identity.
        /// </summary>
        /// <param name="key">Repository key.</param>
        /// <param name="config">Config wrapper instance to store.</param>
        /// <returns><see langword="true"/> when the write succeeded; <see langword="false"/> for a null key or config.</returns>
        public bool TrySet(TKey key, TConfig config)
        {
            EnsureConfigs();

            if (key == null)
            {
                Debug.LogWarning($"[{GetType().Name}]: Attempted to set a config for a null key.");
                return false;
            }

            if (config == null)
            {
                Debug.LogWarning($"[{GetType().Name}]: Attempted to set a null config for key '{key}'.");
                return false;
            }

            _configs[key] = config;
            config.SetId(key);
            MarkDirty();
            return true;
        }

        /// <summary>
        /// Removes a config for the specified key.
        /// </summary>
        /// <param name="key">Repository key.</param>
        /// <returns><see langword="true"/> when an entry was removed; otherwise <see langword="false"/>, including for a null key.</returns>
        public bool TryRemove(TKey key)
        {
            EnsureConfigs();
            if (key == null || !_configs.Remove(key))
            {
                return false;
            }

            MarkDirty();
            return true;
        }

        /// <summary>
        /// Clears all stored configs.
        /// </summary>
        public void Clear()
        {
            EnsureConfigs();
            if (_configs.Count == 0)
            {
                return;
            }

            _configs.Clear();
            MarkDirty();
        }

        private void OnEnable()
        {
            EnsureConfigs();
        }

        private void OnValidate()
        {
            EnsureConfigs();

            foreach (KeyValuePair<TKey, TConfig> pair in _configs)
            {
                pair.Value?.SetId(pair.Key);
            }
        }

        private void EnsureConfigs()
        {
            _configs ??= new SerializedDictionary<TKey, TConfig>();
        }

        private void MarkDirty()
        {
#if UNITY_EDITOR
            UnityEditor.EditorUtility.SetDirty(this);
#endif
        }

        Type IConfigImportTarget.KeyType => typeof(TKey);

        Type IConfigImportTarget.ConfigType => typeof(TConfig);

        bool IConfigImportTarget.TrySet(object key, object config)
        {
            return TrySet((TKey)key, (TConfig)config);
        }

        bool IConfigImportTarget.TryGet(object key, out object config)
        {
            if (key is TKey typed && TryGet(typed, out TConfig stored))
            {
                config = stored;
                return true;
            }

            config = null;
            return false;
        }
    }
}
