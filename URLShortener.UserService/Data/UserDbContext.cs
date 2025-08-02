using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using URLShortener.Shared.Models;

namespace URLShortener.UserService.Data
{
    /// <summary>
    /// Entity Framework DbContext for User operations
    /// </summary>
    public class UserDbContext : DbContext
    {
        /// <summary>
        /// Constructor for dependency injection
        /// </summary>
        /// <param name="options">Database context options</param>
        public UserDbContext(DbContextOptions<UserDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Users table
        /// </summary>
        public DbSet<UserEntity> Users { get; set; } = null!;

        /// <summary>
        /// Configure entity relationships and constraints
        /// </summary>
        /// <param name="modelBuilder">Model builder for configuration</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure UserEntity
            modelBuilder.Entity<UserEntity>(entity =>
            {
                // Primary key
                entity.HasKey(e => e.Id);

                // Configure properties to match your UserEntity
                entity.Property(e => e.Email)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.PasswordHash)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.PasswordSalt)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.CreatedAt)
                    .IsRequired()
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(e => e.LastLoginAt)
                    .IsRequired(false); // Nullable DateTime

                entity.Property(e => e.IsActive)
                    .IsRequired()
                    .HasDefaultValue(true);

                entity.Property(e => e.Role)
                    .HasMaxLength(50)
                    .HasDefaultValue("User");

                // Unique constraints
                entity.HasIndex(e => e.Email)
                    .IsUnique()
                    .HasDatabaseName("IX_Users_Email");

                // Table name
                entity.ToTable("Users");
            });
        }

        /// <summary>
        /// Override SaveChanges to automatically update timestamps
        /// </summary>
        /// <returns>Number of affected rows</returns>
        public override int SaveChanges()
        {
            UpdateTimestamps();
            return base.SaveChanges();
        }

        /// <summary>
        /// Override SaveChangesAsync to automatically update timestamps
        /// </summary>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Number of affected rows</returns>
        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            UpdateTimestamps();
            return await base.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Automatically update LastLoginAt when user logs in
        /// Note: Your UserEntity doesn't have UpdatedAt, so we removed that logic
        /// </summary>
        private void UpdateTimestamps()
        {
            // Currently no automatic timestamp updates needed
            // LastLoginAt will be updated manually in the service layer
            var entries = ChangeTracker.Entries<UserEntity>()
                .Where(e => e.State == EntityState.Modified);

            // Future: Add any automatic timestamp logic here if needed
        }
    }
}