# Changelog

## 1.0.3

### Build & infrastructure
- Converted the project to SDK-style with multi-targeting `net462` and `net8.0-windows`.
- Replaced `packages.config` with `PackageReference` and upgraded `Saraff.Twain` to `1.0.35`.
- Added a solution file, `.gitignore`, deterministic builds and SourceLink.
- Added a unit test project (`tests/Saraff.Twain.Extensions.Tests`).
- Added a GitHub Actions workflow for restore/build/test/pack.

### Fixed
- `XDsm` now unsubscribes from `Twain32` events in `Dispose` and is idempotent.
- `XDs.Twain32` no longer opens or switches data sources as a side effect; use the new explicit `Open`/`Close` methods.
- `XDs.Open` validates the result of `OpenDataSource` and throws an informative exception.
- Robust capability value conversion: null-safe, culture-invariant, supports enums from strings and underlying values.
- Added `ArgumentNullException` guards to factories, transfer methods and fluent `Set` extensions.
- `IsCurrent`/`IsDefault` use `EqualityComparer<T>` and no longer fail on `null` values.

### Changed
- `XCapability<T>.Id` is deprecated in favor of `CapabilityId` (the old member remains as `[Obsolete]`).
- Default TWAIN language/country changed from `RUSSIAN`/`BELARUS` to `ENGLISH_USA`/`USA`. Pass explicit values to preserve the old behavior.
