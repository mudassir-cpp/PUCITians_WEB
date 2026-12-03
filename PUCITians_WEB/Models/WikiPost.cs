using System.ComponentModel.DataAnnotations;

namespace PUCITians_WEB.Models;

public enum WikiStatus
{
    Pending = 0,
    Approved = 1,
    Rejected = 2
}

public class WikiPost
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    [Required, MaxLength(4000)]
    public string Body { get; set; } = "";

    [Required]
    public string AuthorId { get; set; } = "";

    public ApplicationUser? Author { get; set; }

    public WikiStatus Status { get; set; } = WikiStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? ReviewedAt { get; set; }
}
