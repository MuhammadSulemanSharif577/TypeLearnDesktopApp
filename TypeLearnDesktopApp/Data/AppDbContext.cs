
using Microsoft.EntityFrameworkCore;
using System.Configuration;
using TypeLearnDesktopApp.Models;

namespace TypeLearnDesktopApp.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }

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
            });
        }
    }
}
