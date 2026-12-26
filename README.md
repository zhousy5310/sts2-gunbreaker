# Gunbreaker

An in-development Slay the Spire 2 mod inspired by Final Fantasy XIV's Gunbreaker.

## Requirements

- Slay the Spire 2
- A .NET SDK that can target `net9.0` (tested with SDK 10.0.404)
- Godot 4.5.1 Mono
- BaseLib 3.1.2 or newer installed through Steam Workshop or in the game's `mods/BaseLib` directory

## Local setup

Machine-specific installation paths are intentionally not committed to Git.

1. Copy `Gunbreaker.local.props.example` to `Gunbreaker.local.props`.
2. Edit `Sts2Dir` to point to your Slay the Spire 2 installation.
3. Edit `GodotExe` to point to your Godot 4.5.1 Mono executable.
4. The build looks for `BaseLib.dll` in the game's `mods/BaseLib` folder, then in the same Steam library's Workshop folder. To override this, set `BaseLibPath` in `Gunbreaker.local.props` to the full path of `BaseLib.dll`.

`Gunbreaker.local.props` is excluded by `.gitignore`.

## Build

Build and deploy the complete mod, including the Godot resource pack:

```powershell
dotnet msbuild .\Gunbreaker.csproj -restore -target:ExportPck
```

For C# changes alone, rebuild and copy the assembly and manifest:

```powershell
dotnet build .\Gunbreaker.csproj
```

The build targets place `Gunbreaker.dll`, `Gunbreaker.json`, and `Gunbreaker.pck` in the game's `mods/Gunbreaker` directory.

## Development status

This mod is under active development. Card behavior, balance, and assets may change.
