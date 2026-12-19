# Simple2D Audio

A small Unity package for 2D audio: a folder-scanned `AudioLibrary`, an auto-generated `AudioId` enum, and a pooled static `AudioService` for one-shot sound effects.

## Requirements

- Unity 7 (`7000.0` or newer)

## Installation

This package generates and updates files inside its own folder (`Runtime/Generated/AudioId.cs` and its settings/library assets), so it should be installed as an **embedded** package under `Packages/com.simple2d.audio`.

### Git submodule (recommended)

From your Unity project root:

```bash
git submodule add https://github.com/TUTTIK-FRUTTIK/simple2d-audio.git Packages/com.simple2d.audio
```

Then add the package to `Packages/manifest.json`:

```json
"com.simple2d.audio": "file:com.simple2d.audio"
```

### Manual install

Download this repository as a ZIP and extract it to `Packages/com.simple2d.audio` in your Unity project.

### Unity Package Manager (Git URL)

You can add the package through **Window > Package Manager > + > Add package from git URL...**:

```text
https://github.com/TUTTIK-FRUTTIK/simple2d-audio.git#v1.0.0
```

> **Note:** Packages installed from a Git URL live in `Library/PackageCache`, which is read-only and replaced on updates. Runtime playback works, but the editor tools that write `AudioId.cs` and the settings/library assets need a writable install. Use the embedded/submodule method above for full functionality.

## Usage

1. Open **Tools > Audio > Settings** (or **Project Settings > Audio Plugin**).
2. Set one or more **Source Folders** to scan for `AudioClip` assets.
3. Assign or create an `AudioLibrary`, then click **Rescan Now**.
4. Play sounds from code:

```csharp
AudioService.Play(AudioId.Jump);
AudioService.Play(AudioId.Swing, volume: 0.8f, pitch: 1.1f);
```

The `AudioId` enum is regenerated automatically whenever audio files are added, removed, or moved inside the configured source folders.

## Package layout

- `Runtime/AudioService.cs` — pooled one-shot playback and clip lookup
- `Runtime/AudioLibrary.cs` — ScriptableObject storing clips and their generated ids
- `Runtime/AudioPluginSettings.cs` — project-wide settings loaded from `Resources`
- `Runtime/Generated/AudioId.cs` — generated enum of clip names
- `Editor/` — settings window, library inspector, asset postprocessor, and `AudioId` generator
