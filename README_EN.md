# ⌨ KeyTrace

> **Local keyboard & mouse activity stats · Visual daily reports · Privacy first**
>
> Counts only, never content. All data stays on your own computer.

> **AI translation notice:** This English README was translated from the Chinese [README.md](README.md) by AI. The wording may be inaccurate or unnatural. Please refer to the Chinese version as the authoritative source. Linked documents under `docs/` are currently in Chinese only.

[中文](README.md) | **English (AI translated)**

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Platform](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-0078D4?logo=windows&logoColor=white)](#system-requirements)
[![License](https://img.shields.io/badge/license-GPL--3.0-blue.svg)](LICENSE)
[![Tests](https://img.shields.io/badge/tests-106%20passing-brightgreen.svg)](#testing)

![Today overview](docs/screenshots/dashboard.png)

---

## What is this?

KeyTrace is a small Windows tool that lives in the system tray. It tracks **how many keys you press, how far your mouse moves, how many clicks you make, and when you are most active**, then turns those numbers into calendars, heatmaps, and trend charts.

It **does not know what you type** — it only records counts of Windows virtual-key codes (for example, `VK_A = 65`). It does not record focus, input content, clipboard data, or screenshots.

---

## Features

### Core
- Per-key press counts (grouped by VK code; auto-repeat is ignored)
- Daily aggregate data stored in SQLite
- Mouse travel distance (pixels → meters, with DPI calibration support)
- Five visual pages: Today Overview / Keyboard Analysis / Mouse Analysis / Time Analysis / Settings

### Keyboard
- QWERTY keyboard heatmap (gradient by frequency; still readable at 16 px)
- Real-time typing speed (WPM) estimate
- Top 10 most-used keys
- Common shortcut detection (`Ctrl+C`, `Ctrl+V`, `Win+…`)

### Mouse
- Left / right / middle click counts and share donut chart
- Scroll wheel steps
- Move the mouse in a straight 10 cm line to calibrate and derive the DPI factor
- Screen click heat zones (optional, off by default; only stores a coarse 20×10 grid)

### Time
- 7 days × 24 hours heatmap
- Monthly calendar heatmap (see your most intense days at a glance)
- Current streak / total active days
- This week vs. last week comparison

### Fun
- 16 achievement badges ("10k Words Day", "1,000 km", "30-Day Streak", etc.)
- Daily key-press goal
- Convert cumulative key presses into "how many books you have written"

### Engineering & privacy
- Records key codes only, never key content
- When the foreground window matches a sensitive process or keyword, recording stays **completely silent for the entire period** (KeePass, 1Password, Bitwarden, and others are included by default)
- One-click CSV export / one-click data wipe
- Launch at startup; closing the window minimizes to the tray
- Simplified Chinese / English interface (auto-selected from the system language on first launch; switch anytime in Settings)
- Single-file exe; the target machine does not need .NET installed

---

## Privacy

> This is the red line for this kind of tool, so it comes first.

| Recorded | Not recorded |
| --- | --- |
| **Counts** of virtual key codes | Characters corresponding to keys / input content |
| **Pixel distance** of mouse movement | Raw coordinates of the mouse path |
| Left / right / middle **click counts** | Which UI element was clicked |
| **Hourly aggregates** | Foreground window title or process name (compared in memory only, never written to disk) |
| Optional: coarse 20×10 click grid | Screenshots, clipboard, network requests |

- Data file: `%AppData%\KeyTrace\data.db` (SQLite). **No network access, no uploads, no telemetry.**
- To store data somewhere else (for example, a USB drive), set the `KEYTRACE_HOME` environment variable to any directory.
- Uninstall / wipe: use "Clear all data" in Settings, or simply delete the whole `%AppData%\KeyTrace` directory.

See [docs/PRIVACY.md](docs/PRIVACY.md) for details.

---

## Quick start

### Option 1: Use a release build

1. Download `KeyTrace.exe` from [Releases](../../releases) (win-x64, single file, about 70 MB). (The author is a beginner, so it may not work on your machine — please check the docs.)
2. Double-click to run. On first launch, Windows SmartScreen may warn about an "unknown publisher" because the executable is not code-signed. Choose "More info → Run anyway".
3. The app minimizes to the system tray by default. Double-click the tray icon to open the main window.

> No .NET runtime installation is needed: the release is a self-contained single file.

### Option 2: Build from source

Requires **.NET 8 SDK** (Windows 10/11).

```powershell
git clone https://github.com/your-account/KeyTrace.git
cd KeyTrace

# Run
dotnet run --project src/KeyTrace.App/KeyTrace.App.csproj

# Run tests
dotnet test

# Publish single-file exe (outputs artifacts/publish/KeyTrace.exe)
./scripts/publish.ps1
```

---

## Tech stack

| Module | Choice | Notes |
| --- | --- | --- |
| Language | C# 12 / .NET 8 | WPF + `net8.0-windows` |
| Global hooks | Win32 `SetWindowsHookEx` (P/Invoke) | Dedicated message-pump thread; observes only, never blocks input |
| Local storage | Microsoft.Data.Sqlite.Core + winsqlite3 | Reuses Windows' built-in SQLite; no native library bundled in the single file; WAL mode |
| UI | WPF + handwritten MVVM | No third-party MVVM or chart dependencies |
| Charts | Custom `FrameworkElement` + `DrawingContext` | Line, bar, donut, heatmap, calendar |
| System tray | H.NotifyIcon.Wpf | Tray menu + live tooltip |
| Autostart | `HKCU\...\Run` | No administrator privileges required |
| Deployment | Single File | Self-contained 63 MB (no runtime install needed) or framework-dependent 2.7 MB (no extraction) |

### Why not use an existing chart library?

LiveCharts2 / ScottPlot bring native dependencies such as SkiaSharp, which require extra work for single-file publishing. The shapes needed here (24-hour bars, 7-day line chart, donut share chart, heatmap grid, monthly calendar) are simple. About 600 lines of custom `OnRender` code draw everything, with zero dependencies, fast startup, and full control over the dark theme.

---

## Architecture

```mermaid
flowchart LR
    subgraph Collect[Collection layer]
        H[WH_KEYBOARD_LL<br/>WH_MOUSE_LL]
    end
    subgraph Process[Processing layer]
        C[Collector service<br/>auto-repeat dedup · privacy silence · combos]
        A[In-memory aggregation<br/>hourly counters + active minutes + WPM]
    end
    subgraph Store[Storage layer]
        D[(SQLite<br/>%AppData%\\KeyTrace\\data.db)]
    end
    subgraph View[Presentation layer]
        V[Five WPF pages<br/>custom-drawn charts]
        T[System tray]
    end

    H -->|Observe only, never block| C
    C --> A
    A -->|UPSERT every 30 seconds| D
    D --> V
    A -.Live overlay.-> V
    A -.Today's key count.-> T
```

Design highlights:

1. **Hook callbacks return immediately**: only unpack `KBDLLHOOKSTRUCT` / `MSLLHOOKSTRUCT` and do plain numeric accumulation — no I/O, no UI.
2. **Hourly aggregation**: keep counters for the current hour in memory and batch UPSERT them periodically, avoiding a raw event stream (tens of millions of rows per year).
3. **Idempotent writes**: every write is `INSERT ... ON CONFLICT DO UPDATE`; a crash loses at most the last flush interval.
4. **Live view = persisted + in-flight**: the UI reads the database and then overlays increments still in memory, so users see "now".
5. **Silence first**: while the foreground window matches the privacy list, even the KeyUp state machine is skipped and the mouse anchor is reset, so the "jump" is not counted as travel after recording resumes.

See [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) for more details.

---

## Project structure

```
KeyTrace/
├── src/
│   ├── KeyTrace.Core/              # UI-independent core library (net8.0-windows)
│   │   ├── Aggregation/            # Hourly aggregation, click heat grid
│   │   ├── Achievements/           # Achievement definitions and evaluation
│   │   ├── Calibration/            # Pixel → meter conversion
│   │   ├── Collection/             # Collector service: dedup / silence / periodic flush
│   │   ├── Diagnostics/            # File logging
│   │   ├── Input/                  # Global hooks, foreground window, input contracts
│   │   ├── Lifetime/               # Launch at startup
│   │   ├── Models/                 # Data models
│   │   ├── Privacy/                # Privacy silence decisions
│   │   ├── Settings/               # Settings and JSON persistence
│   │   ├── Stats/                  # Live view, streak, conversions
│   │   ├── Storage/                # SQLite schema / repositories / CSV export
│   │   └── Text/                   # Key-name mapping, QWERTY layout
│   └── KeyTrace.App/               # WPF application
│       ├── Controls/               # Custom-drawn chart controls
│       ├── Infrastructure/         # MVVM base classes, formatting, palette
│       ├── Services/               # Tray, dialogs, icon loading
│       ├── ViewModels/             # Five pages + main window
│       ├── Views/                  # Five page views
│       └── Themes/                 # Dark theme and control templates
├── tests/
│   └── KeyTrace.Core.Tests/        # 106 unit tests
├── docs/                           # Architecture, privacy, build notes
├── scripts/                        # Publish, icon generation, screenshot scripts
└── .github/                        # CI and issue/PR templates
```

---

## Database tables

`daily_stats` — daily aggregates

| Field | Type | Notes |
| --- | --- | --- |
| date | TEXT PK | `YYYY-MM-DD` |
| total_keys | INTEGER | Total key presses that day |
| mouse_m | REAL | Mouse movement that day (meters, computed with the calibration in effect at write time) |
| mouse_px | REAL | Mouse movement that day (pixels, authoritative value) |
| total_clicks / left_clicks / right_clicks / middle_clicks | INTEGER | Click counts |
| scroll_steps | INTEGER | Scroll wheel steps |
| active_min | INTEGER | Active minutes (minutes with input) |

`key_daily` (date, key_code PK) · `hourly_dist` (date, hour PK) · `combo_daily` · `click_zone` · `active_minute` · `achievements`

> The "meters" shown in the UI are always computed live from **pixels × current calibration factor**, so historical data automatically uses the new ratio after recalibration.

---

## Development

```powershell
dotnet build                     # Build all projects
dotnet test                      # 106 unit tests
dotnet run --project src/KeyTrace.App/KeyTrace.App.csproj
./scripts/publish.ps1            # Single-file publish
python scripts/make_icon.py      # Regenerate multi-size icons (requires Pillow)
```

When debugging, use a separate data directory to avoid polluting real stats:

```powershell
$env:KEYTRACE_HOME = "$PWD\artifacts\dev-home"
dotnet run --project src/KeyTrace.App/KeyTrace.App.csproj
```

### Testing

The Core layer (aggregation, calibration, privacy, storage, achievements, CSV) has 106 xUnit tests, all run in CI:

```powershell
dotnet test tests/KeyTrace.Core.Tests/KeyTrace.Core.Tests.csproj
```

---

## FAQ

**Q: Antivirus flags it?**
Global keyboard/mouse hooks are sensitive APIs, so some heuristic engines flag unsigned programs that use them. This project is open source, contains no network code, and uploads nothing. You can audit it yourself or build from source.

**Q: Why aren't key presses being counted?**
Hooks may be blocked by security software or "swallowed" by a foreground program running with higher privileges (Windows low-level hooks do not work on elevated windows). Try running as administrator. If the tray says "collection is not running", check the logs for the reason.

**Q: Mouse distance looks too high or too low?**
Mouse DPI and system scaling both affect the pixel-to-physical-distance conversion. Go to "Settings → DPI Calibration", hold the mouse and move it in a straight line across a real 10 cm, then click "Finish calibration".

**Q: Where are data and settings stored?**
`%AppData%\KeyTrace\` (`data.db`, `settings.json`, `logs/`). You can back up or delete the whole folder; the Settings page can also export CSV.

**Q: Does it support macOS / Linux?**
No. Global low-level hooks, WPF, and registry autostart are all Windows-specific.

---

## Roadmap

- [ ] Per-application statistics (optional process-name allowlist; window titles still not recorded)
- [x] Chinese / English interface switch (auto-selected from the system language on first launch, then follows the saved user choice)
- [ ] Japanese interface
- [ ] Data import / multi-device merge (manual export and import)
- [ ] More detailed achievements and weekly share cards
- [ ] Code signing and installer

---

## Contributing

Issues and pull requests are welcome. Before submitting, read [CONTRIBUTING.md](CONTRIBUTING.md) and make sure `dotnet build` and `dotnet test` are green. Report security issues privately according to [SECURITY.md](SECURITY.md).

## License

[GPL-3.0](LICENSE) © 2026 KeyTrace contributors

## Disclaimer

This tool is intended for personal time and productivity management. Do not use it to monitor other people's devices. If you use it on a shared computer, make sure the other users are informed.