
using Microsoft.EntityFrameworkCore;
using System;
using System.Configuration;
using System.Windows;
using TypeLearn.Models;
using TypeLearnDesktopApp.Models;

namespace TypeLearnDesktopApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

        public DbSet<TypingSession> TypingSessions { get; set; }
        // Practice Library tables
        public DbSet<PracticeCategory> PracticeCategories { get; set; }

        public DbSet<Passage> Passages { get; set; }

        // Used by AuthService
        public AppDbContext()
        {
        }

        // Used by Entity Framework Core
        public AppDbContext(
            DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }



        public bool TestDatabaseConnection()
        {
            try
            {
                return Database.CanConnect();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return false;
            }
        }


        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionSetting =
                    ConfigurationManager.ConnectionStrings[
                        "TypeLearnConnection"];

                if (connectionSetting == null)
                {
                    throw new InvalidOperationException(
                        "TypeLearnConnection was not found in App.config.");
                }

                optionsBuilder.UseNpgsql(
                    connectionSetting.ConnectionString);
            }
        }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            // Existing User configuration
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("users");

                entity.HasKey(u => u.UserId);

                entity.Property(u => u.UserId)
                    .HasColumnName("user_id");

                entity.Property(u => u.FullName)
                    .HasColumnName("full_name");

                entity.Property(u => u.Email)
                    .HasColumnName("email");

                entity.Property(u => u.PasswordHash)
                    .HasColumnName("password_hash");

                entity.Property(u => u.CreatedAt)
                    .HasColumnName("created_at");
                entity.Property(u => u.SessionTimeoutMinutes)
                 .HasColumnName("session_timeout_minutes")
                 .HasDefaultValue(15)
                 .IsRequired();
            });

            // Practice Category configuration
            modelBuilder.Entity<PracticeCategory>(entity =>
            {
                entity.ToTable("practice_categories");

                entity.HasKey(c => c.CategoryId);

                entity.Property(c => c.CategoryId)
                    .HasColumnName("category_id");

                entity.Property(c => c.CategoryName)
                    .HasColumnName("category_name")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(c => c.Description)
                    .HasColumnName("description")
                    .HasMaxLength(500);

                entity.HasIndex(c => c.CategoryName)
                    .IsUnique();
            });

            // Passage configuration
            modelBuilder.Entity<Passage>(entity =>
            {
                entity.ToTable("passages");

                entity.HasKey(p => p.PassageId);

                entity.Property(p => p.PassageId)
                    .HasColumnName("passage_id");

                entity.Property(p => p.CategoryId)
                    .HasColumnName("category_id");

                entity.Property(p => p.Title)
                    .HasColumnName("title")
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(p => p.Content)
                    .HasColumnName("content")
                    .IsRequired();

                entity.Property(p => p.DifficultyLevel)
                    .HasColumnName("difficulty_level")
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(p => p.WordCount)
                    .HasColumnName("word_count");

                entity.Property(p => p.CreatedAt)
                    .HasColumnName("created_at");

                entity.HasOne(p => p.Category)
                    .WithMany(c => c.Passages)
                    .HasForeignKey(p => p.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);
            });



            modelBuilder.Entity<TypingSession>(entity =>
            {
                entity.ToTable("typing_sessions");

                entity.HasKey(s => s.SessionId);

                entity.Property(s => s.SessionId)
                    .HasColumnName("session_id");

                entity.Property(s => s.UserId)
                    .HasColumnName("user_id")
                    .IsRequired();

                entity.Property(s => s.SourceType)
                    .HasColumnName("source_type")
                    .HasMaxLength(30)
                    .IsRequired();

                entity.Property(s => s.PassageId)
                    .HasColumnName("passage_id");

                entity.Property(s => s.SourceName)
                    .HasColumnName("source_name")
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(s => s.PassageTitle)
                    .HasColumnName("passage_title")
                    .HasMaxLength(255)
                    .IsRequired();
                entity.Property(s => s.PassageText)
                      .HasColumnName("passage_text")
                      .IsRequired();

                entity.Property(s => s.Wpm)
                    .HasColumnName("wpm");

                entity.Property(s => s.Accuracy)
                    .HasColumnName("accuracy");

                entity.Property(s => s.ErrorCount)
                    .HasColumnName("error_count");

                entity.Property(s => s.CorrectCharacters)
                    .HasColumnName("correct_characters");

                entity.Property(s => s.TotalCharacters)
                    .HasColumnName("total_characters");

                entity.Property(s => s.DurationSeconds)
                    .HasColumnName("duration_seconds");

                entity.Property(s => s.CompletionStatus)
                    .HasColumnName("completion_status")
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(s => s.CompletedAt)
                    .HasColumnName("completed_at");

                entity.HasOne(s => s.User)
                    .WithMany()
                    .HasForeignKey(s => s.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(s => s.Passage)
                    .WithMany()
                    .HasForeignKey(s => s.PassageId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

        }
    }
}
