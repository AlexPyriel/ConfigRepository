# GDF Config Repository

ScriptableObject-backed config repository for Unity projects that need a strict `key -> config.Id` invariant.

Package name: `com.gdf.config-repository`  
Assembly name: `GDF.ConfigRepository`

## Features

- Public config model: `Config<TKey>`.
- Central storage layer: `ConfigRepository<TKey, TConfig>`, a ScriptableObject on a `SerializedDictionary`.
- Read access for the game: `IConfigCatalog<TKey, TConfig>` — `Count`, `TryGet`, `Contains`, `Enumerate`, `Resolve`.
- `Enumerate()`: a `foreach` without allocations, in the order of the asset's serialized list, which an import
  writes in sheet order.
- Writing in the editor only: `IConfigWriter<TKey, TConfig>` for editor tools and tests; a player build cannot change
  configs.
- Key-to-identity synchronization through repository writes and validation.
- Sheets without keys: `ConfigTable<TRow>` (rows in sheet order) and `ConfigSettings<TSettings>` (exactly one row).
- Editor-time import bridges: `IConfigImportTarget` and `IConfigRowsImportTarget` let importers (e.g.
  `com.gdf.config-import`) write any repository, table or settings asset without knowing its generic parameters.
- Typed catalog IDs: `ConfigId<TSelf>`. A key or a field of type `ItemId` cannot take a `RecipeId`; `null` and an
  empty ID are the same empty ID in every comparison.
- Renamed and removed keys: the repository keeps them next to the configs, and `Resolve` tells a save loader what a
  stored key became.
- A null key or an empty typed ID is a missing entry: reads and writes return `false` instead of throwing.

Import checks and cell attributes (`[ValueRange]`, `[OptionalCell]`) live in `com.gdf.config-import`.

## Requirements

- Unity `6000.0+`
- `AYellowpaper.SerializedCollections` (Serialized Dictionary by ayellowpaper). It is not a UPM dependency of this
  package: add it to the project yourself, as an asset or as a git package, but only once.

## Installation (UPM via Git)

Add this dependency to `Packages/manifest.json`:

```json
"com.gdf.config-repository": "https://github.com/AlexPyriel/ConfigRepository.git#v4.0.0"
```

For development tracking (not recommended for production), use `#main` instead of a tag.

You can also install it from Unity Package Manager:

- `Window -> Package Manager -> + -> Add package from git URL...`
- `https://github.com/AlexPyriel/ConfigRepository.git#v4.0.0`

## Usage

The game reads a repository through `IConfigCatalog`, by the same key that is mirrored into the config `Id`:

```csharp
IConfigCatalog<ItemId, ItemConfig> items = _itemRepository;
if (items.TryGet(id, out ItemConfig config))
{
    int price = config.Price;
}

foreach (KeyValuePair<ItemId, ItemConfig> pair in items.Enumerate())
{
    // sheet order, no allocations
}
```

Writing exists in the editor only, for editor tools and tests:

```csharp
((IConfigWriter<ItemId, ItemConfig>)_itemRepository).TrySet(id, new ItemConfig());
```

## Sheets without keys

A sheet whose rows are looked up by an ID is a `ConfigRepository`. A sheet without keys is a table of rows in sheet
order, or settings of exactly one row:

```csharp
[Serializable] public sealed class WeatherPresetRow { public float Fog; public int Wind; }
public sealed class WeatherPresets : ConfigTable<WeatherPresetRow> { }    // Count, [i], Rows

[Serializable] public sealed class RaidSettingsRow { public float Duration; }
public sealed class RaidSettings : ConfigSettings<RaidSettingsRow> { }    // Value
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

Importers write them through the editor-only `IConfigImportTarget`; `Clear` keeps them.

## Assembly Definition Notes

`GDF.ConfigRepository` is a dedicated runtime assembly.

The repository API is intended to be referenced directly by host-project assemblies that consume `Config<TKey>` and `ConfigRepository<TKey, TConfig>`.

EditMode tests live under `Tests/EditMode` and use a separate test assembly definition.

## License

MIT. See `LICENSE.md`.
