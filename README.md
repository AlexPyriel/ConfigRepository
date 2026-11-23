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
- A null key is a missing entry: `TryGet`, `TryRemove` and `TrySet` return `false` instead of throwing.

## Requirements

- Unity `6000.0+`
- `AYellowpaper.SerializedCollections` (Serialized Dictionary by ayellowpaper). It is not a UPM dependency of this
  package: add it to the project yourself, as an asset or as a git package, but only once.

## Installation (UPM via Git)

Add this dependency to `Packages/manifest.json`:

```json
"com.gdf.config-repository": "https://github.com/AlexPyriel/ConfigRepository.git#v1.2.0"
```

For development tracking (not recommended for production), use `#main` instead of a tag.

You can also install it from Unity Package Manager:

- `Window -> Package Manager -> + -> Add package from git URL...`
- `https://github.com/AlexPyriel/ConfigRepository.git#v1.2.0`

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

## Assembly Definition Notes

`GDF.ConfigRepository` is a dedicated runtime assembly.

The repository API is intended to be referenced directly by host-project assemblies that consume `Config<TKey>` and `ConfigRepository<TKey, TConfig>`.

EditMode tests live under `Tests/EditMode` and use a separate test assembly definition.

## License

MIT. See `LICENSE.md`.
