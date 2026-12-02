using CyberAcademy.Domain;
using Microsoft.EntityFrameworkCore;

namespace CyberAcademy.Infrastructure.Persistence;

public sealed class AcademyDbContext(DbContextOptions<AcademyDbContext> options) : DbContext(options)
{
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<Module> Modules => Set<Module>();
    public DbSet<ModuleStep> Steps => Set<ModuleStep>();
    public DbSet<UserProgress> Progress => Set<UserProgress>();
    public DbSet<SkillAssessment> SkillAssessments => Set<SkillAssessment>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Skill>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Name).HasMaxLength(200);
        });

        b.Entity<Module>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).HasMaxLength(200);
            e.HasMany(x => x.Steps).WithOne().HasForeignKey(s => s.ModuleId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<ModuleStep>(e =>
        {
            e.HasKey(x => x.Id);
            e.Property(x => x.Title).HasMaxLength(300);
            e.Property(x => x.Url).HasMaxLength(500);
            e.Property(x => x.Kind).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.Platform).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.Difficulty).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.SyncMode).HasConversion<string>().HasMaxLength(40);
            e.PrimitiveCollection(x => x.SkillIds);
        });

        b.Entity<SkillAssessment>(e =>
        {
            e.HasKey(x => x.SkillId);
            e.Property(x => x.SkillId).HasMaxLength(100);
        });

        b.Entity<UserProgress>(e =>
        {
            e.HasKey(x => x.StepId);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.Source).HasConversion<string>().HasMaxLength(30);
            e.Property(x => x.Notes).HasMaxLength(2000);
            e.HasOne<ModuleStep>().WithMany().HasForeignKey(p => p.StepId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
