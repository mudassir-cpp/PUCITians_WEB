using System.ComponentModel.DataAnnotations;

namespace PUCITians_WEB.Models;

public class MarkColumn
{
    public int Id { get; set; }

    public int CourseClassId { get; set; }
    public CourseClass? CourseClass { get; set; }

    [Required, MaxLength(120)]
    public string Name { get; set; } = "";

    public bool VisibleToStudents { get; set; } = true;

    public ICollection<MarkEntry> Entries { get; set; } = new List<MarkEntry>();
}
