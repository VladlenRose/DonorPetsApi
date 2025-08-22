using Microsoft.EntityFrameworkCore;

namespace DonorPetsApi.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Animal> Animals { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Явное указание имени таблицы в БД (в нижнем регистре)
            modelBuilder.Entity<Animal>().ToTable("animals2");

            // Дополнительные конфигурации модели, если нужно
        }
    }
}