# Änderungen für die Webseite

Hier steht, was auf https://airdeck.nilszh.de noch fehlt. Die Webseite liegt in einem eigenen Repo, das nur nilszh ändern kann.

**Webseite ist auf dem Stand von:** 1.18.0, bis auf die offenen Einträge

## Offen

### 1.17.0: Sicherheitsfrage vor dem Beenden

- **Art:** neu
- **Was ist anders:** AirDeck fragt nach, bevor eine Taste ein Spiel oder einen Discord-Stream beendet. So geht durch einen falschen Tipp nichts verloren.
- **Stelle auf der Webseite:** Funktionen, bei „Alles mit einem Tipp starten“
- **Text Deutsch:** Bevor eine Taste ein Spiel oder einen Stream beendet, fragt AirDeck nach.
- **Text Englisch:** AirDeck asks before a button ends a game or a stream.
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
