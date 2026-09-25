# Hephaestus Build

Hephaestus Build is a part of the **Hephaestus Core** framework. It builds the player for iOS, Android, macOS and
Windows the same way in every project, from the editor menu or from CI, so there is no need to copy a
`BuildScript.cs` from the last game and remember what it did.

## Features

- **One menu, four platforms**: iOS, Android, macOS and Windows, each into `Build/<platform>` in the project root.
- **CI-friendly**: parameterless entry points for `-executeMethod`; any failure exits with code 1 in batch mode.
- **Addressables**: content is built (or clean-built) for the target platform before the player. The step is
  skipped in projects without `com.unity.addressables`, and when Addressables already build with the player.
- **Clean iOS builds by default**: the Xcode folder is wiped first, because incremental builds into a reused Xcode
  project have broken framework linking. **iOS (Append)** keeps the old project when speed matters.
- **App Store-ready Xcode project**: app category, `ITSAppUsesNonExemptEncryption`, an optional
  `NSUserTrackingUsageDescription`, extra system frameworks for native plugins, and app icons re-encoded without
  alpha (App Store Connect rejects icons with an alpha channel).
- **Android signing without secrets in the repo**: keystore passwords come from environment variables.
  Builds an `.aab` with the native symbol table for Google Play by default.

## Requirements

- Unity **6000.0+**
- The build support module of each target platform (Unity Hub → Installs → Add modules)
- Optional: Addressables **1.19+**

## Installation

Add the WTFGames scoped registry and the package to `Packages/manifest.json`:

```json
{
  "scopedRegistries": [
    {
      "name": "WTFGames",
      "url": "https://upm.wtfgames.com.ua/",
      "scopes": ["com.wtfgames"]
    }
  ],
  "dependencies": {
    "com.wtfgames.hephaestus.build": "1.0.0"
  }
}
```

## Usage

Everything is in the **Hephaestus → Build** menu:

| Menu item    | Output                                         |
|--------------|------------------------------------------------|
| iOS          | `Build/iOS` (Xcode project, folder cleaned)    |
| iOS (Append) | `Build/iOS` (appends into the Xcode project)   |
| Android      | `Build/Android/<productname>.aab` (or `.apk`)  |
| macOS        | `Build/macOS/<ProductName>.app`                |
| Windows      | `Build/Windows/<ProductName>.exe` (64-bit)     |
| Settings     | Selects the settings asset, creating it if needed |

The scenes are the enabled ones in Build Profiles. The platform must be the active build target: if it is not, the
menu offers to switch, and the build is started again once scripts have recompiled.

### Settings

**Hephaestus → Build → Settings** creates `Assets/Hephaestus/Config/Build/HephaestusBuildSettings.asset` (it can be moved
anywhere; the first asset of this type in the project is used). Without the asset the defaults apply.

| Setting                          | Default       | Notes |
|----------------------------------|---------------|-------|
| Output Directory                 | `Build`       | Relative to the project root |
| Clean Output                     | on            | Deletes `Build/<platform>` before building |
| Addressables                     | Build         | Skip / Build / Clean Build |
| App Category                     | Games         | iOS `APP_CATEGORY_TYPE`, e.g. Arcade Games, Music Games |
| Uses Non Exempt Encryption       | off           | Added to Info.plist only if the key is missing |
| User Tracking Usage Description  | empty         | Empty: not added. Needed for the ATT prompt |
| Frameworks                       | none          | Linked into UnityFramework, e.g. `AVFoundation` |
| Flatten App Icons                | on            | Transparent pixels are composited over Icon Background Color |
| Build App Bundle                 | on            | `.aab` for Google Play; off builds an `.apk` |
| Debug Symbols                    | Symbol Table  | Native symbols for Google Play crash reports |

### Android signing

Set a custom keystore in Player Settings → Publishing Settings, then provide the passwords in the environment:

```bash
export ANDROID_KEYSTORE_PASSWORD=...
export ANDROID_KEYALIAS_PASSWORD=...
```

Without the variables, passwords entered in Player Settings during the editor session are used. A build without a
custom keystore is signed with the debug keystore, which Google Play does not accept.

### CI

```bash
Unity -batchmode -quit -projectPath . -buildTarget iOS \
  -executeMethod WTFGames.Hephaestus.BuildSystem.Editor.BuildScript.BuildIOS -logFile -
```

| Method                                   | `-buildTarget`  |
|------------------------------------------|-----------------|
| `BuildScript.BuildIOS` / `BuildIOSAppend` | `iOS`           |
| `BuildScript.BuildAndroid`               | `Android`       |
| `BuildScript.BuildMacOS`                 | `OSXUniversal`  |
| `BuildScript.BuildWindows`               | `Win64`         |

`BuildScript.Build(BuildPlatform, bool? cleanOutput)` is available for custom entry points.

## Migrating a project

Delete the project's own `BuildScript.cs` and `iOSPostBuildProcessor.cs`, create the settings asset and copy the
project-specific values into it (app category, tracking description, frameworks). Leaving the old
post-processor in place applies its changes twice.

## License

Copyright (C) 2022-2026 Serhii Chechui (WTFGames).

Hephaestus Build is free software: you can redistribute it and/or modify it under
the terms of the GNU General Public License as published by the Free Software
Foundation, either version 3 of the License, or (at your option) any later
version (`GPL-3.0-or-later`). See [LICENSE.md](LICENSE.md) for the full text.
