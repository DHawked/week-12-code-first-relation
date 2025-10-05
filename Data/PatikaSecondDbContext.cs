using Microsoft.EntityFrameworkCore;
using PatikaCodeFirstRelation.Models;

namespace PatikaCodeFirstRelation.Data
{
    public class PatikaSecondDbContext : DbContext
    {
        public PatikaSecondDbContext(DbContextOptions<PatikaSecondDbContext> options) : base(options)
        {
        }

        // DbSets - Veritabanındaki tabloları temsil eder
        public DbSet<User> Users { get; set; }
        public DbSet<Post> Posts { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // User entity konfigürasyonu
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(200);
                
                // Bir kullanıcının birden fazla gönderisi olabilir (One-to-Many)
                entity.HasMany(e => e.Posts)
                       .WithOne(e => e.User)
                       .HasForeignKey(e => e.UserId)
                       .OnDelete(DeleteBehavior.Cascade);
            });

            // Post entity konfigürasyonu
            modelBuilder.Entity<Post>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Content).IsRequired();
                entity.Property(e => e.UserId).IsRequired();
                
                // Her gönderi yalnızca bir kullanıcıya ait (Many-to-One)
                entity.HasOne(e => e.User)
                       .WithMany(e => e.Posts)
                       .HasForeignKey(e => e.UserId)
                       .OnDelete(DeleteBehavior.Cascade);
            });

            // Seed data - Örnek veriler
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "john_doe", Email = "john@example.com" },
                new User { Id = 2, Username = "jane_smith", Email = "jane@example.com" },
                new User { Id = 3, Username = "mike_wilson", Email = "mike@example.com" }
            );

            modelBuilder.Entity<Post>().HasData(
                new Post { Id = 1, Title = "İlk Blog Yazısı", Content = "Bu benim ilk blog yazım.", UserId = 1 },
                new Post { Id = 2, Title = "Entity Framework Core", Content = "EF Core ile Code First yaklaşımı hakkında.", UserId = 1 },
                new Post { Id = 3, Title = "C# Programlama", Content = "C# programlama dili hakkında bilgiler.", UserId = 2 },
                new Post { Id = 4, Title = "Veritabanı Tasarımı", Content = "Veritabanı tasarımı ve ilişkiler.", UserId = 3 }
            );
        }
    }
}
