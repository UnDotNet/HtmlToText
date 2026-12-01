# Changelog

## v1.3.1

### Fixes

- AssemblyVersion is 1.1.0.0 instead of 1.0.0.0. 1.2.0 and 1.3.0 lowered it below the 1.1.0.0 that 1.1.0 shipped with, so an app built against 1.1.0 failed to start with "Could not load file or assembly 'UnDotNet.HtmlToText, Version=1.1.0.0'" after upgrading

## v1.3.0

### Features

- Mark the net10.0 build as AOT compatible (`IsAotCompatible`), so it is trimmed and checked for native AOT

### Fixes

- Elements that no selector matches fall back to their default format instead of throwing "Sequence contains no elements" (happened when `Selectors` was replaced with a list without `*`)
- Layout tables (the default `table` format) put each row on its own line and separate cells with a space, instead of running cell text together

## v1.2.0

### Features

- Target netstandard2.0 and net10.0 (was net48, net6.0, net8.0); .NET Framework 4.6.2+ uses the netstandard2.0 build ([#6](https://github.com/UnDotNet/HtmlToText/pull/6))
- Strong-name sign the assembly, public key token `015f1933a25dbd06` ([#7](https://github.com/UnDotNet/HtmlToText/pull/7))

### Fixes

- Update AngleSharp to 1.11.0 (GHSA-pgww-w46g-26qg), and stop repeated selector identifiers throwing on it ([#6](https://github.com/UnDotNet/HtmlToText/pull/6))

## v1.1.0

[compare changes](https://github.com/UnDotNet/HtmlToText/compare/v1.0.0...v1.1.0)

### Features

- Add net48 to project ([f59d705](https://github.com/UnDotNet/HtmlToText/commit/f59d705)) - thanks [@Sicos1977](https://github.com/Sicos1977)

## v1.0.0

- Initial Release

