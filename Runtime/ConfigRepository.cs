using System;
using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;

namespace GDF.ConfigRepository
{
    /// <summary>
    /// ScriptableObject-backed config repository that keeps repository keys and config identities synchronized. Next
    /// to the configs it keeps the keys that left the repository (renamed or removed), so old saves can still resolve
    /// them through <see cref="Resolve"/>. A key is missing when it is <see langword="null"/> or an empty
    /// <see cref="IConfigId"/>: no method stores or finds it.
    /// </summary>
    /// <typeparam name="TKey">Type of the repository key.</typeparam>
    /// <typeparam name="TConfig">Type of the stored config wrapper.</typeparam>
    public abstract class ConfigRepository<TKey, TConfig> : ScriptableObject, IConfigProvider<TKey, TConfig>, IConfigImportTarget
        where TConfig : Config<TKey>
    {
        [SerializeField, SerializedDictionary("Config Key", "Config")]
        private SerializedDictionary<TKey, TConfig> _configs = new();

        [SerializeField, SerializedDictionary("Retired Key", "Outcome")]
        private SerializedDictionary<TKey, RetiredKey<TKey>> _retired = new();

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
        /// <returns><see langword="true"/> when the key exists; <see langword="false"/> otherwise, including for a missing key.</returns>
        public bool TryGet(TKey key, out TConfig config)
        {
            EnsureConfigs();
            if (IsMissing(key))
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
        /// <returns><see langword="true"/> when the write succeeded; <see langword="false"/> for a missing key or a null config.</returns>
        public bool TrySet(TKey key, TConfig config)
        {
            EnsureConfigs();

            if (IsMissing(key))
            {
                Debug.LogWarning($"[{GetType().Name}]: Attempted to set a config for a null or empty key.");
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
        /// <returns><see langword="true"/> when an entry was removed; otherwise <see langword="false"/>, including for a missing key.</returns>
        public bool TryRemove(TKey key)
        {
            EnsureConfigs();
            if (IsMissing(key) || !_configs.Remove(key))
            {
                return false;
            }

            MarkDirty();
            return true;
        }

        /// <summary>
        /// Clears all stored configs. Renamed and removed keys are kept.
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

        /// <summary>
        /// Tells what happened to a key stored earlier, for example in a player's save. A renamed key resolves to the
        /// key it became, as long as that key is in the repository.
        /// </summary>
        /// <param name="key">Key to resolve.</param>
        /// <param name="current">The key to use now for <see cref="EConfigKeyState.Current"/> and
        /// <see cref="EConfigKeyState.Renamed"/>; otherwise the default value.</param>
        /// <returns>The state of the key.</returns>
        public EConfigKeyState Resolve(TKey key, out TKey current)
        {
            EnsureConfigs();
            current = default;
            if (IsMissing(key))
            {
                return EConfigKeyState.Unknown;
            }

            if (_configs.ContainsKey(key))
            {
                current = key;
                return EConfigKeyState.Current;
            }

            if (!_retired.TryGetValue(key, out RetiredKey<TKey> retired) || retired == null)
            {
                return EConfigKeyState.Unknown;
            }

            if (retired.IsRemoved)
            {
                return EConfigKeyState.Removed;
            }

            if (IsMissing(retired.RenamedTo) || !_configs.ContainsKey(retired.RenamedTo))
            {
                return EConfigKeyState.Unknown;
            }

            current = retired.RenamedTo;
            return EConfigKeyState.Renamed;
        }

#if UNITY_EDITOR
        /// <summary>
        /// Checks an import against rules only the game knows, before anything is written: rows against other sheets,
        /// extra columns of the tombstones. Report problems with their cell addresses; any error stops the import.
        /// </summary>
        /// <param name="batch">Everything the run will write.</param>
        /// <param name="issues">Receives the problems.</param>
        protected virtual void EditorValidateImport(IConfigImportBatch batch, IConfigImportIssues issues)
        {
        }

        /// <summary>
        /// Stores data of the game's own after the configs were written, for example what a player gets for a removed
        /// item, read from extra columns of the tombstones. Called only when the whole import succeeded.
        /// </summary>
        /// <param name="batch">Everything the run wrote.</param>
        protected virtual void EditorApplyImport(IConfigImportBatch batch)
        {
        }
#endif

        private static bool IsMissing(TKey key)
        {
            return key == null || (key is IConfigId id && id.IsEmpty);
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
            _retired ??= new SerializedDictionary<TKey, RetiredKey<TKey>>();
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

        IEnumerable<object> IConfigImportTarget.Keys
        {
            get
            {
                EnsureConfigs();
                foreach (TKey key in _configs.Keys)
                {
                    yield return key;
                }
            }
        }

        IEnumerable<KeyValuePair<object, object>> IConfigImportTarget.RetiredKeys
        {
            get
            {
                EnsureConfigs();
                foreach (KeyValuePair<TKey, RetiredKey<TKey>> pair in _retired)
                {
                    yield return new KeyValuePair<object, object>(pair.Key, pair.Value == null || pair.Value.IsRemoved ? null : pair.Value.RenamedTo);
                }
            }
        }

        void IConfigImportTarget.ClearRetired()
        {
            EnsureConfigs();
            if (_retired.Count == 0)
            {
                return;
            }

            _retired.Clear();
            MarkDirty();
        }

        bool IConfigImportTarget.TrySetRenamed(object key, object renamedTo)
        {
            EnsureConfigs();
            if (key is not TKey typed || IsMissing(typed) || renamedTo is not TKey target || IsMissing(target))
            {
                return false;
            }

            _retired[typed] = RetiredKey<TKey>.Renamed(target);
            MarkDirty();
            return true;
        }

        bool IConfigImportTarget.TrySetRemoved(object key)
        {
            EnsureConfigs();
            if (key is not TKey typed || IsMissing(typed))
            {
                return false;
            }

            _retired[typed] = RetiredKey<TKey>.Removed();
            MarkDirty();
            return true;
        }

#if UNITY_EDITOR
        void IConfigImportTarget.ValidateImport(IConfigImportBatch batch, IConfigImportIssues issues)
        {
            EditorValidateImport(batch, issues);
        }

        void IConfigImportTarget.ApplyImport(IConfigImportBatch batch)
        {
            EditorApplyImport(batch);
        }
#endif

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
