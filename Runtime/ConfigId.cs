using System;
using UnityEngine;

namespace GDF.ConfigRepository
{
    /// <summary>
    /// Base of a typed catalog ID, so an item ID cannot be passed where a recipe ID is expected. A game declares one
    /// sealed class per catalog: <c>public sealed class ItemId : ConfigId&lt;ItemId&gt; { public ItemId(string value) : base(value) { } }</c>.
    /// The ID stores its text in one serialized field, so Unity assets and <c>JsonUtility</c> saves keep it as
    /// <c>{"_value":"sword"}</c>. A <see langword="null"/> reference, <see langword="null"/> text and empty text are
    /// the same empty ID in every comparison.
    /// </summary>
    /// <typeparam name="TSelf">The derived ID type itself.</typeparam>
    [Serializable]
    public abstract class ConfigId<TSelf> : IConfigId, IEquatable<TSelf>
        where TSelf : ConfigId<TSelf>
    {
        [SerializeField]
        private string _value;

        /// <summary>Creates an ID from its text.</summary>
        /// <param name="value">ID text; <see langword="null"/> or empty makes an empty ID.</param>
        protected ConfigId(string value)
        {
            _value = value;
        }

        /// <inheritdoc />
        public string Value => _value ?? string.Empty;

        /// <inheritdoc />
        public bool IsEmpty => string.IsNullOrEmpty(_value);

        /// <summary>
        /// Checks an ID that may be a <see langword="null"/> reference, for example a field of a config created in
        /// code and never serialized by Unity.
        /// </summary>
        /// <param name="id">ID to check.</param>
        /// <returns><see langword="true"/> when the ID is <see langword="null"/> or empty.</returns>
        public static bool IsNullOrEmpty(TSelf id)
        {
            return id is null || id.IsEmpty;
        }

        /// <summary>Compares two IDs by text; <see langword="null"/> and empty IDs are equal.</summary>
        /// <param name="left">First ID.</param>
        /// <param name="right">Second ID.</param>
        /// <returns><see langword="true"/> when both IDs have the same text.</returns>
        public static bool operator ==(ConfigId<TSelf> left, ConfigId<TSelf> right)
        {
            return string.Equals(TextOf(left), TextOf(right), StringComparison.Ordinal);
        }

        /// <summary>Compares two IDs by text; <see langword="null"/> and empty IDs are equal.</summary>
        /// <param name="left">First ID.</param>
        /// <param name="right">Second ID.</param>
        /// <returns><see langword="true"/> when the IDs have different text.</returns>
        public static bool operator !=(ConfigId<TSelf> left, ConfigId<TSelf> right)
        {
            return !(left == right);
        }

        /// <inheritdoc />
        public bool Equals(TSelf other)
        {
            return string.Equals(Value, TextOf(other), StringComparison.Ordinal);
        }

        /// <inheritdoc />
        public override bool Equals(object obj)
        {
            return obj is TSelf other && Equals(other);
        }

        /// <inheritdoc />
        public override int GetHashCode()
        {
            return StringComparer.Ordinal.GetHashCode(Value);
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return Value;
        }

        private static string TextOf(ConfigId<TSelf> id)
        {
            return id is null ? string.Empty : id.Value;
        }
    }
}
