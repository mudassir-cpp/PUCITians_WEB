namespace PUCITians_WEB.Services;

public interface ICampusClock
{
    DateTime UtcNow { get; }
}

public sealed class CampusClock : ICampusClock
{
    public DateTime UtcNow => DateTime.UtcNow;
}
