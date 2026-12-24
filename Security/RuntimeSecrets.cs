using System.Security.Cryptography;
using System.Text;

namespace PmTool.Api.Security;

/// <summary>
/// Prüft beim Start, ob alle geheimen Einstellungen zur Laufzeit gesetzt sind. Zugangsdaten gehören nie in
/// das Repository. Meldungen nennen nur die Namen der Einstellungen, nie deren Werte.
/// </summary>
public static class RuntimeSecrets
{
    /// <summary>Platzhalter aus den Beispieldateien. Gilt als "nicht gesetzt".</summary>
    private const string Placeholder = "BITTE_SETZEN";
    private const int MinJwtSecretBytes = 32;

    /// <summary>Ohne diese Werte startet die Anwendung außerhalb von Development nicht.</summary>
    private static readonly string[] Required =
    [
        "DatabaseProvider",
        "ConnectionStrings:Default",
        "Jwt:Secret",
    ];

    public static void EnsureRuntimeSecrets(this WebApplicationBuilder builder)
    {
        var config = builder.Configuration;

        // Lokale Entwicklung: zufälliger Schlüssel pro Start statt eines fest hinterlegten Werts.
        if (builder.Environment.IsDevelopment() && string.IsNullOrWhiteSpace(config["Jwt:Secret"]))
            config["Jwt:Secret"] = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));

        if (builder.Environment.IsDevelopment())
            return;

        var problems = Required
            .Where(key => !IsSet(config[key]))
            .Select(key => $"{key} (Umgebungsvariable {ToEnvironmentVariable(key)})")
            .ToList();

        var jwtSecret = config["Jwt:Secret"];
        if (IsSet(jwtSecret) && Encoding.UTF8.GetByteCount(jwtSecret!) < MinJwtSecretBytes)
            problems.Add($"Jwt:Secret (muss mindestens {MinJwtSecretBytes} Bytes lang sein)");

        if (problems.Count > 0)
            throw new InvalidOperationException(
                "Start abgebrochen, diese Einstellungen fehlen oder sind ungültig: " + string.Join(", ", problems)
                + ". Siehe SERVER-EINSTELLUNGEN.md.");
    }

    private static bool IsSet(string? value) =>
        !string.IsNullOrWhiteSpace(value) && !value.Contains(Placeholder, StringComparison.OrdinalIgnoreCase);

    private static string ToEnvironmentVariable(string key) => key.Replace(":", "__");
}
