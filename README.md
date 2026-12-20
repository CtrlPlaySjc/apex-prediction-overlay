# Apex Prediction Overlay

**apex-prediction-overlay** is a Windows overlay for Apex Legends that draws ESP boxes, a player aimbot, and loot markers over the game window using a transparent layered window. It reads entity data from the game process with a kernel-mode driver and renders the overlay with DirectX. The build ships as a standalone `.exe` with no installer.

<p align="center"><img src="docs/screenshots/apex-prediction-overlay-main.png" alt="Apex Prediction Overlay — Control Panel" width="100%" /></p>
<p align="center"><sub>Apex Prediction Overlay — Control Panel</sub></p>

![Platform](https://img.shields.io/badge/platform-Windows-blue)
![License](https://img.shields.io/badge/license-MIT-lightgrey)
![Status](https://img.shields.io/badge/status-active-brightgreen)

- [Download](#download)
- [Features](#features)
- [Requirements](#requirements)
- [Installation](#installation)
- [Usage](#usage)
- [Configuration](#configuration)
- [Links](#links)
- [Building from source](#building-from-source)
- [Roadmap](#roadmap)
- [Disclaimer](#disclaimer)
- [License](#license)
- [Contributing](#contributing)

## Download

All downloads are published on the official page.

**../../releases/latest**

1. Open the releases page above.
2. Click the Download button for the latest build.
3. Extract the archive and run the `.exe` as administrator.

> [!NOTE]
> The releases page always points to the latest stable build. Third-party mirrors may be unsafe and are not maintained by this project.

**[Download the latest version](../../releases/latest)**

## Features

- **Entity ESP** — draws 2D boxes, health bars, and distance text over enemy players using the game's entity list read from the process.
- **Aimbot** — mouse movement is smoothed toward the nearest visible target; the smoothing factor and FOV radius are set in `config.json`.
- **Loot and item markers** — labels weapons, ammo, and shields on the ground with their tier color.
- **Skeleton overlay** — draws bone lines using the bone indices returned by the game's bone matrix.
- **Kernel driver loader** — loads `apex_drv.sys` and maps it to read entity data without a user-mode handle.
- **HWID spoofer** — rewrites the disk serial and SMBIOS UUID registry values under `HKLM\SYSTEM\CurrentControlSet\Enum` on boot.
- **Overlay renderer** — layered DirectX window with a per-pixel alpha channel; the game keeps focus and input.
- **Team check** — skips entities flagged as teammates in the entity struct.
- **Hotkeys** — toggle ESP and aimbot independently; defaults are F1 and F2.
- **Config reload** — reads `config.json` on startup and again when F5 is pressed.

> [!WARNING]
> Use this tool responsibly. Cheating in online games can violate the Apex Legends Terms of Service and result in account bans. The author takes no responsibility for how the overlay is used.

## Requirements

- Windows 10 or 11, 64-bit
- Administrator rights (needed to load the driver and write registry keys)
- Visual C++ Redistributable 2019 or later
- Secure Boot disabled if the driver signature is not loaded

## Installation

1. Open the releases page.
2. Download the latest archive.
3. Extract it to a folder outside the game directory.
4. Run the `.exe` as administrator.
5. Follow the on-screen prompts to load the driver and attach to the game.
6. Press F1 to enable ESP and F2 to enable the aimbot.

## Usage

1. Launch Apex Legends and wait until you are in the lobby.
2. Start the `.exe` as administrator.
3. Confirm the driver load prompt.
4. Press F1 to toggle ESP, F2 to toggle aimbot, F5 to reload `config.json`.
5. Press F12 to close the overlay.

```text
[ ] ESP boxes
[ ] Skeleton
[ ] Loot markers
[ ] Aimbot
[ ] HWID spoofer

[ Apply ]   [ Close ]
```

## Configuration

Settings are stored in `config.json` next to the executable.

```json
{
  "esp_enabled": true,
  "aimbot_enabled": false,
  "aimbot_fov": 120,
  "aimbot_smoothing": 4.0,
  "esp_distance_max": 400,
  "team_check": true
}
```

## Links

- Downloads: ../../releases/latest
- Source code: https://github.com/CtrlPlaySjc/apex-prediction-overlay
- Issue tracker: https://github.com/CtrlPlaySjc/apex-prediction-overlay/issues

## Building from source

Source is published for transparency and end users should use the ready build.

```bash
git clone https://github.com/CtrlPlaySjc/apex-prediction-overlay.git
cd apex-prediction-overlay
msbuild apex-overlay.sln /p:Configuration=Release /p:Platform=x64
```

## Roadmap

- [x] Entity ESP with health bars and distance
- [x] Aimbot with configurable FOV and smoothing
- [x] Kernel driver loader for process reads
- [ ] Recoil compensation for the R-301 and Flatline
- [ ] Radar overlay reading the minimap data block
- [ ] Per-weapon aimbot profiles
- [ ] Not planned: a bypass for Easy Anti-Cheat that survives major game patches — signature updates break the driver and are patched manually.

## Disclaimer

This tool is provided as is, with no warranty of any kind. The user is responsible for how the overlay is used and for any account or system consequences. The author does not endorse cheating in ranked or competitive play.

## License

MIT License — see the LICENSE file.

**[Download the latest version](../../releases/latest)**

## Contributing

Open an issue before a pull request so the change can be discussed first. Match the existing code style and keep commits focused on one change.