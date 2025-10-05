# Patika Code First Relation

Bu proje, Entity Framework Core kullanarak Code First yaklaşımı ile veritabanı ve ilişkiler oluşturmayı gösteren bir C# konsol uygulamasıdır.

## Proje Açıklaması

Bu proje, kullanıcılar ve gönderiler arasında One-to-Many (Bir-Çok) ilişki kurarak Entity Framework Core'un Code First yaklaşımını uygular.

## Proje Yapısı

```
PatikaCodeFirstRelation/
├── Models/
│   ├── User.cs          # Kullanıcı entity sınıfı
│   └── Post.cs          # Gönderi entity sınıfı
├── Data/
│   └── PatikaSecondDbContext.cs  # DbContext sınıfı
├── Program.cs           # Ana program dosyası
├── PatikaCodeFirstRelation.csproj  # Proje dosyası
└── README.md           # Bu dosya
```

## Veritabanı Yapısı

### User Tablosu
- **Id**: int, birincil anahtar ve otomatik artan
- **Username**: string, kullanıcının kullanıcı adı (max 100 karakter)
- **Email**: string, kullanıcının e-posta adresi (max 200 karakter)

### Post Tablosu
- **Id**: int, birincil anahtar ve otomatik artan
- **Title**: string, gönderinin başlığı (max 200 karakter)
- **Content**: string, gönderinin içeriği
- **UserId**: int, gönderinin yazarı (kullanıcının kimliği)

## İlişkiler

- **One-to-Many**: Bir kullanıcının birden fazla gönderisi olabilir
- **Many-to-One**: Her gönderi yalnızca bir kullanıcıya ait
- **Cascade Delete**: Kullanıcı silindiğinde gönderileri de silinir

## Teknolojiler

- **.NET 8.0**
- **Entity Framework Core 8.0**
- **SQL Server LocalDB**
- **C# 12**

## Kurulum ve Çalıştırma

### Gereksinimler
- .NET 8.0 SDK
- SQL Server LocalDB (Visual Studio ile birlikte gelir)

### Adımlar

1. **Projeyi klonlayın veya indirin**
   ```bash
   git clone <repository-url>
   cd PatikaCodeFirstRelation
   ```

2. **Paketleri geri yükleyin**
   ```bash
   dotnet restore
   ```

3. **Projeyi derleyin**
   ```bash
   dotnet build
   ```

4. **Projeyi çalıştırın**
   ```bash
   dotnet run
   ```

## Veritabanı Bilgileri

- **Veritabanı Adı**: PatikaCodeFirstDb2
- **DbContext Adı**: PatikaSecondDbContext
- **Tablo Adları**: Users, Posts
- **Bağlantı**: LocalDB kullanır

## Özellikler

### Entity Sınıfları
- **Data Annotations** kullanılarak konfigürasyon
- **Navigation Properties** ile ilişki tanımları
- **Foreign Key** ilişkileri
- **Seed Data** ile örnek veriler

### DbContext
- **OnModelCreating** ile model konfigürasyonu
- **Fluent API** kullanımı
- **Cascade Delete** ayarları
- **Seed Data** tanımları

### Program.cs
- **Database Creation** (EnsureCreatedAsync)
- **CRUD Operations** örnekleri
- **Include** ile ilişkili veri sorgulama
- **Error Handling**

## Örnek Kullanım

Program çalıştırıldığında:

1. Veritabanı otomatik olarak oluşturulur
2. Seed data ile örnek kullanıcılar ve gönderiler eklenir
3. Mevcut veriler listelenir
4. Yeni kullanıcı ve gönderi eklenir
5. İlişkili veriler sorgulanır

## Migration Kullanımı (İsteğe Bağlı)

Eğer migration kullanmak isterseniz:

```bash
# Migration oluştur
dotnet ef migrations add InitialCreate

# Veritabanını güncelle
dotnet ef database update
```

## Önemli Notlar

- Bu proje **Code First** yaklaşımını kullanır
- Veritabanı otomatik olarak oluşturulur (`EnsureCreatedAsync`)
- **LocalDB** kullanır, SQL Server Express gerekmez
- **Cascade Delete** aktif, kullanıcı silindiğinde gönderileri de silinir
- **Seed Data** ile örnek veriler otomatik eklenir

## Lisans

Bu proje eğitim amaçlı oluşturulmuştur.

## İletişim

Sorularınız için GitHub Issues kullanabilirsiniz.
