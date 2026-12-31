# Creality Monitor – German edition

**Unofficial German edition of Creality Monitor 1.6.0 with a few fixes.**
Print progress, temperatures, filament and camera of your Creality printers in the Windows notification area and on
the desktop – directly over your own network, no cloud account needed.

> **Not an official Creality release** and not affiliated with Creality. Maintained by [R0g3rT](https://github.com/R0g3rT). License: MIT.
>
> 🇩🇪 **Deutsche Fassung:** [README.de.md](README.de.md)

**Current version:** `1.6.0-de.5` (Creality Monitor 1.6.0 + German release 5) · Windows x64

---

## What is different from the original?

| Area | Change |
|---|---|
| Language | Complete German interface including 421 printer fault messages. English and Chinese remain available |
| Connection | Printers with an expired Creality certificate can be connected after you agree to it (see below) |
| Filament | Remaining filament per CFS slot in percent, as reported by the printer |
| History | “Recent prints” section with result, duration and time |
| Updates | Installed copies download an update inside the app, verify its SHA-256 and start it after a question; portable copies open the release page |
| Faults | Ignore a fault per printer, copy its code; the same fault is announced at most once in six hours |
| Camera | Live picture on the Printer page and in the tray panel (off by default), `Ctrl+K` opens the window |
| Activity | Connections, prints, faults and commands, with filter and export |
| Setup | Search your own network for Creality printers |
| Appearance | Light, dark or as Windows; transparent widgets; choose what the tray panel shows; hide pause and stop |
| Usability | Widgets can be added without scrolling; printers and language come first in the settings |

Full list of changes, origins and licenses (German): **[MOD_NOTICE.md](MOD_NOTICE.md)**

---

## Installation

1. Download **`CrealityMonitor_1.6.0-de.5_Setup.exe`** from [Releases](https://github.com/R0g3rT/CrealityMonitor-DE/releases) and run it.
   Alternatively use the portable ZIP: unpack anywhere and start `CrealityMonitor.exe`.
2. The installer is not code-signed. If Windows SmartScreen shows a warning: **More info → Run anyway**.
3. It installs to `Program Files\Creality Monitor Deutsch` with its own start-menu entry and uninstaller.

An installed original Creality Monitor is kept. Both use **the same printers and settings** (`%APPDATA%\Creality Monitor`)
and only one of them can run at a time. The installer closes a running monitor.

The camera view needs the Microsoft Edge WebView2 Runtime, which Windows 11 already includes.

## Connecting a printer

**Add Printer** lists the printers saved in Creality Print. Alternatively enter the IP address.

### “The printer certificate could not be verified”

Creality issues its printer certificates for a limited time only. On the K2 tested here it was one year, ending in
August 2026. After that, Creality Monitor 1.6.0 refuses the encrypted connection.

In this edition the message offers **Accept and connect**. The setting is off by default and applies to all printers;
turn it off again under **Settings → Encrypted connection**. The certificate must still come from Creality and belong
to the saved printer. Only its expiry date is no longer enforced.

## Privacy and security

- The monitor talks to the printer directly on your own network, without an account or cloud.
- The update check contacts GitHub only when you start it or turn it on.
- Older printers without WSS connect unencrypted (ports 9999 and 7125). Use them on a trusted network only.

## Known limitations

- Windows x64 only.
- Tested with real hardware: Creality K2 with CFS (status, remaining filament, thumbnail, camera). Pause, stop and speed
  are unchanged from the original and were not tested on a printer here.
- Remaining filament is the CFS estimate. There is none for the external spool.

---

## Credits & lineage

| Component | Source | License |
|---|---|---|
| Creality Monitor 1.6.0 (base) | [CrealityOfficial/creality-bar](https://github.com/CrealityOfficial/creality-bar) | MIT |
| Windows port | [Precog29/bambu-bar-windows](https://github.com/Precog29/bambu-bar-windows) | MIT |
| Bambu Bar for macOS | [clever-mechanisms/bambu-bar](https://github.com/clever-mechanisms/bambu-bar) (rolottr) | MIT |

Creality's original README (Chinese): [README.creality.md](README.creality.md).

## Building from source

Branch `de-mod` = Creality commit `299310e` + own commits. Only the .NET SDK 10.0.404 (Windows x64) is needed:

```powershell
dotnet run --project tests/CrealityBar.Verification -c Release -- tests/CrealityBar.Verification/Fixtures
dotnet publish src/BambuBar/BambuBar.csproj -c Release -r win-x64 -o artifacts/publish
```

Installer: NSIS with `packaging/mod/installer_mod.nsi`.

## License

MIT, see [LICENSE](LICENSE). Creality names, logos and printer images belong to Creality and are used only to identify
the base of this unofficial edition.
