# Changelog

## [4.0.0] - 2026-12-03

Breaking release: the runtime keeps only config storage. The game reads through `IConfigCatalog`, writing is
editor-only, import checks and cell attributes move to `com.gdf.config-import` 5.0.0, and sheets without keys get
`ConfigTable<TRow>` and `ConfigSettings<TSettings>`.

### Added

- `IConfigCatalog<TKey, TConfig>`: read-only access for the game — `Count`, `TryGet`, `Contains`, `Enumerate`, `Resolve`.
- `ConfigRepository.Contains(key)`.
- `ConfigEnumerable<TKey, TConfig>`, returned by `Enumerate()`: a `foreach` over it allocates nothing. Pairs come in
  the order of the asset's serialized list, which an import writes in sheet order.
- `ConfigTable<TRow>`: the rows of a sheet without keys, in sheet order.
- `ConfigSettings<TSettings>`: a sheet of exactly one row.
- `IConfigRowsImportTarget` (editor only): the importer bridge for those two.

### Changed (breaking)

- `TrySet`, `TryRemove` and `Clear` leave the public surface of `ConfigRepository` and exist in the editor only,
  through `IConfigWriter<TKey, TConfig>`: `((IConfigWriter<ItemId, ItemConfig>)repository).TrySet(id, config)`.
- `IConfigWriter` and `IConfigImportTarget` are editor only.
- `Enumerate()` returns `ConfigEnumerable<TKey, TConfig>` instead of `IEnumerable<KeyValuePair<TKey, TConfig>>`;
  `foreach` code compiles unchanged.
- `IConfigReader` and `IConfigProvider` are removed; use `IConfigCatalog`.

### Removed (moved to `com.gdf.config-import` 5.0.0)

- `[ValueRange]` and `[OptionalCell]`.
- `IConfigImportBatch`, `IConfigImportSheet`, `IConfigImportTombstone`, `IConfigImportIssues`, the
  `EditorValidateImport` / `EditorApplyImport` overrides, and `IConfigImportTarget.ValidateImport` / `ApplyImport`.
  Install config-import 5.0.0 together with this version: config-import 4.0.0 does not compile against it.

Storage is unchanged (the same `SerializedDictionary` fields): existing repository assets load as they are.

## [3.0.0] - 2026-12-02

Breaking release: typed catalog IDs, renamed and removed keys for old saves, value checks for config fields, and
import checks a repository can add.

### Added

- `ConfigId<TSelf>` and `IConfigId`: typed catalog IDs with equality by text; `null` and empty are the same empty ID.
- `ConfigRepository.Resolve` and `EConfigKeyState`: what a stored key became (current, renamed, removed, unknown).
- `RetiredKey<TKey>`: the baked outcome of a renamed or removed key, kept in the repository.
- `[ValueRange(min, max)]` and `[OptionalCell]` for config fields, read by importers in the editor only.
- Import checks: `EditorValidateImport` and `EditorApplyImport` on `ConfigRepository`, with `IConfigImportBatch`,
  `IConfigImportSheet`, `IConfigImportTombstone` and `IConfigImportIssues` (editor only).

### Changed (breaking)

- `IConfigImportTarget` gains `Keys`, `RetiredKeys`, `ClearRetired`, `TrySetRenamed`, `TrySetRemoved`,
  `ValidateImport` and `ApplyImport`. Code that only calls the interface is unaffected; own implementations must add
  the members.
- An empty typed ID is a missing key, like `null`: `TrySet` rejects it, `TryGet` and `TryRemove` return `false`.
- `Clear` keeps renamed and removed keys; importers clear them with `ClearRetired`.

## [2.0.2] - 2026-11-30

Patch release: the summary of the 2.0.1 changelog section is corrected. No code changes.

### Changed

- The 2.0.1 section of this changelog says "their summaries" instead of "its summary".
- README install examples point to the 2.0.2 tag.

## [2.0.1] - 2026-11-30

Patch release: the 2.0.0 and 1.2.0 changelog sections open with their summaries. No code changes.

### Changed

- The 2.0.0 and 1.2.0 sections of this changelog start with a one-line summary of their release.
- README install examples point to the patch tags.

## [2.0.0] - 2026-11-30

Breaking release: the namespace becomes `GDF.ConfigRepository`; code that uses the package changes one `using`.

### Changed (breaking)

- Namespaces carry the `GDF.` prefix: `ConfigRepository` → `GDF.ConfigRepository`. Replace `using ConfigRepository;`
  with `using GDF.ConfigRepository;`. Assembly names do not change.

## [1.2.0] - 2026-11-29

Minor release: importers can keep the values a source does not provide, and null keys no longer throw.

### Added

- `IConfigImportTarget.TryGet(object, out object)`, so importers can keep values the source does not provide.

### Fixed

- `TryGet`, `TryRemove` and `TrySet` with a null key return `false` instead of throwing.

## [1.1.0] - 2026-11-01

- Added `IConfigImportTarget` non-generic bridge interface so editor-time import pipelines can write into any `ConfigRepository<TKey, TConfig>` without reflecting on its generic arguments.
- `ConfigRepository<TKey, TConfig>` now implements `IConfigImportTarget` via explicit implementation. Existing public API is unchanged; consumers that read through `IConfigReader` / `IConfigWriter` / `IConfigProvider` are not affected.

## [1.0.0] - 2026-05-26

- Initial public release of the package.
- ScriptableObject-backed config repository with key-to-id synchronization.
- Read/write/provider contracts for external data sources.
- Read-only enumeration support through `IConfigProvider<TKey, TConfig>`.
- EditMode tests for repository behavior and enumerable access.
