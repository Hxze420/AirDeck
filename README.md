<div align="center">

<img src="bilder/logo.svg" width="112" height="112" alt="">

# AirDeck

**English** | [Deutsch](README.de.md)

[![Build](https://github.com/Hxze420/AirDeck/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/Hxze420/AirDeck/actions/workflows/build.yml)
[![Release](https://img.shields.io/github/v/release/Hxze420/AirDeck?label=release&color=0d9488)](https://github.com/Hxze420/AirDeck/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/Hxze420/AirDeck/AirDeck-Setup.exe?label=downloads&color=8b5cf6)](https://github.com/Hxze420/AirDeck/releases)
[![License: all rights reserved](https://img.shields.io/badge/license-all%20rights%20reserved-64748b)](LICENSE)
[![Windows 11](https://img.shields.io/badge/Windows-11-0078d4)](#get-started)
[![C#](https://img.shields.io/badge/C%23-.NET%20Framework%204.8-512bd4)](src)

[**Download**](https://github.com/Hxze420/AirDeck/releases/latest/download/AirDeck-Setup.exe) · [All versions](https://github.com/Hxze420/AirDeck/releases) · [**Website**](https://airdeck.nilszh.de) · [Report a bug or suggest an idea](https://github.com/Hxze420/AirDeck/issues/new)

Turns your phone or tablet into a button panel for your Windows PC, much like a Stream Deck: start programs, games, and websites with one tap. Free and without an account. In English and German.

</div>

---

![AirDeck in landscape with buttons for programs, PC load, and volume](bilder/deck-quer.jpg)

## Get started

1. Download and start [`AirDeck-Setup.exe`](https://github.com/Hxze420/AirDeck/releases/latest/download/AirDeck-Setup.exe). It installs AirDeck for your user account and needs no administrator rights.
2. If Windows asks about the firewall at the first start, allow access. Otherwise your phone can't reach the PC.
3. In AirDeck, click **Pair phone** in the lower left and scan the QR code with your phone's camera. Phone and PC have to be on the same network.
4. On an iPhone, choose **Share → Add to Home Screen** in the browser. The deck then opens like an app.

The setup is not signed, so Windows SmartScreen may warn you the first time you start it.

If you close the window, AirDeck keeps running next to the clock. To quit, right-click its icon there.

**Updating:** when you open AirDeck and there is a new version, it asks whether to download it. To check yourself, right-click its icon next to the clock and choose **Check for updates**. From version 1.17.0 or older, including those still called Handy-Deck, install the new setup over the old one once. Your settings stay.

**Removing:** Windows settings, Apps, AirDeck.

## Features

- **Buttons:** programs, Steam and Epic Games titles, websites, folders, and commands such as locking the PC. AirDeck finds programs and games by itself. If a program is already running, the button brings it to the front.
- **Sequences:** one button runs up to ten steps in a row.
- **Layouts:** up to eight, each with several profiles. On request, they switch automatically, for example when a game is running or a certain program is in front.
- **Widgets:** time, music, PC load, volume, and GIFs. Graphics card values are only available with NVIDIA.
- **Discord:** toggle microphone and sound, and stream your screen. This needs your own free Discord app once, and AirDeck guides you through it.
- **Appearance:** your own colors, pictures, and GIFs, for the whole deck or single buttons. Portrait and landscape each have their own arrangement.
- **Safety prompt:** AirDeck asks before a button ends a game or a stream.
- **Editing:** on the PC with the mouse, for example by dragging something from the list onto the deck, or right on the phone. Editing on the phone can be turned off in the settings, which also stops switching profiles there.
- **PC window:** your own background with a color, picture, or GIF, transparent bars, and zoom with the mouse wheel.
- **Language:** English or German. Switch on the PC in **Settings**, on the phone under **Edit**, or by right-clicking the icon next to the clock. New installations follow the language of Windows.

![AirDeck on the PC: the menu on the left, the deck in the middle, programs and websites to add on the right](bilder/pc-en.jpg)

## Security

- Only paired devices can trigger anything. Pairing only works while the pairing window is open on the PC.
- The phone can only choose programs and games that the PC found itself or that you added on the PC, plus web addresses, fixed folders, and fixed commands.
- The connection on your home network is not encrypted. Don't use it on other people's Wi-Fi.
- AirDeck loads its font from Google Fonts, on the phone too, and fetches website icons once, directly from each site, including those suggested in the list on the PC. If you connect Discord, it also talks to Discord. To look for updates, it asks this GitHub page.

## Files

Layouts, paired devices, GIFs (up to 50, 20 MB each), and error messages are in `%APPDATA%\AirDeck`.

## Building

Windows 11 comes with everything you need, so there is nothing to install:

```powershell
.\build.cmd
```

This builds the program and the setup from `src`, `web`, and `setup` into the `fertig` folder.

## Legal

AirDeck is a private project and is not affiliated with Elgato, Discord, or Microsoft. Stream Deck is a product of Elgato. All other names and trademarks belong to their owners.

All rights reserved, see [LICENSE](LICENSE). You may use the program free of charge, but not copy, distribute, or sell it.
