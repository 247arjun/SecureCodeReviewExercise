using Microsoft.EntityFrameworkCore;
using SecureCodeReviewExercise.Models;

namespace SecureCodeReviewExercise.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<BankAccount> BankAccounts { get; set; }
    public DbSet<Document> Documents { get; set; }
    public DbSet<UserComment> UserComments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User entity configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
        });

        // Seed data with vulnerable test accounts
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = 1,
                Username = "admin",
                Password = "admin123",
                Email = "admin@company.com",
                FirstName = "System",
                LastName = "Administrator",
                Role = "Admin",
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new User
            {
                Id = 2,
                Username = "testuser",
                Password = "password",
                Email = "test@company.com",
                FirstName = "Test",
                LastName = "User",
                Role = "User",
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );

        modelBuilder.Entity<BankAccount>().HasData(
            new BankAccount
            {
                Id = 1,
                UserId = 1,
                AccountNumber = "1234567890",
                RoutingNumber = "987654321",
                BankName = "First National Bank",
                Balance = 50000.00m,
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new BankAccount
            {
                Id = 2,
                UserId = 2,
                AccountNumber = "0987654321",
                RoutingNumber = "123456789",
                BankName = "Second Trust Bank",
                Balance = 1500.50m,
                IsActive = true,
                CreatedAt = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
