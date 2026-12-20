namespace PUCITians_WEB.Services;

public interface IInviteCodeService
{
    string Create(string title);
}

public class InviteCodeService : IInviteCodeService
{
    public string Create(string title)
    {
        var prefix = new string(title.Where(char.IsLetterOrDigit).Take(3).ToArray()).ToUpperInvariant();
        if (prefix.Length < 3)
            prefix = "CLS";
        return $"{prefix}{Random.Shared.Next(1000, 9999)}";
    }
}
