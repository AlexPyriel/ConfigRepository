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
    /// <see cref="IConfigId"/>: no method stores or finds it. The game reads it through
    /// <see cref="IConfigCatalog{TKey, TConfig}"/>; writing exists in the editor only, through
    /// <c>IConfigWriter&lt;TKey, TConfig&gt;</c> and the importer bridge.
    /// </summary>
    /// <typeparam name="TKey">Type of the repository key.</typeparam>
    /// <typeparam name="TConfig">Type of the stored config wrapper.</typeparam>
    public abstract class ConfigRepository<TKey, TConfig> : ScriptableObject, IConfigCatalog<TKey, TConfig>
#if UNITY_EDITOR
        , IConfigWriter<TKey, TConfig>, IConfigImportTarget
#endif
        where TConfig : Config<TKey>
    {
        [SerializeField, SerializedDictionary("Config Key", "Config")]
        private SerializedDictionary<TKey, TConfig> _configs = new();

        [SerializeField, SerializedDictionary("Retired Key", "Outcome")]
        private SerializedDictionary<TKey, RetiredKey<TKey>> _retired = new();

        /// <inheritdoc />
        public int Count
        {
            get
            {
                EnsureConfigs();
                return _configs.Count;
            }
        }

        /// <inheritdoc />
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

        /// <inheritdoc />
        public bool Contains(TKey key)
        {
            EnsureConfigs();
            return !IsMissing(key) && _configs.ContainsKey(key);
        }

        /// <inheritdoc />
        public ConfigEnumerable<TKey, TConfig> Enumerate()
        {
            EnsureConfigs();
            return new ConfigEnumerable<TKey, TConfig>(_configs);
        }

        /// <inheritdoc />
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

#if UNITY_EDITOR
        bool IConfigWriter<TKey, TConfig>.TrySet(TKey key, TConfig config)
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

        bool IConfigWriter<TKey, TConfig>.TryRemove(TKey key)
        {
            EnsureConfigs();
            if (IsMissing(key) || !_configs.Remove(key))
            {
                return false;
            }

            MarkDirty();
            return true;
        }

        void IConfigWriter<TKey, TConfig>.Clear()
        {
            ClearConfigs();
        }

        Type IConfigImportTarget.KeyType => typeof(TKey);

        Type IConfigImportTarget.ConfigType => typeof(TConfig);

        void IConfigImportTarget.Clear()
        {
            ClearConfigs();
        }

        bool IConfigImportTarget.TrySet(object key, object config)
        {
            return ((IConfigWriter<TKey, TConfig>)this).TrySet((TKey)key, (TConfig)config);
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

        private void ClearConfigs()
        {
            EnsureConfigs();
            if (_configs.Count == 0)
            {
                return;
            }

            _configs.Clear();
            MarkDirty();
        }

        private void MarkDirty()
        {
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }
}
