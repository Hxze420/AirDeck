# Änderungen für die Webseite

Hier steht, was auf https://airdeck.nilszh.de noch fehlt. Die Webseite liegt in einem eigenen Repo, das nur nilszh ändern kann.

**Webseite ist auf dem Stand von:** 1.18.0

## Offen

### 1.19.0: AirDeck auf Englisch

- **Art:** neu
- **Was ist anders:** Programm, Handy-Ansicht und Setup gibt es jetzt auf Deutsch und Englisch. Umschalten geht mit dem Knopf „DE EN“ oben im PC-Fenster, am Handy unter „Bearbeiten“, per Rechtsklick auf das Symbol neben der Uhr und im Setup. Die Wahl gilt für den PC und alle gekoppelten Geräte. Neue Installationen richten sich nach der Sprache von Windows, vorhandene bleiben Deutsch.
- **Stelle auf der Webseite:** Funktionen und Einrichten. Steht auf der englischen Seite, dass das Programm nur Deutsch ist, muss das weg. Die Knöpfe heißen auf Englisch „Pair phone“ (Handy koppeln) und „Check for updates“ (Nach Updates suchen).
- **Text Deutsch:** Deutsch oder Englisch: AirDeck spricht beide Sprachen. Du wechselst mit einem Klick, am PC oder am Handy.
- **Text Englisch:** English or German: AirDeck speaks both. Switch with one click, on the PC or on your phone.
- **Bild:** keins. `bilder/pc.jpg` zeigt noch das Fenster ohne den Knopf „DE EN“.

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
