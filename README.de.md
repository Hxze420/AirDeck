<div align="center">

<img src="bilder/logo.svg" width="112" height="112" alt="">

# AirDeck

[English](README.md) | **Deutsch**

[![Build](https://github.com/Hxze420/AirDeck/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/Hxze420/AirDeck/actions/workflows/build.yml)
[![Release](https://img.shields.io/github/v/release/Hxze420/AirDeck?label=release&color=0d9488)](https://github.com/Hxze420/AirDeck/releases/latest)
[![Downloads](https://img.shields.io/github/downloads/Hxze420/AirDeck/AirDeck-Setup.exe?label=downloads&color=8b5cf6)](https://github.com/Hxze420/AirDeck/releases)
[![Lizenz: alle Rechte vorbehalten](https://img.shields.io/badge/license-all%20rights%20reserved-64748b)](LICENSE)
[![Windows 11](https://img.shields.io/badge/Windows-11-0078d4)](#starten)
[![C#](https://img.shields.io/badge/C%23-.NET%20Framework%204.8-512bd4)](src)

[**Download**](https://github.com/Hxze420/AirDeck/releases/latest/download/AirDeck-Setup.exe) · [Alle Versionen](https://github.com/Hxze420/AirDeck/releases) · [**Webseite**](https://airdeck.nilszh.de/de) · [Fehler melden oder Idee vorschlagen](https://github.com/Hxze420/AirDeck/issues/new)

Macht dein Handy oder Tablet zum Tastenfeld für den Windows-PC, ähnlich wie ein Stream Deck: Programme, Spiele und Webseiten per Tipp starten. Kostenlos und ohne Konto. Auf Deutsch und Englisch.

</div>

---

![AirDeck im Querformat mit Tasten für Programme, PC-Leistung und Lautstärke](bilder/deck-quer.jpg)

## Starten

1. [`AirDeck-Setup.exe`](https://github.com/Hxze420/AirDeck/releases/latest/download/AirDeck-Setup.exe) laden und starten. Es installiert AirDeck für dein Benutzerkonto und braucht keine Administratorrechte.
2. Fragt Windows beim ersten Start nach der Firewall, klick auf „Zulassen“. Sonst erreicht das Handy den PC nicht.
3. Klick in AirDeck links unten auf **Handy koppeln** und scanne den QR-Code mit der Handy-Kamera. Handy und PC müssen im selben Netzwerk sein.
4. Am iPhone im Browser **Teilen → Zum Home-Bildschirm** wählen. So startet das Deck wie eine App.

Das Setup ist nicht signiert, deshalb kann Windows SmartScreen beim ersten Start warnen.

Schließt du das Fenster, läuft AirDeck neben der Uhr weiter. Beenden kannst du es dort mit einem Rechtsklick auf das Symbol.

**Aktualisieren:** Gibt es beim Öffnen eine neue Version, fragt AirDeck, ob es sie herunterladen soll. Selbst suchen: Rechtsklick auf das Symbol neben der Uhr, **Nach Updates suchen**. Von Version 1.17.0 oder älter, auch wenn sie noch Handy-Deck heißt, einmal das neue Setup darüber installieren. Die Einstellungen bleiben.

**Entfernen:** Windows-Einstellungen, Apps, AirDeck.

## Funktionen

- **Tasten:** Programme, Spiele von Steam und Epic Games, Webseiten, Ordner und Befehle wie „PC sperren“. Programme und Spiele findet AirDeck selbst. Läuft ein Programm schon, holt die Taste es nach vorne.
- **Abläufe:** Eine Taste führt bis zu zehn Schritte nacheinander aus.
- **Layouts:** bis zu acht, jedes mit mehreren Profilen. Auf Wunsch wechseln sie automatisch, zum Beispiel wenn ein Spiel läuft oder ein bestimmtes Programm vorne ist.
- **Widgets:** Uhrzeit, Musik, PC-Leistung, Lautstärke und GIFs. Werte zur Grafikkarte gibt es nur bei NVIDIA.
- **Discord:** Mikro und Sound umschalten und den Bildschirm streamen. Einmalig brauchst du dafür eine eigene kostenlose Discord-App, AirDeck führt dich durch.
- **Aussehen:** eigene Farben, Bilder und GIFs, für das ganze Deck oder einzelne Tasten. Hoch- und Querformat haben ihre eigene Anordnung.
- **Sicherheitsfrage:** AirDeck fragt nach, bevor eine Taste ein Spiel oder einen Stream beendet.
- **Bearbeiten:** am PC mit der Maus, zum Beispiel indem du etwas aus der Liste aufs Deck ziehst, oder direkt am Handy. Das Bearbeiten am Handy lässt sich in den Einstellungen ausschalten, dann wechselt man dort auch keine Profile mehr.
- **PC-Fenster:** eigener Hintergrund mit Farbe, Bild oder GIF, durchsichtige Leisten und Zoom mit dem Mausrad.
- **Sprache:** Deutsch oder Englisch. Umschalten am PC in den **Einstellungen**, am Handy unter **Bearbeiten** oder per Rechtsklick auf das Symbol neben der Uhr. Neue Installationen richten sich nach der Sprache von Windows.

![AirDeck am PC: links das Menü, in der Mitte das Deck, rechts Programme und Webseiten zum Hinzufügen](bilder/pc.jpg)

## Sicherheit

- Nur gekoppelte Geräte dürfen etwas auslösen. Koppeln geht nur, solange das Fenster „Handy koppeln“ am PC offen ist.
- Das Handy kann nur Programme und Spiele wählen, die der PC selbst gefunden hat oder die du am PC eingetragen hast, dazu Webadressen, feste Ordner und feste Befehle.
- Die Verbindung ist im Heimnetz unverschlüsselt. Nicht in fremden WLANs verwenden.
- Die Schrift lädt AirDeck von Google Fonts, auch am Handy. Symbole von Webseiten holt es einmal direkt von der jeweiligen Seite, auch für die Vorschläge in der Liste am PC. Verbindest du Discord, spricht es auch mit Discord. Für die Update-Suche fragt es diese GitHub-Seite ab.

## Dateien

Layouts, gekoppelte Geräte, GIFs (höchstens 50 mit je 20 MB) und Fehlermeldungen liegen in `%APPDATA%\AirDeck`.

## Bauen

Windows 11 bringt alles mit, du musst nichts installieren:

```powershell
.\build.cmd
```

Das baut Programm und Setup aus `src`, `web` und `setup` in den Ordner `fertig`.

## Rechtliches

AirDeck ist ein privates Projekt und gehört nicht zu Elgato, Discord oder Microsoft. Stream Deck ist ein Produkt von Elgato, die übrigen Namen und Marken gehören ihren Inhabern.

Alle Rechte vorbehalten, siehe [LICENSE](LICENSE) (auf Englisch). Du darfst das Programm kostenlos nutzen, aber nicht kopieren, weitergeben oder verkaufen.
