using Microsoft.EntityFrameworkCore;
using PatikaCodeFirstRelation.Data;
using PatikaCodeFirstRelation.Models;

namespace PatikaCodeFirstRelation
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Patika Code First Relation - Entity Framework Core Demo");
            Console.WriteLine("=======================================================");

            // Veritabanı bağlantı string'i
            var connectionString = "Server=(localdb)\\mssqllocaldb;Database=PatikaCodeFirstDb2;Trusted_Connection=true;MultipleActiveResultSets=true";

            // DbContext seçeneklerini yapılandır
            var options = new DbContextOptionsBuilder<PatikaSecondDbContext>()
                .UseSqlServer(connectionString)
                .Options;

            using var context = new PatikaSecondDbContext(options);

            try
            {
                // Veritabanını oluştur (eğer yoksa)
                Console.WriteLine("Veritabanı oluşturuluyor...");
                await context.Database.EnsureCreatedAsync();
                Console.WriteLine("Veritabanı başarıyla oluşturuldu!");

                // Kullanıcıları listele
                Console.WriteLine("\n--- KULLANICILAR ---");
                var users = await context.Users.ToListAsync();
                foreach (var user in users)
                {
                    Console.WriteLine($"ID: {user.Id}, Kullanıcı Adı: {user.Username}, E-posta: {user.Email}");
                }

                // Gönderileri listele
                Console.WriteLine("\n--- GÖNDERİLER ---");
                var posts = await context.Posts.Include(p => p.User).ToListAsync();
                foreach (var post in posts)
                {
                    Console.WriteLine($"ID: {post.Id}, Başlık: {post.Title}");
                    Console.WriteLine($"İçerik: {post.Content}");
                    Console.WriteLine($"Yazar: {post.User.Username} ({post.User.Email})");
                    Console.WriteLine("---");
                }

                // Yeni kullanıcı ekle
                Console.WriteLine("\n--- YENİ KULLANICI EKLEME ---");
                var newUser = new User
                {
                    Username = "ahmet_yilmaz",
                    Email = "ahmet@example.com"
                };

                context.Users.Add(newUser);
                await context.SaveChangesAsync();
                Console.WriteLine($"Yeni kullanıcı eklendi: {newUser.Username}");

                // Yeni gönderi ekle
                Console.WriteLine("\n--- YENİ GÖNDERİ EKLEME ---");
                var newPost = new Post
                {
                    Title = "Yeni Blog Yazısı",
                    Content = "Bu yeni eklenen bir blog yazısıdır.",
                    UserId = newUser.Id
                };

                context.Posts.Add(newPost);
                await context.SaveChangesAsync();
                Console.WriteLine($"Yeni gönderi eklendi: {newPost.Title}");

                // İlişkili verileri sorgula
                Console.WriteLine("\n--- İLİŞKİLİ VERİLER ---");
                var userWithPosts = await context.Users
                    .Include(u => u.Posts)
                    .FirstOrDefaultAsync(u => u.Username == "john_doe");

                if (userWithPosts != null)
                {
                    Console.WriteLine($"Kullanıcı: {userWithPosts.Username}");
                    Console.WriteLine($"Gönderi Sayısı: {userWithPosts.Posts.Count}");
                    foreach (var post in userWithPosts.Posts)
                    {
                        Console.WriteLine($"  - {post.Title}");
                    }
                }

                Console.WriteLine("\nProgram başarıyla tamamlandı!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Hata oluştu: {ex.Message}");
            }

            Console.WriteLine("\nÇıkmak için bir tuşa basın...");
            Console.ReadKey();
        }
    }
}
