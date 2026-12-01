namespace GDF.ConfigRepository
{
    /// <summary>
    /// What happened to a key stored earlier, for example in a player's save, as
    /// <see cref="ConfigRepository{TKey, TConfig}.Resolve"/> reports it.
    /// </summary>
    public enum EConfigKeyState
    {
        /// <summary>The key is in the repository and can be used as is.</summary>
        Current = 0,

        /// <summary>The key was renamed; the resolved key is the one in the repository now.</summary>
        Renamed = 1,

        /// <summary>The key was removed on purpose; the game decides what the player gets instead.</summary>
        Removed = 2,

        /// <summary>The key is neither in the repository nor among its renamed or removed keys, or it is empty.</summary>
        Unknown = 3,
    }
}
