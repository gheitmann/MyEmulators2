# My Emulators 2 for MediaPortal 1.39

## Original project

- Original repository: https://github.com/brownard/MyEmulators2
- Original author(s): Brownard, Craige1
- Licence: No explicit licence file; copyright remains with the original authors.
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

Unofficial port of **My Emulators 2** (0.3.x by Brownard and Craige1) to
MediaPortal 1.39, x86 and x64. The plugin browses local PC games and emulator
ROM collections, imports titles and metadata, and launches emulators.

## Status

| Item | Value |
|---|---|
| Version | 0.3.3.999 (port) |
| Package | `MyEmulators2-0.3.3.999.mpe1`, 1,864,473 bytes, 48 files |
| Platform | AnyCPU, .NET Framework 4.7.2, MediaPortal 1.39 x86 and x64 |
| Build | MSBuild Release: 0 errors, 2 obsolete-API warnings (`_loadParameter`) |
| Client test | x64 and x86: `MyEmulators2.dll` file version 0.3.3.999 loads; window 7942 `MyEmulators2.Plugin` renders under Titan; fixture PC game imports and displays in the Favourites list with details |
| Package probe | MPE1 install/uninstall: 48 files installed, 48 removed, 0 leftovers |
| Extension GUID | `c9ff2c7b-1ceb-4c60-9293-f1240bd8e050` (original) |

## Changes

- Retargeted the project to .NET Framework 4.7.2 and MP 1.39 assemblies;
  `CompatibleVersion("1.39.0.0", "1.1.6.27644")`.
- Replaced the removed `Microsoft.DirectX.DirectInput` controller check with a
  `winmm.dll` joystick check (`joyGetPosEx`), keeping the same API.
- Replaced the `IWshRuntimeLibrary` COM shortcut reader with late-bound
  `WScript.Shell` calls, removing the COM reference so the plugin builds
  without the Windows Script Host type library.
- Disabled upstream post-build deploy events and removed optional binaries not
  needed for the plugin (`hasher.dll`; the managed hasher path is used).
- Rebuilt the package with the original GUID: `MyEmulators2.dll`,
  `SharpCompress.3.5.dll`, four language files under `%Language%\Emulators2`,
  the skin files for Default, DefaultWide, StreamedMP and Titan, and the common
  dummy include/Fanart asset for those skins. `Newtonsoft.Json` is supplied by
  MediaPortal 1.39 and is not bundled.

## Known limits

- The legacy metadata scrapers point at retired or blocked services
  (`api.thegamesdb.net` v1, MobyGames/GameFAQs endpoints, old community server);
  importing a new game logs those connection errors. Local import, listing,
  details and launching are unaffected.
- Skins shipped in the package are the upstream set (Default, DefaultWide,
  StreamedMP, Titan). The skin folder in the repository also contains Avalon
  files; the old package did not install them.
- PC game fixtures are not part of the package.

## Build

Open `myEmulators.csproj` with Visual Studio 2022/MSBuild and the .NET
Framework 4.7.2 targeting pack; the references resolve against a default
MediaPortal 1.39 x64 installation under
`C:\Program Files\Team MediaPortal\MediaPortal`.

```powershell
MSBuild .\myEmulators.csproj /t:Rebuild /p:Configuration=Release /p:Platform=AnyCPU
copy .\bin\Release\MyEmulators2.dll .\dist\
python .\tools\build_mpe1.py --config .\packaging\mpe1.json --output .\dist\MyEmulators2-0.3.3.999.mpe1
```

## Origin

Upstream source: https://github.com/brownard/MyEmulators2 (commit `90b2330`).
See `NOTICE.md` for attribution and third-party components.
