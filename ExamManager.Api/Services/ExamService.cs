using ExamManager.Api.Data;
using ExamManager.Api.Dtos;
using ExamManager.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamManager.Api.Services;

public class ExamService : IExamService
{
    private readonly AppDbContext _db;

    public ExamService(AppDbContext db) => _db = db;

    public async Task<IReadOnlyList<ExamDto>> ListAsync(CancellationToken ct = default)
    {
        var exams = await _db.Exams.AsNoTracking()
            .OrderBy(e => e.CreatedAt).ThenBy(e => e.Id)
            .ToListAsync(ct);
        return IExamService.AssignRunningNumbers(exams);
    }

    public async Task<ExamDto> CreateAsync(ExamCreateDto dto, CancellationToken ct = default)
    {
        var exam = new Exam
        {
            Subject = dto.Subject.Trim(),
            Question = dto.Question.Trim(),
            ChoiceA = dto.ChoiceA.Trim(),
            ChoiceB = dto.ChoiceB.Trim(),
            ChoiceC = dto.ChoiceC.Trim(),
            ChoiceD = dto.ChoiceD.Trim(),
            CorrectAnswer = dto.CorrectAnswer.ToUpperInvariant(),
            CreatedAt = DateTime.UtcNow,
        };
        _db.Exams.Add(exam);
        await _db.SaveChangesAsync(ct);

        var all = await _db.Exams.AsNoTracking()
            .OrderBy(e => e.CreatedAt).ThenBy(e => e.Id).ToListAsync(ct);
        var ordered = IExamService.AssignRunningNumbers(all);
        return ordered.First(d => d.Id == exam.Id);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var exam = await _db.Exams.FindAsync(new object[] { id }, ct);
        if (exam is null) return false;
        _db.Exams.Remove(exam);
        await _db.SaveChangesAsync(ct);
        return true;
    }
}
