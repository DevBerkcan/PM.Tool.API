# Server-Einstellungen: PM.Tool.API

Zugangsdaten stehen nicht im Repository. Der Server bekommt sie zur Laufzeit, entweder als
**Umgebungsvariable** oder über eine Datei **`appsettings.Production.json`** im Programmordner auf dem Server
(neben der DLL). Umgebungsvariablen haben Vorrang. Als Vorlage dient `appsettings.example.json`.

| Einstellung | Umgebungsvariable | Pflicht | Bedeutung |
|---|---|---|---|
| `DatabaseProvider` | `DatabaseProvider` | ja | `sqlserver` |
| `ConnectionStrings:Default` | `ConnectionStrings__Default` | ja | Datenbank-Verbindung |
| `Jwt:Secret` | `Jwt__Secret` | ja | Neuer zufälliger Schlüssel für Logins, mindestens 32 Zeichen |
| `EntraId:ClientId` | `EntraId__ClientId` | nein (ohne Meldung) | Microsoft-Anmeldung, vorhandenen Wert übernehmen |
| `EntraId:TenantId` | `EntraId__TenantId` | nein (ohne Meldung) | Microsoft-Anmeldung, vorhandenen Wert übernehmen |

- **Pflicht = ja:** Fehlt der Wert, startet die Anwendung nicht. Der Grund steht im Log, ohne den Wert selbst.
- **Pflicht = nein:** Die Anwendung startet und meldet die fehlende Einstellung als Fehler im Log.
- Der Platzhalter `BITTE_SETZEN` zählt als nicht gesetzt.
- In `Development` wird nicht geprüft.

## Reihenfolge

1. **Vor dem Mergen** die `appsettings.Production.json` vom Server sichern. Ein `git pull` löscht die lokale Kopie, weil Git
   die Datei nicht mehr verfolgt. Die Abschnitte `EntraId` und `Logging` weiter verwenden.
2. Datenbank-Passwort beim Anbieter ändern und auf dem Server eintragen.
3. Neues `Jwt:Secret` auf dem Server eintragen.
4. Neue Version veröffentlichen, dann `/health` und die Anmeldung prüfen.
5. **Für jedes Konto, das sich mit Passwort anmeldet, ein eigenes Passwort setzen** (siehe unten).

Einen neuen Schlüssel erzeugst du zum Beispiel mit:

```bash
openssl rand -base64 48
```

## Passwörter der Benutzer

Die Anwendung setzt beim Start keine Passwörter mehr. Das frühere Demo-Passwort wird außerhalb von `Development`
bei der Anmeldung abgelehnt. Ein neues Passwort setzt du auf deinem Rechner, mit der Verbindung zur Server-Datenbank
in den Umgebungsvariablen `DatabaseProvider`, `ConnectionStrings__Default` und `Jwt__Secret`:

```bash
dotnet run --no-launch-profile -- --set-password name@firma.de
```

Das Passwort wird verdeckt abgefragt. Die Microsoft-Anmeldung ist davon nicht betroffen.

## Hinweise

- Mit einem neuen `Jwt:Secret` müssen sich alle einmal neu anmelden.
- Beim Setzen eines Passworts läuft wie bei jedem Start auch die Datenbank-Initialisierung.
- Vergib alle Zugangsdaten neu und übernimm keine früher verwendeten Werte.
- Trag echte Werte nie in eine Datei ein, die Git verfolgt. `appsettings.Production.json` ist in `.gitignore` eingetragen.
