using System.ComponentModel.DataAnnotations;

namespace ExamManager.Api.Dtos;

public record ExamDto(
    int Number,
    int Id,
    string Subject,
    string Question,
    string ChoiceA,
    string ChoiceB,
    string ChoiceC,
    string ChoiceD,
    string CorrectAnswer,
    DateTime CreatedAt
);

public class ExamCreateDto
{
    [Required, MaxLength(150)] public string Subject { get; set; } = string.Empty;
    [Required, MaxLength(2000)] public string Question { get; set; } = string.Empty;
    [Required, MaxLength(500)] public string ChoiceA { get; set; } = string.Empty;
    [Required, MaxLength(500)] public string ChoiceB { get; set; } = string.Empty;
    [Required, MaxLength(500)] public string ChoiceC { get; set; } = string.Empty;
    [Required, MaxLength(500)] public string ChoiceD { get; set; } = string.Empty;
    [Required, RegularExpression("^[ABCD]$", ErrorMessage = "CorrectAnswer must be A, B, C, or D")]
    public string CorrectAnswer { get; set; } = "A";
}
