using System.ComponentModel.DataAnnotations;

namespace PUCITians_WEB.Models;

public class MarkEntry
{
    public int Id { get; set; }

    public int MarkColumnId { get; set; }
    public MarkColumn? MarkColumn { get; set; }

    [Required]
    public string StudentId { get; set; } = "";

    public ApplicationUser? Student { get; set; }

    public decimal Score { get; set; }
}
