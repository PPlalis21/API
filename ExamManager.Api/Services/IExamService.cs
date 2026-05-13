using ExamManager.Api.Dtos;
using ExamManager.Api.Models;

namespace ExamManager.Api.Services;

public interface IExamService
{
    Task<IReadOnlyList<ExamDto>> ListAsync(CancellationToken ct = default);
    Task<ExamDto> CreateAsync(ExamCreateDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);

    static IReadOnlyList<ExamDto> AssignRunningNumbers(IEnumerable<Exam> exams)
    {
        return exams
            .OrderBy(e => e.CreatedAt)
            .ThenBy(e => e.Id)
            .Select((e, idx) => new ExamDto(
                idx + 1,
                e.Id,
                e.Subject,
                e.Question,
                e.ChoiceA,
                e.ChoiceB,
                e.ChoiceC,
                e.ChoiceD,
                e.CorrectAnswer,
                e.CreatedAt))
            .ToList();
    }
}
