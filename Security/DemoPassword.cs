using System.Security.Cryptography;
using System.Text;

namespace PmTool.Api.Security;

/// <summary>
/// Frühere Versionen haben alle Konten bei jedem Start auf ein öffentlich bekanntes Demo-Passwort gesetzt.
/// Konten, die es noch tragen, dürfen sich außerhalb von Development nicht damit anmelden.
/// </summary>
public static class DemoPassword
{
    private const string Sha256 = "0ead2060b65992dca4769af601a1b3a35ef38cfad2c2c465bb160ea764157c5d";

    public static bool Matches(string? password) =>
        password is not null
        && Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password))).Equals(Sha256, StringComparison.OrdinalIgnoreCase);
}
