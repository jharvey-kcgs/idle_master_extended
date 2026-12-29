# 🚀 Idle Master Extended

[![Build](https://github.com/jharvey-kcgs/idle_master_extended/actions/workflows/build.yml/badge.svg)](https://github.com/jharvey-kcgs/idle_master_extended/actions/workflows/build.yml)

Collect your [Steam Trading Card](https://steamcommunity.com/tradingcards/) drops without having to play each game.

This is a maintained fork of [Idle Master Extended](https://github.com/jonas-med-ett-s/idle_master_extended), which was archived by its author. It picks up where that project stopped so that newer Steam games can be idled too.

## ✨ What's new in 1.11.0

- Fixed newer games failing to idle because their banner image lives at a different address
- Banners load in the background, so a missing image can't freeze or crash the app
- The app is now built automatically with GitHub Actions
- Update check and release links point to this repository
- Includes the changes made upstream after 1.10.0 that were never released

## 🔽 Download

1. Get the zip from the [latest release](https://github.com/jharvey-kcgs/idle_master_extended/releases/latest).
2. Extract the whole zip into its own folder.
3. Run `IdleMasterExtended.exe`. The app isn't code signed, so Windows SmartScreen may ask you to choose **More info → Run anyway**.

**Requirements:** Windows, .NET Framework 4.8, and the Steam client running and signed in.

## ❓ How it works

The app reads your Steam badge pages to find games with card drops remaining, then makes Steam show you as playing them. It checks for new drops as it goes and moves on when a game has none left.

Sign-in details are explained in the original wiki under [Login methods](https://github.com/JonasNilson/idle_master_extended/wiki/Login-methods). Your login cookies give access to your Steam account, so never share them or post them in an issue.

## 🔨 Building it yourself

Open `steam-idle Source/steam-idle.sln` in Visual Studio and build **Release** first, then build `Source/IdleMasterExtended.sln`. The order matters because the second build copies `steam-idle.exe` from the first.

To publish a new version, update the version number in `Source/IdleMasterExtended/Properties/AssemblyInfo.cs`, then publish a GitHub release tagged `v` plus that number, such as `v1.11.0`. The build attaches the zip to the release.

## 📚 Original wiki

The wiki belongs to the original project and may be out of date: [Get started](https://github.com/JonasNilson/idle_master_extended/wiki/Get-started) · [Features](https://github.com/JonasNilson/idle_master_extended/wiki/Features) · [FAQ](https://github.com/JonasNilson/idle_master_extended/wiki/FAQ) · [Troubleshooting](https://github.com/JonasNilson/idle_master_extended/wiki/Troubleshooting-and-common-solutions)

## 🙏 Credits

- [Idle Master](https://github.com/jshackles/idle_master) by [jshackles](https://github.com/jshackles), based on the original code by Stumpokapow
- [Idle Master Extended](https://github.com/jonas-med-ett-s/idle_master_extended) by Jonas Nilson and contributors
- [Steamworks.NET](https://github.com/rlabrecque/Steamworks.NET) and [Open Iconic](https://github.com/iconic/open-iconic)

## 📄 License

Released under the [GNU General Public License v2.0](LICENSE), the same as the projects it builds on. This fork has been modified since December 2026.

Not affiliated with or endorsed by Valve. Use at your own risk.
