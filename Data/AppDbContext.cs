using Microsoft.EntityFrameworkCore;
using AdBannerAPI.Models;

namespace AdBannerAPI.Data
{
    /// <summary>
    /// Контекст базы данных
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // Таблицы в БД
        public DbSet<Client> Clients { get; set; }
        public DbSet<Campaign> Campaigns { get; set; }
        public DbSet<Banner> Banners { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Настройка связей (опционально)
            modelBuilder.Entity<Campaign>()
                .HasOne(c => c.Client)
                .WithMany(cl => cl.Campaigns)
                .HasForeignKey(c => c.ClientId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Banner>()
                .HasOne(b => b.Campaign)
                .WithMany(c => c.Banners)
                .HasForeignKey(b => b.CampaignId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}