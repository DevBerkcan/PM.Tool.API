using Microsoft.EntityFrameworkCore;
using PmTool.Api.Models;

namespace PmTool.Api.Security;

/// <summary>
/// Setzt das Passwort eines einzelnen Kontos: dotnet run -- --set-password name@firma.de
/// Das neue Passwort wird über die Standardeingabe gelesen und nie als Argument übergeben oder ausgegeben.
/// </summary>
public static class SetPasswordCommand
{
    private const string Argument = "--set-password";
    private const int MinLength = 12;
    private const int MaxBytes = 72; // bcrypt wertet nur die ersten 72 Bytes aus

    public static bool IsRequested(string[] args) => args.Contains(Argument);

    public static async Task<int> RunAsync(string[] args, AppDbContext db)
    {
        var email = args.SkipWhile(arg => arg != Argument).Skip(1).FirstOrDefault();
        if (string.IsNullOrWhiteSpace(email))
            return Fail($"Aufruf: {Argument} <E-Mail>");

        var user = await db.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user is null)
            return Fail("Kein Konto mit dieser E-Mail gefunden.");

        Console.Write("Neues Passwort: ");
        var password = ReadPassword();
        if (password.Length < MinLength || System.Text.Encoding.UTF8.GetByteCount(password) > MaxBytes)
            return Fail($"Das Passwort braucht mindestens {MinLength} Zeichen und höchstens {MaxBytes} Bytes.");

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
        user.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        Console.WriteLine("Passwort geändert.");
        return 0;
    }

    private static int Fail(string message)
    {
        Console.Error.WriteLine(message);
        return 1;
    }

    private static string ReadPassword()
    {
        if (Console.IsInputRedirected)
            return Console.ReadLine() ?? "";

        var input = new System.Text.StringBuilder();
        while (true)
        {
            var key = Console.ReadKey(intercept: true);
            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                return input.ToString();
            }

            if (key.Key == ConsoleKey.Backspace)
            {
                if (input.Length > 0) input.Length--;
            }
            else if (!char.IsControl(key.KeyChar))
            {
                input.Append(key.KeyChar);
            }
        }
    }
}
