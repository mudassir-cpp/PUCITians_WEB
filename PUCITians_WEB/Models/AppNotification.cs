using System.ComponentModel.DataAnnotations;

namespace PUCITians_WEB.Models;

public class AppNotification
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = "";

    public ApplicationUser? User { get; set; }

    [Required, MaxLength(500)]
    public string Message { get; set; } = "";

    [MaxLength(200)]
    public string? Link { get; set; }

    public bool IsRead { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
