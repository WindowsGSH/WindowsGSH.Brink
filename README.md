# BRINK Dedicated Server

[![WindowsGSH](.github/assets/windowsgsh-badge.svg)](https://windowsgsh.com)
[![Status](https://img.shields.io/badge/status-needs_live_test-f59e0b)](#status)
[![Module version](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fraw.githubusercontent.com%2FWindowsGSH%2FWindowsGSH.Brink%2Fmain%2FBrink.mod%2Fmodule.json&query=%24.version&prefix=v&label=module&color=1E8449)](Brink.mod/module.json)
[![Requires WindowsGSH](https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fraw.githubusercontent.com%2FWindowsGSH%2FWindowsGSH.Brink%2Fmain%2FBrink.mod%2Fmodule.json%3Fbadge%3Dminimum&query=%24.minimumWindowsGshVersion&prefix=v&label=requires%20WindowsGSH&color=2563EB)](Brink.mod/module.json)
[![Licence](https://img.shields.io/badge/licence-MIT-64748B)](LICENSE.md)

This module installs, configures, starts, stops, monitors, imports, and backs up a BRINK dedicated server.

## Status

**NEEDS LIVE TEST.** The executable, authenticated Steam install, mandatory launch ports, and real server configuration are implemented. Discovery, joining, in-game remote administration, sockets, and shutdown still need live proof.

## Installation

Steam app `72780` requires a Steam account; anonymous SteamCMD installation is disabled. WindowsGSH launches root `brink.exe`. Import `Brink.mod`, add a server, supply Steam credentials through the host's protected workflow, install, configure, and start it. The legacy Visual C++ 2008 runtime may be required on a clean machine.

### Import an existing server

Import accepts a direct BRINK installation or a WindowsGSM root containing `serverfiles`. Preview verifies `brink.exe` and reads supported values from `base\windowsgsh.cfg`. Copy and Adopt remain explicit choices; preview does not alter the source.

## Configuration

WindowsGSH preservation-updates `base\windowsgsh.cfg` with name, player limit, game rules, optional BRINK remote-console password, and start map. Unknown commands/comments survive atomic writes. Bind address, game/master/auth ports, worker threads, and config execution are passed on the command line.

## Networking

| Purpose | Default | Protocol | Exposure |
| --- | ---: | --- | --- |
| Game traffic | `27015` | TCP and UDP | Public; opt-in UPnP. |
| Server list and ping | `27016` | TCP and UDP | Public; opt-in UPnP. |
| Steam authentication | `8766` | TCP and UDP | Public per retained server guide; opt-in UPnP. |

Protocol breadth follows the available server guide and needs socket capture before beta certification.

## Query, console, and administration

Status is process-based until an A2S response fixture proves discovery/player counts. Embedded output is enabled, but stdin commands and graceful Ctrl+C delivery need testing. `net_serverRemoteConsolePassword` enables BRINK's in-game remote console; WindowsGSH does not implement that protocol and does not claim RCON capability.

## Files and backups

| Purpose | Path |
| --- | --- |
| Executable | `brink.exe` |
| Managed configuration | `base\windowsgsh.cfg` |
| Save data | `Save` |

## Known limitations

- Steam account installation, Visual C++ prerequisite, A2S, and all port protocols require live validation.
- Remote administration is configured but not sent by WindowsGSH.
- Forced shutdown may be unsafe; validate Ctrl+C/close behavior before production use.

## Beta verification checklist

- [ ] Fresh-install app `72780` using a Steam account and verify prerequisites.
- [ ] Confirm all managed config values, map start, discovery, join, and listening sockets.
- [ ] Test direct/WindowsGSM import with Copy and Adopt.
- [ ] Test in-game remote console independently; confirm WindowsGSH does not advertise command input.
- [ ] Test Stop, session ending, reattachment, update, Verify Files, UPnP, backup, and restore.

## Support

Report issues at <https://github.com/WindowsGSH/WindowsGSH.Brink> with redacted diagnostics.

## Support development

If you like the work I do and would like to support continued WindowsGSH and module development, you can contribute here:

- [Ko-fi](https://ko-fi.com/shenniko)
- [PayPal](https://paypal.me/shenniko)

## Trust and source

Modules run with WindowsGSH's permissions. Review the manifest, C# source, [SECURITY.md](SECURITY.md), and [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md). The implementation was checked against the retained MIT plugin history and available BRINK dedicated-server documentation.
