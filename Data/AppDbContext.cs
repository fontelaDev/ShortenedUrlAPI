using Microsoft.EntityFrameworkCore;
using ShortenerUrlAPI.Helpers;
using ShortenerUrlAPI.Models;

namespace ShortenerUrlAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<ShortenedUrl> ShortenedUrls { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ShortenedUrl>(tb =>
            {
                tb.Property(col => col.Code).HasMaxLength(ShortLinkSettings.Length);
                tb.HasIndex(col => col.Code).IsUnique();
            });
        }
    }
}