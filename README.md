# PMTool_API

ASP.NET Core Backend fuer das PM-Tool.

## Stack

- ASP.NET Core 8
- Entity Framework Core
- SQL Server / SQLite / PostgreSQL Support
- JWT Auth
- Swagger

## Lokal starten

1. Restore:

```bash
dotnet restore
```

2. Starten:

```bash
dotnet run
```

Lokal wird SQLite genutzt, eingestellt in `appsettings.Development.json`.

## Production

Zugangsdaten stehen nicht im Repository. Welche Einstellungen der Server braucht, steht in
[SERVER-EINSTELLUNGEN.md](SERVER-EINSTELLUNGEN.md), eine Vorlage in `appsettings.example.json`.

## MonsterASP Deployment

1. Release bauen:

```bash
dotnet publish -c Release -o ./publish
```

2. Dateien aus dem Publish-Ordner nach MonsterASP `wwwroot` hochladen
3. sicherstellen, dass `ASPNETCORE_ENVIRONMENT=Production` aktiv ist
4. `https://projektmanagement.runasp.net/health` pruefen
5. `https://projektmanagement.runasp.net/swagger` pruefen

## API Basis-URL

```text
https://projektmanagement.runasp.net/api/v1
```

## Wichtige Endpunkte

- `POST /api/v1/auth/login`
- `GET /api/v1/projects/portfolio`
- `GET /api/v1/projects/{id}`
- `GET /api/v1/projects/{id}/team`
- `GET /api/v1/projects/{id}/notes`
- `GET /api/v1/projects/{id}/lead-tasks`

## Passwort setzen

Es gibt kein Standardpasswort. Das Passwort eines Kontos setzt du mit:

```bash
dotnet run -- --set-password name@firma.de
```

Das neue Passwort wird danach verdeckt abgefragt.
