using Microsoft.EntityFrameworkCore;
using FeedbackSpark.Core.Entities;

namespace FeedbackSpark.Data;

public class FeedbackSparkDbContext : DbContext
{
    public FeedbackSparkDbContext(DbContextOptions<FeedbackSparkDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Form> Forms { get; set; }
    public DbSet<FeedbackEntry> FeedbackEntries { get; set; }
    public DbSet<TeamMember> TeamMembers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.PlanType).HasConversion<int>();
        });

        // Form configuration
        modelBuilder.Entity<Form>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.PublicId).IsUnique();
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.PublicId).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Settings).HasColumnType("jsonb");
            
            entity.HasOne(e => e.User)
                  .WithMany(e => e.Forms)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // FeedbackEntry configuration
        modelBuilder.Entity<FeedbackEntry>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Rating).IsRequired();
            entity.Property(e => e.Message).HasMaxLength(2000);
            entity.Property(e => e.UserEmail).HasMaxLength(255);
            entity.Property(e => e.Metadata).HasColumnType("jsonb");
            
            entity.HasOne(e => e.Form)
                  .WithMany(e => e.FeedbackEntries)
                  .HasForeignKey(e => e.FormId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        // TeamMember configuration
        modelBuilder.Entity<TeamMember>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Role).HasConversion<int>();
            
            entity.HasOne(e => e.User)
                  .WithMany(e => e.TeamMembers)
                  .HasForeignKey(e => e.UserId)
                  .OnDelete(DeleteBehavior.Restrict);
                  
            entity.HasOne(e => e.TeamOwner)
                  .WithMany(e => e.OwnedTeams)
                  .HasForeignKey(e => e.TeamOwnerId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
