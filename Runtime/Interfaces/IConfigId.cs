namespace GDF.ConfigRepository
{
    /// <summary>
    /// Typed ID of a config catalog, seen without its concrete type. Importers use it to recognize ID fields and keys
    /// and to read their text; games declare IDs through <see cref="ConfigId{TSelf}"/>.
    /// </summary>
    public interface IConfigId
    {
        /// <summary>Raw ID text; an empty string when the ID is not set.</summary>
        public string Value { get; }

        /// <summary><see langword="true"/> when the ID is not set (<see langword="null"/> or empty text).</summary>
        public bool IsEmpty { get; }
    }
}
