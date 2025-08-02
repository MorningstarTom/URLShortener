using Microsoft.EntityFrameworkCore;
using URLShortener.Shared.Models;

namespace URLShortener.UrlService.Data
{
    /// <summary>
    /// Entity Framework database context for URL service
    /// </summary>
    public class UrlDbContext : DbContext
    {
        /// <summary>
        /// Constructor accepting database context options
        /// </summary>
        /// <param name="options">Database context configuration options</param>
        public UrlDbContext(DbContextOptions<UrlDbContext> options) : base(options)
        {
        }
        /// <summary>
        /// URLs table in the database
        /// </summary>
        public DbSet<UrlEntity> Urls { get; set; }
        /// <summary>
        /// Configures the database model and relationships
        /// </summary>
        /// <param name="modelBuilder">Entity Framework model builder</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure UrlEntity
            modelBuilder.Entity<UrlEntity>(entity =>
            {
                // Primary key
                entity.HasKey(e => e.Id);
                // Indexes for performance
                entity.HasIndex(e => e.ShortCode)
                      .IsUnique()
                      .HasDatabaseName("IX_Urls_ShortCode");
                entity.HasIndex(e => e.UserId)
                      .HasDatabaseName("IX_Urls_UserId");
                entity.HasIndex(e => e.CreatedAt)
                      .HasDatabaseName("IX_Urls_CreatedAt");
                // Column configurations
                entity.Property(e => e.OriginalUrl)
                      .IsRequired()
                      .HasMaxLength(2048);
                entity.Property(e => e.ShortCode)
                      .IsRequired()
                      .HasMaxLength(10);
                entity.Property(e => e.Title)
                      .HasMaxLength(200);
                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.IsActive)
                      .HasDefaultValue(true);
                entity.Property(e => e.ClickCount)
                      .HasDefaultValue(0);
            });
        }
    }
}
