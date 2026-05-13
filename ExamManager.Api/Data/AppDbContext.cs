using ExamManager.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ExamManager.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Exam> Exams => Set<Exam>();
}
