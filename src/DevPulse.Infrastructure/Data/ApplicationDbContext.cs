using DevPulse.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DevPulse.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<Experience> Experiences => Set<Experience>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
    public DbSet<SiteVisit> SiteVisits => Set<SiteVisit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Username).IsUnique();
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Username).HasMaxLength(50).IsRequired();
            entity.Property(u => u.Email).HasMaxLength(100).IsRequired();
            entity.Property(u => u.PasswordHash).HasMaxLength(256).IsRequired();
            entity.Property(u => u.Role).HasMaxLength(20).IsRequired();
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.Property(p => p.Title).HasMaxLength(150).IsRequired();
            entity.Property(p => p.Description).HasMaxLength(500).IsRequired();
            entity.Property(p => p.Technologies).HasMaxLength(300).IsRequired();
            entity.Property(p => p.Category).HasMaxLength(50).IsRequired();
            entity.Property(p => p.GitHubUrl).HasMaxLength(300);
            entity.Property(p => p.LiveUrl).HasMaxLength(300);
            entity.Property(p => p.ImageUrl).HasMaxLength(300);
            entity.HasIndex(p => p.DisplayOrder);
            entity.HasIndex(p => p.IsPublished);
        });

        modelBuilder.Entity<Skill>(entity =>
        {
            entity.Property(s => s.Name).HasMaxLength(100).IsRequired();
            entity.Property(s => s.Category).HasMaxLength(50).IsRequired();
            entity.Property(s => s.IconClass).HasMaxLength(50);
            entity.HasIndex(s => s.Category);
        });

        modelBuilder.Entity<Experience>(entity =>
        {
            entity.Property(e => e.Company).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Role).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(1000).IsRequired();
        });

        modelBuilder.Entity<ContactMessage>(entity =>
        {
            entity.Property(c => c.Name).HasMaxLength(100).IsRequired();
            entity.Property(c => c.Email).HasMaxLength(100).IsRequired();
            entity.Property(c => c.Subject).HasMaxLength(200).IsRequired();
            entity.Property(c => c.Message).HasMaxLength(2000).IsRequired();
            entity.HasIndex(c => c.IsRead);
        });

        modelBuilder.Entity<SiteVisit>(entity =>
        {
            entity.Property(v => v.PagePath).HasMaxLength(300).IsRequired();
            entity.HasIndex(v => v.VisitedAt);
        });
    }
}
