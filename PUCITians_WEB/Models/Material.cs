using System.ComponentModel.DataAnnotations;

namespace PUCITians_WEB.Models;

public class Material
{
    public int Id { get; set; }

    public int CourseClassId { get; set; }
    public CourseClass? CourseClass { get; set; }

    [MaxLength(40)]
    public string Code { get; set; } = "";

    [Required, MaxLength(200)]
    public string Title { get; set; } = "";

    [Required, MaxLength(500)]
    public string Url { get; set; } = "";

    [Required, MaxLength(40)]
    public string Kind { get; set; } = "Slides";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [MaxLength(260)]
    public string StoredPath { get; set; } = "";
}
