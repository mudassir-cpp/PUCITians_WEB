using System.Text.RegularExpressions;

namespace PUCITians_WEB.Services;

public readonly record struct StudentRoll(string Program, int Batch, string Section, string Number)
{
    public string Label => $"B{Program} F{Batch:00} {(Section == "A" ? "Afternoon" : "Morning")}";
}

public static class RollNumber
{
    private static readonly Regex Pattern = new(
        @"^B(SE|IT|CS|AI|SAI)F(23|24|25|26)([MA])(\d{1,4})$",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    public static bool TryParse(string? value, out StudentRoll roll)
    {
        roll = default;
        if (string.IsNullOrWhiteSpace(value))
            return false;

        var text = value.Trim();
        var at = text.IndexOf('@');
        if (at > 0)
            text = text[..at];

        var match = Pattern.Match(text.Replace(" ", ""));
        if (!match.Success)
            return false;

        var program = match.Groups[1].Value.ToUpperInvariant();
        if (program == "SAI")
            program = "AI";

        roll = new StudentRoll(
            program,
            int.Parse(match.Groups[2].Value),
            match.Groups[3].Value.ToUpperInvariant(),
            match.Groups[4].Value);
        return true;
    }

    public static bool TryParse(string? rollNumber, string? email, out StudentRoll roll)
    {
        return TryParse(rollNumber, out roll) || TryParse(email, out roll);
    }
}
