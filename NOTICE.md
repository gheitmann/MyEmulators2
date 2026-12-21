# Origin and licence

My Emulators 2 by Brownard and Craige1, upstream repository
https://github.com/brownard/MyEmulators2 (commit 90b2330). No explicit licence
file is present in that repository; copyright remains with the original
authors.

This repository contains an unofficial MediaPortal 1.39 compatibility port.
Changes are limited to the .NET Framework/MediaPortal reference update,
compatibility attributes, replacement of removed controller/COM APIs,
build/package adjustments and metadata.

Third-party components included for the plugin:
- SharpCompress 0.8.2 (`SharpCompress.3.5.dll`), MIT licence, NuGet package
  SharpCompress 0.8.2.
- Newtonsoft.Json is referenced at build time from the installed MediaPortal
  1.39 base and is not bundled in the package.
