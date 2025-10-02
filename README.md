📘 Week14 Practice – Identity & Data Protection

Bu proje, Entity Framework Core Code First yaklaşımı ve ASP.NET Core Web API kullanılarak hazırlanmış basit bir kullanıcı yönetim uygulamasıdır.
Amaç, Identity & Data Protection konularını pekiştirmek; kullanıcıların veritabanına kaydedilmesi, şifrelerin hashlenmesi ve API üzerinden erişim sağlanmasını göstermektir.

🚀 Özellikler

User Tablosu

Id (otomatik)

Email (zorunlu, validasyonlu)

Password (zorunlu, hashlenmiş saklanır)

Entity Framework Core Code First ile veritabanı oluşturma

SQLite veritabanı (hafif, kolay kurulabilir)

Swagger UI ile API test imkanı

Şifre Hashleme (SHA256)

📂 Proje Yapısı
Week14_Practice/
│
├── Controllers/
│   └── UserController.cs     # Kullanıcı kayıt ve listeleme endpointleri
│
├── AppDbContext.cs           # EF Core DbContext
├── User.cs                   # User modeli (Email, Password, Id)
├── Program.cs                # Uygulama giriş noktası, DbContext + Swagger
├── appsettings.json          # SQLite connection string
└── README.md                 # Proje açıklaması

🛠️ Kullanılan Teknolojiler

.NET 6/7

ASP.NET Core Web API

Entity Framework Core

SQLite

Swagger (API test için)

📌 Endpointler
POST /api/User/register

Yeni kullanıcı kaydı oluşturur.
📥 Request Body:

{
  "email": "user@example.com",
  "password": "mypassword123"
}


📤 Response:

{
  "message": "Kayıt başarılı!"
}

GET /api/User

Kayıtlı kullanıcıları listeler (test kolaylığı için).
📤 Response:

[
  { "id": 1, "email": "user@example.com" }
]

⚙️ Kurulum & Çalıştırma

Gerekli paketleri yükle:

dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Tools


Migration ve veritabanı oluştur:

Add-Migration InitialCreate
Update-Database


Projeyi çalıştır:

dotnet run


Tarayıcıda aç:

https://localhost:<port>/swagger

🔍 Öğrenme Notları

Dependency Injection: AppDbContext servis olarak enjekte edilir.

Data Protection: Şifreler plain-text değil, hashlenmiş halde saklanır.

Validation: [Required], [EmailAddress], [MinLength] attribute’leri ile sağlanır.

SQLite: Kolay kullanım için identity.db dosyası oluşturur.
