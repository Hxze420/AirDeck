# AirDeck

Ein Stream Deck auf dem Handy oder Tablet: Programme, Spiele und Webseiten am Windows-PC per Tipp starten.

- Mehrere Layouts und Profile, auf Wunsch mit automatischem Wechsel (zum Beispiel beim Spielen)
- Widgets für Uhrzeit, Musik, PC-Leistung, Lautstärke und GIFs
- Discord: Mikro, Sound und Bildschirm streamen
- Sicherheitsfrage, bevor eine Taste ein Spiel oder einen Stream beendet
- Eigene Farben, Bilder und GIFs als Hintergrund
- Alles am PC und am Handy einstellbar

**Installieren:** `AirDeck-Setup.exe` starten. Fragt Windows beim ersten Start nach der Firewall, auf „Zulassen“ klicken, sonst erreicht das Handy den PC nicht.

**Benutzen:** AirDeck über das Startmenü öffnen. Schließt du das Fenster, läuft es neben der Uhr weiter. Beenden: Rechtsklick auf das Symbol.

**Handy koppeln:** Im Programm oben rechts auf „Handy koppeln“ klicken und den QR-Code mit der Handy-Kamera scannen. Handy und PC müssen im selben Netzwerk sein.

**Aktualisieren:** Neues Setup einfach darüber installieren, die Einstellungen bleiben. Das gilt auch für alte Versionen, die noch Handy-Deck hießen.

**Entfernen:** Windows-Einstellungen, Apps, AirDeck.

## Sicherheit
- Nur gekoppelte Handys dürfen etwas auslösen. Koppeln geht nur, solange das Pop-up „Handy koppeln“ am PC offen ist.
- Das Handy kann nur Programme und Spiele wählen, die der PC selbst gefunden hat, dazu Webadressen, feste Ordner und feste Befehle.
- Die Verbindung ist im Heimnetz unverschlüsselt. Nicht in fremden WLANs verwenden.

## Dateien
- `%APPDATA%\AirDeck`: Layouts, gekoppelte Handys, GIFs (höchstens 50 mit je 20 MB) und Fehlermeldungen.
- `build.cmd`: baut Programm und Setup aus `src`, `web` und `setup` in den Ordner `fertig`.
