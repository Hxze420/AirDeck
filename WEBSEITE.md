# Änderungen für die Webseite

Hier steht, was auf https://airdeck.nilszh.de noch fehlt. Die Webseite liegt in einem eigenen Repo, das nur nilszh ändern kann.

**Webseite ist auf dem Stand von:** 1.19.0

## Offen

### 1.20.1: Bearbeiten am Handy ausschaltbar

- **Art:** neu
- **Was ist anders:** In den Einstellungen am PC lässt sich das Bearbeiten am Handy ausschalten. Dann fehlt dort der Knopf „Bearbeiten“, und der PC nimmt von gekoppelten Geräten keine Änderungen an Tasten, Layouts und Bildern an. Auch das Profil lässt sich dann nur am PC wechseln (seit 1.20.1).
- **Stelle auf der Webseite:** Gut zu wissen
- **Text Deutsch:** Auf Wunsch lassen sich Tasten und Profile nur am PC ändern.
- **Text Englisch:** If you like, buttons and profiles can only be changed on the PC.
- **Bild:** keins

### 1.20.0: neues PC-Fenster

- **Art:** geändert
- **Was ist anders:** Das Fenster am PC ist komplett neu. Links ist das Menü, in der Mitte das Deck in Handyform, rechts eine Liste mit Programmen, Spielen und Webseiten samt ihren echten Symbolen. Tasten legt man durch Ziehen oder Klicken aufs Deck, Änderungen lassen sich rückgängig machen.
- **Stelle auf der Webseite:** Startbereich und Funktionen
- **Text Deutsch:** Richte dein Deck am PC mit der Maus ein: Programme, Spiele und Webseiten einfach aus der Liste aufs Deck ziehen.
- **Text Englisch:** Set up your deck on the PC with the mouse: just drag programs, games, and websites from the list onto the deck.
- **Bild:** `bilder/pc.jpg` und `bilder/pc-en.jpg`

### 1.20.0: „Handy koppeln“ und Sprache an neuer Stelle

- **Art:** geändert
- **Was ist anders:** „Handy koppeln“ steht jetzt links unten statt oben rechts. Die Sprache stellt man am PC in den Einstellungen um, den Knopf „DE EN“ oben im Fenster gibt es nicht mehr.
- **Stelle auf der Webseite:** Einrichten und Gut zu wissen
- **Text Deutsch:** Klick in AirDeck links unten auf „Handy koppeln“ und scanne den QR-Code mit der Handy-Kamera.
- **Text Englisch:** In AirDeck, click “Pair phone” in the lower left and scan the QR code with your phone's camera.
- **Bild:** keins

### 1.20.0: eigener Hintergrund für das PC-Fenster

- **Art:** neu
- **Was ist anders:** Hinter dem Handy lässt sich eine Farbe, ein Verlauf, ein Bild oder ein GIF anzeigen, mit Zoom und Ausschnitt. Menü, obere Leiste und rechte Seite lassen sich durchsichtig machen.
- **Stelle auf der Webseite:** Funktionen
- **Text Deutsch:** Gib dem Fenster am PC deinen eigenen Look: mit Farbe, Bild oder GIF im Hintergrund und durchsichtigen Leisten.
- **Text Englisch:** Give the window on your PC your own look, with a color, picture, or GIF in the background and transparent bars.
- **Bild:** keins

### 1.20.0: Symbole von Webseiten

- **Art:** geändert
- **Was ist anders:** AirDeck holt die Symbole der vorgeschlagenen Webseiten (zum Beispiel YouTube und Twitch) schon, wenn sie in der Liste am PC zu sehen sind, nicht erst, wenn eine Taste angelegt ist. Es fragt jede Seite nur einmal und speichert das Symbol am PC. Symbole von Spielen kommen vom eigenen PC, ohne Internet.
- **Stelle auf der Webseite:** Datenschutz
- **Text Deutsch:** Symbole von Webseiten lädt AirDeck einmal direkt von der jeweiligen Seite, auch für die Vorschläge in der Liste am PC.
- **Text Englisch:** AirDeck fetches website icons once, directly from each site, including those suggested in the list on the PC.
- **Bild:** keins

## So kommt ein Eintrag dazu

Im selben Commit wie die Änderung am Programm, neueste Version oben. Steht unter „Offen“ noch „Zurzeit nichts.“, das dabei entfernen. Jeder Eintrag muss ohne Nachfragen verständlich sein:

```markdown
### X.Y.Z: kurzer Titel

- **Art:** neu, geändert oder entfernt
- **Was ist anders:** was Nutzer davon merken, in ein bis drei Sätzen
- **Stelle auf der Webseite:** Startbereich, Funktionen, Einrichten, Gut zu wissen, Datenschutz oder „unklar“
- **Text Deutsch:** fertiger Vorschlag
- **Text Englisch:** fertiger Vorschlag
- **Bild:** Pfad in `bilder/`, falls sich das Aussehen geändert hat, sonst „keins“
```

Wird eine offene Änderung noch einmal geändert oder zurückgenommen, den vorhandenen Eintrag anpassen oder löschen.

## So wird ein Eintrag erledigt

Das macht nur nilszh: Änderung auf der Webseite einbauen und veröffentlichen, danach den Eintrag hier löschen und oben die Version anpassen. Ist nichts mehr offen, kommt dort „Zurzeit nichts.“ hin. Alte Einträge bleiben im Git-Verlauf.
