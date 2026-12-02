# GDF Config Repository

ScriptableObject-backed config repository for Unity projects that need a strict `key -> config.Id` invariant.

Package name: `com.gdf.config-repository`  
Assembly name: `GDF.ConfigRepository`

## Features

- Public config model: `Config<TKey>`.
- Central storage layer: `ConfigRepository<TKey, TConfig>`.
- Read access contract: `IConfigReader<TKey, TConfig>`.
- Write access contract: `IConfigWriter<TKey, TConfig>`.
- Combined read/write contract: `IConfigProvider<TKey, TConfig>`, including read-only enumeration helpers for tooling.
- Key-to-identity synchronization through repository writes and validation.
- Editor-time import bridge: `IConfigImportTarget` lets external importers (e.g. `com.gdf.config-import`) read and write any repository without knowing its generic parameters at compile time.
- Typed catalog IDs: `ConfigId<TSelf>`. A key or a field of type `ItemId` cannot take a `RecipeId`; `null` and an
  empty ID are the same empty ID in every comparison.
- Renamed and removed keys: the repository keeps them next to the configs, and `Resolve` tells a save loader what a
  stored key became.
- A null key or an empty typed ID is a missing entry: `TryGet`, `TryRemove` and `TrySet` return `false` instead of
  throwing.
- Import support for `com.gdf.config-import`: `[ValueRange]` and `[OptionalCell]` on config fields, and
  `EditorValidateImport` / `EditorApplyImport` overrides for checks only the game knows.

## Requirements

- Unity `6000.0+`
- `AYellowpaper.SerializedCollections` (Serialized Dictionary by ayellowpaper). It is not a UPM dependency of this
  package: add it to the project yourself, as an asset or as a git package, but only once.

## Installation (UPM via Git)

Add this dependency to `Packages/manifest.json`:

```json
"com.gdf.config-repository": "https://github.com/AlexPyriel/ConfigRepository.git#v3.0.0"
```

For development tracking (not recommended for production), use `#main` instead of a tag.

You can also install it from Unity Package Manager:

- `Window -> Package Manager -> + -> Add package from git URL...`
- `https://github.com/AlexPyriel/ConfigRepository.git#v3.0.0`

## Usage

Store configs in a repository and resolve them by the same key that is mirrored into the config `Id`.

```csharp
if (_repository.TryGet(SceneType.Game, out SceneConfig config))
{
    var reference = config.SceneReference;
}
```

For editor tooling or batch-processing scenarios that need read-only enumeration without exposing mutable storage details, use `IConfigProvider<TKey, TConfig>` and iterate entries explicitly:

```csharp
foreach (var pair in _repository.Enumerate())
{
    Debug.Log($"{pair.Key} => {pair.Value.Id}");
}
```

## Typed IDs

Declare one sealed class per catalog; the base class carries equality, hashing and the serialized text:

```csharp
public sealed class ItemId : ConfigId<ItemId>
{
    public ItemId(string value) : base(value) { }
}

public sealed class ItemConfig : Config<ItemId>
{
    [SerializeField] private ItemId _upgradesTo;
}

public sealed class ItemRepository : ConfigRepository<ItemId, ItemConfig> { }
```

Unity assets and `JsonUtility` saves store an ID as `{"_value":"sword"}`. A field loaded by Unity is never `null`: an
unset one is an empty ID. A config created in code and not yet serialized can hold a `null` ID; check it with
`ItemId.IsNullOrEmpty(id)` before reading `Value`.

## Renamed and removed keys

When a save stores keys, resolve them on load:

```csharp
switch (_items.Resolve(savedId, out ItemId current))
{
    case EConfigKeyState.Current:
    case EConfigKeyState.Renamed:
        // use current
        break;
    case EConfigKeyState.Removed:
        // the key was removed on purpose: give the player what the game decided
        break;
    case EConfigKeyState.Unknown:
        // keep the raw ID or drop it, as the game decides
        break;
}
```

Importers write renamed and removed keys through `IConfigImportTarget`; `Clear` keeps them.

## Assembly Definition Notes

`GDF.ConfigRepository` is a dedicated runtime assembly.

The repository API is intended to be referenced directly by host-project assemblies that consume `Config<TKey>` and `ConfigRepository<TKey, TConfig>`.

EditMode tests live under `Tests/EditMode` and use a separate test assembly definition.

## License

MIT. See `LICENSE.md`.
