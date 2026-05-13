using System.ComponentModel.DataAnnotations;

namespace ExamManager.Api.Models;

public class Exam
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Subject { get; set; } = string.Empty;

    [Required, MaxLength(2000)]
    public string Question { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string ChoiceA { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string ChoiceB { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string ChoiceC { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string ChoiceD { get; set; } = string.Empty;

    [Required, RegularExpression("^[ABCD]$")]
    public string CorrectAnswer { get; set; } = "A";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
