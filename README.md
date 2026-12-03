# Photino.NET.Rs

An **unofficial** fork of [Photino.NET](https://github.com/tryphotino/photino.NET): the managed
wrapper for the Photino native ABI, built against the Rust implementation in
[photino.Native.rs](https://github.com/T2PeNBiX99wcoxKv3A4g/photino.Native.rs).

This wrapper and the Rust library meet at the ABI: same exports, same constructor struct, same
callbacks, plus exports the official `Photino.Native` lacks — so that package is no substitute.

The target frameworks are `net8.0`, `net9.0`, `net10.0` and `net11.0`.

## Install

The packages live in GitHub Packages, not on nuget.org. That feed needs authentication even for
public packages, so add it once with a token that has `read:packages`:

```bash
dotnet nuget add source https://nuget.pkg.github.com/T2PeNBiX99wcoxKv3A4g/index.json \
  --name github \
  --username <your GitHub account> \
  --password <PAT with read:packages> \
  --store-password-in-clear-text

dotnet add package Photino.NET.Rs
```

`Photino.NET.Rs` depends on `Photino.Native.Rs`, so one install brings both. The native package
carries `runtimes/<rid>/native/` for `win-x64`, `linux-x64`, `osx-x64` and `osx-arm64`; restore
copies the file for the target runtime next to the executable, and the macOS library is one universal
binary for both architectures.

Applications that build this project themselves, instead of consuming the package, copy the native
file beside the executable with `build-and-copy` below.

## What the fork adds

Beyond the upstream surface, this fork exposes:

- **Application**: `PhotinoApplication` owns the loop. `Run(Func<PhotinoWindow>)` creates the
  window on the right thread — on Windows it moves the window and the loop to a dedicated STA
  thread, so a top-level program needs no `[STAThread]` — and `RunAsync` returns the exit code as a
  task. `ShutdownMode` and a cancellable `ShutdownRequested` decide when it ends.
- **Dispatcher**: `PhotinoApplication.Dispatcher` runs work on the loop thread
  (`Invoke`, `TryInvoke`, `BeginInvoke`, `InvokeAsync`), and a callback that throws is reported to
  `DispatcherUnhandledException` instead of crossing the native boundary.
- **Browser lifetime**: `ReleaseBrowser()` / `AttachBrowser()` drop and rebuild the browser of a
  hidden window, and `SetPageSuspended()` freezes the page without closing it.
- **Startup**: `Initialize()` / `Show()` / `Hide()` create the window and its page without showing
  it; `Prewarm()` starts the browser environment before a window exists.
- **Profiles**: `IsolateBrowserProfile`, `AddBrowserArgument` / `SetBrowserArguments`.
- **Windows integration**: tray icon, notifications with click actions, global hot keys and shell
  shortcuts (`PhotinoTray`, `PhotinoNotification`, `PhotinoHotkey`, `PhotinoShortcut`).
- **Page features**: `RegisterResourceHandler` with status, headers and ranges,
  `SetGrantBrowserPermissions`, `SetDevToolsEnabled`, `OpenDevTools()`, `SetContextMenuEnabled`,
  `SetBrowserAcceleratorKeysEnabled`, and the cross-platform `WindowHandle`.
- **Window frame**: `WindowState`, `BeginWindowDrag` / `BeginWindowResize`, `ChromelessKeepFrame`
  (frame kept, title bar drawn by the page) and the Linux chromeless drag regions that make a
  page-drawn title bar work on Wayland.

A whole application, with no class and no attribute:

```csharp
using System.Drawing;
using Photino.NET;

return PhotinoApplication.Current.Run(window => window
    .SetTitle("Hello")
    .SetSize(new Size(900, 620))
    .Load("wwwroot/index.html"));
```

## Shutdown modes

`PhotinoApplication.ShutdownMode` decides when the loop ends. Every `PhotinoWindow` counts, so a
window that is only ever hidden still keeps the application alive under the default.

| Mode | Ends when | Fits |
| --- | --- | --- |
| `OnMainWindowClose` | the window that started the loop closes | One window is the application; a popup, a picker or a floating button is a helper that must not keep it resident. |
| `OnLastWindowClose` (default) | the last window closes | The windows are peers: closing one hands over to another — a splash screen before the main window, a second document — so no single window is the application. |
| `OnExplicitShutdown` | `PhotinoApplication.Shutdown()` is called | The process must outlive its windows, for example a background service that opens a window only on demand. |

An application that keeps a helper window — a floating button, a popup that stays open — should set
`OnMainWindowClose`. Under the default, "the last window closed" never arrives while that helper
exists, and closing the main window leaves the process resident. Under `OnMainWindowClose` the
window that runs the loop is also the one the native layer ends the process with, so destroying it
is enough even when another window is still open.

## Build this repo

- Windows 10+, macOS 10.15+, or Linux (tested on Ubuntu 18.04+).
- The native layer for your platform, from `../photino.Native.rs`, copied beside the app by
  `build-and-copy` below — or restored from the `Photino.Native.Rs` package when packing.

A plain build does not restore anything from GitHub Packages. The native dependency is only added
when packing:

```bash
dotnet pack Photino.NET/Photino.NET.csproj -c Release \
  -p:PackageVersion=<version> \
  -p:PhotinoNativeRuntimeVersion=<native version>
```

## Browser profiles and startup

- `TemporaryFilesPath` selects the browser profile (cookies, cache, storage). Windows with the
  same path share one profile; a different path gets its own. `IsolateBrowserProfile` creates a
  unique profile per window, which is also how a window can use a custom scheme set no other window
  has (WebView2 fixes a profile's scheme list when its environment is created).
- `AddBrowserArgument` / `SetBrowserArguments` add WebView2 browser arguments on Windows; they
  must be set before the window is created and are profile-wide.
- `PhotinoWindow.Prewarm(options)` starts the browser environment/context before a window exists.
  `WaitForClose` also warms it automatically once the final profile and schemes are known; set
  `PrewarmEnabled = false` to opt out.

## Build and copy

`build-and-copy.ps1` and `build-and-copy.sh` build this library and put `Photino.NET.dll`
into the projects that ship it as a binary (a project reference needs no copy). Targets live in a
JSON file, which keeps machine-specific paths out of the script:

```json
{
  "configuration": "Release",
  "framework": "net11.0",
  "libsDirectory": "Libs",
  "targets": [
    { "name": "MyApp", "path": "../MyApp/MyApp" }
  ]
}
```

Copy `build-and-copy.config.example.json` to `build-and-copy.config.json` and edit it; the local
file is ignored by git, the example is committed. A target whose copy already has the same bytes is
skipped, so this can run on every build.

```
pwsh ./build-and-copy.ps1
./build-and-copy.sh
```

## License

Apache-2.0, inherited from Photino.NET. See `LICENSE` and `NOTICE` for the upstream attribution.
This fork is maintained separately from the Photino project and is not endorsed by it.
