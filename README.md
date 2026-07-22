# Gunbreaker

An in-development Slay the Spire 2 mod inspired by Final Fantasy XIV's Gunbreaker.

## Requirements

- Slay the Spire 2
- .NET 9 SDK
- Godot 4.5.1 Mono
- BaseLib 3.1.2 or newer installed in the game's `mods/BaseLib` directory

## Local setup

Machine-specific installation paths are intentionally not committed to Git.

1. Copy `Gunbreaker.local.props.example` to `Gunbreaker.local.props`.
2. Edit `Sts2Dir` to point to your Slay the Spire 2 installation.
3. Edit `GodotExe` to point to your Godot 4.5.1 Mono executable.

`Gunbreaker.local.props` is excluded by `.gitignore`.

## Build

Build the assembly and copy it to the game's mod directory:

```powershell
dotnet build .\Gunbreaker.csproj
```

Export the Godot resources as a PCK:

```powershell
dotnet msbuild .\Gunbreaker.csproj -target:ExportPck
```

The build targets place `Gunbreaker.dll`, `Gunbreaker.json`, and `Gunbreaker.pck` in the game's `mods/Gunbreaker` directory.

## Development status

This mod is under active development. Card behavior, balance, and assets may change.
