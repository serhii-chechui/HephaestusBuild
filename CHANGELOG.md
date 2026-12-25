# Changelog

All notable changes to this project will be documented in this file. The format is based on [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/) and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.0.1] - 2026-12-25

### Changed

- Relicensed from `GPL-3.0-or-later` to `MPL-2.0`.

## [1.0.0] - 2026-09-26

### BREAKING CHANGES
- Rewritten from the build scripts of VirusHunt, Spaceglider and Robodancer. The menu moved from
  **Tools → Build** to **Hephaestus → Build**; namespace `Hephaestus.Builds` → `WTFGames.Hephaestus.BuildSystem.Editor`.
- Assembly `com.wtfgames.hephaestus.builds.editor` → `com.wtfgames.hephaestus.build.editor` (the asmdef GUID is kept).
- Requires Unity 6000.0+. The dependency on `com.wtfgames.hephaestus.core` is removed.
- Development/production variants no longer overwrite the project's scripting define symbols.

### feat
- iOS, iOS (Append), Android, macOS and Windows builds into `Build/<platform>`, with CI entry points that exit
  with code 1 on failure in batch mode.
- Addressables content build (or clean build) before the player, when the project uses Addressables.
- `HephaestusBuildSettings` asset for per-project values.
- iOS post-processor: app category, `ITSAppUsesNonExemptEncryption`, `NSUserTrackingUsageDescription`, extra
  frameworks in UnityFramework and app icons re-encoded without alpha.
- Android keystore passwords from `ANDROID_KEYSTORE_PASSWORD` / `ANDROID_KEYALIAS_PASSWORD`; `.aab` with the
  native symbol table by default.

### ci
- Publish to `https://upm.wtfgames.com.ua/` on the release `published` event.

### docs
- Licensed under `GPL-3.0-or-later` (was MIT).
