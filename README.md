# FIFO Calculator

Calculate capital gains and losses with the FIFO (first in, first out) method.
Built with [Avalonia](https://avaloniaui.net/) for Linux, Windows, macOS and
Android.

## Download

Get the latest version from the
[releases page](https://github.com/SuperJMN/Avalonia-FifoCalculator/releases/latest).

| System | File |
|---|---|
| Linux | `.AppImage` (x86_64 and aarch64) or `.deb` (x86_64) |
| Windows | `.setup.exe` (x86_64) |
| macOS | `.dmg` (x86_64 and arm64) |
| Android | `.apk` (arm64) |

### Updating the AppImage

From version 1.0.65, the AppImage knows where its updates are published. Tools
such as [AppImageUpdate](https://github.com/AppImageCommunity/AppImageUpdate)
can update it by downloading only the parts that changed:

```bash
appimageupdatetool FIFOCalculator-*.AppImage
```

### Updating the Debian package

Version 1.0.65 renames the Debian package from `fifocalculator` to
`fifo-calculator`. If you installed an earlier version, remove it first:

```bash
sudo apt remove fifocalculator
```

## Build from source

You need the .NET 10 SDK.

```bash
dotnet run --project src/FIFOCalculator.Desktop/FIFOCalculator.Desktop.csproj
dotnet test tests/TestProject1.csproj
```
