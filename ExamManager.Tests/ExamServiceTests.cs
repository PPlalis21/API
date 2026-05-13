using ExamManager.Api.Data;
using ExamManager.Api.Dtos;
using ExamManager.Api.Models;
using ExamManager.Api.Services;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ExamManager.Tests;

public class ExamServiceTests
{
    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"db-{Guid.NewGuid()}")
            .Options;
        return new AppDbContext(options);
    }

    private static ExamCreateDto SampleCreateDto(string subject = "Math") => new()
    {
        Subject = subject,
        Question = "1 + 1 = ?",
        ChoiceA = "1",
        ChoiceB = "2",
        ChoiceC = "3",
        ChoiceD = "4",
        CorrectAnswer = "B",
    };

    [Fact]
    public async Task ListAsync_ReturnsEmpty_WhenNoExams()
    {
        await using var db = CreateDb();
        var service = new ExamService(db);

        var result = await service.ListAsync();

        result.Should().BeEmpty();
    }

    [Fact]
    public async Task CreateAsync_AddsExam_AndReturnsRunningNumber()
    {
        await using var db = CreateDb();
        var service = new ExamService(db);

        var first = await service.CreateAsync(SampleCreateDto("Math"));
        var second = await service.CreateAsync(SampleCreateDto("Science"));

        first.Number.Should().Be(1);
        second.Number.Should().Be(2);
        (await db.Exams.CountAsync()).Should().Be(2);
    }

    [Fact]
    public async Task ListAsync_AssignsSequentialRunningNumbers()
    {
        await using var db = CreateDb();
        var service = new ExamService(db);
        await service.CreateAsync(SampleCreateDto("S1"));
        await service.CreateAsync(SampleCreateDto("S2"));
        await service.CreateAsync(SampleCreateDto("S3"));

        var list = await service.ListAsync();

        list.Should().HaveCount(3);
        list.Select(e => e.Number).Should().ContainInOrder(1, 2, 3);
        list.Select(e => e.Subject).Should().ContainInOrder("S1", "S2", "S3");
    }

    [Fact]
    public async Task DeleteAsync_ReturnsTrue_WhenExamExists()
    {
        await using var db = CreateDb();
        var service = new ExamService(db);
        var created = await service.CreateAsync(SampleCreateDto());

        var deleted = await service.DeleteAsync(created.Id);

        deleted.Should().BeTrue();
        (await db.Exams.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenExamMissing()
    {
        await using var db = CreateDb();
        var service = new ExamService(db);

        var deleted = await service.DeleteAsync(9999);

        deleted.Should().BeFalse();
    }

    // Spec scenario: with exams 1, 2, 3 -> delete #2 -> previously #3 becomes #2
    [Fact]
    public async Task DeleteThenList_RenumbersRunningNumbers()
    {
        await using var db = CreateDb();
        var service = new ExamService(db);
        var e1 = await service.CreateAsync(SampleCreateDto("S1"));
        var e2 = await service.CreateAsync(SampleCreateDto("S2"));
        var e3 = await service.CreateAsync(SampleCreateDto("S3"));

        await service.DeleteAsync(e2.Id);

        var list = await service.ListAsync();
        list.Should().HaveCount(2);
        list[0].Id.Should().Be(e1.Id);
        list[0].Number.Should().Be(1);
        list[1].Id.Should().Be(e3.Id);
        list[1].Number.Should().Be(2);
    }

    [Fact]
    public void AssignRunningNumbers_OrdersByCreatedAtThenId()
    {
        var now = DateTime.UtcNow;
        var exams = new[]
        {
            new Exam { Id = 10, Subject = "B", CreatedAt = now.AddMinutes(1) },
            new Exam { Id = 5,  Subject = "A", CreatedAt = now },
            new Exam { Id = 7,  Subject = "C", CreatedAt = now.AddMinutes(2) },
        };

        var result = IExamService.AssignRunningNumbers(exams);

        result.Select(r => r.Subject).Should().ContainInOrder("A", "B", "C");
        result.Select(r => r.Number).Should().ContainInOrder(1, 2, 3);
    }

    [Fact]
    public async Task CreateAsync_TrimsWhitespace_AndUppercasesAnswer()
    {
        await using var db = CreateDb();
        var service = new ExamService(db);
        var dto = SampleCreateDto();
        dto.Subject = "  Math  ";
        dto.CorrectAnswer = "b";

        var created = await service.CreateAsync(dto);

        created.Subject.Should().Be("Math");
        created.CorrectAnswer.Should().Be("B");
    }
}
