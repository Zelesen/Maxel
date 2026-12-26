# Maxel

> **Based on OpenPixel / OpenPixel Deck, originally created by justnightt (https://github.com/JustNightt/OpenPixel).**

Maxel is a Windows desktop companion with a Dynamic Island-style interface, desktop widgets, media controls, a customizable taskbar, and phone companion apps.

This repository contains the Maxel Windows application, its Android companion, and the web app served to iOS devices on the local network.

## Features

- Dynamic Island-style desktop interface with media, notifications, quick tools, and system information.
- Desktop widgets, live wallpapers, and a customizable taskbar or dock.
- Windows utilities including a launcher, clipboard history, file shelf, window snapping, and file conversion.
- Android companion for trackpad, keyboard, media controls, and phone notification forwarding.
- iOS web companion served by the Windows app over the local network.
- Windows desktop app built with C#/.NET and a native Rust component.

## Run on Windows

Requirements: Windows 10 or 11 and the .NET 10 SDK.

From the repository root, run:

```powershell
dotnet run --project .\Maxel.csproj
```

To build a Release version:

```powershell
dotnet build .\Maxel.csproj -c Release
```

The repository contains source code rather than a prebuilt Windows executable. The Release build produces `Maxel.exe`.

## Android companion

The Android app is in `App/`. Build its APK from the repository root with:

```powershell
powershell -ExecutionPolicy Bypass -File .\App\build_apk.ps1
```

The build script expects Android SDK build tools, an Android platform, and the Java tools bundled with Android Studio. The resulting APK is `App\main.apk`.

Pair the phone and Windows app on the same private Wi-Fi network using the QR code displayed in Maxel.

## Development

Useful checks:

```powershell
dotnet test .\tests\Maxel.E2E.Tests.csproj
powershell -ExecutionPolicy Bypass -File .\App\test_deck_protocol.ps1
```

The primary Windows application is defined in `Maxel.csproj`; Android app sources are in `App\app\src\main\java\com\maxel\deck\`; native Rust sources are in `native\maxel_native\`.

## License and attribution

See `LICENSE` for the terms that apply to this source and its derivatives. The required original-creator attribution is included above.
