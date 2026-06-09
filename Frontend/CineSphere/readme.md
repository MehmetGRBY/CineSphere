# CineSphere

CineSphere, kullanıcıların film ve dizileri inceleyebildiği, puan verebildiği, yorum yapabildiği, diğer kullanıcıları takip edebildiği ve öneriler alabildiği sosyal medya mantığında geliştirilmiş bir web platformudur.

Bu projede backend tarafı ASP.NET Core Web API ile, frontend tarafı ise HTML, CSS ve JavaScript ile geliştirilmiştir. Veritabanı olarak SQL Server LocalDB kullanılmıştır.

## Backend Nasıl Çalıştırılır?

1. Visual Studio 2022'yi açın.
2. `CineSphere.Api` projesini açın.
3. `appsettings.json` içindeki veritabanı bağlantısını kontrol edin.
4. Üst menüden HTTPS profilini seçin.
5. Projeyi çalıştırın.
6. Swagger sayfası otomatik açılır.

Swagger adresi genellikle şu şekildedir:

```text
https://localhost:7275/swagger/index.html
```

API'nin temel adresi:

```text
https://localhost:7275/api
```

## Frontend Nasıl Çalıştırılır?

1. VS Code ile frontend klasörünü açın:

```text
C:\Users\mehme\OneDrive\Desktop\CineSphere
```

2. VS Code terminalini açın.
3. Aşağıdaki komutu çalıştırın:

```powershell
python -m http.server 5500 --bind ::1
```

4. Tarayıcıdan login sayfasını açın:

```text
http://[::1]:5500/login.html
```

Eğer bu adres açılmazsa şu adresi deneyebilirsiniz:

```text
http://127.0.0.1:5500/login.html
```

Admin kullanıcı bilgileri:
E-posta: mehmet.gurbey33@gmail.com
şifre: 123456

User kullanıcısı için kendiniz kayıt olup profil oluşturabilirsiniz.

## Kullanılan Teknolojiler

- ASP.NET Core Web API
- C#
- Entity Framework Core
- SQL Server LocalDB
- HTML
- CSS
- JavaScript
- Swagger UI
- JWT Authentication

## Proje Yapısı

Projede iki ana bölüm vardır:

- Backend API: Visual Studio 2022 üzerinden çalıştırılır.
- Frontend: VS Code üzerinden açılır ve tarayıcıda çalıştırılır.

Örnek klasör yapısı:

```text
CineSphere.Api
├── Controllers
├── Data
├── DTOs
├── Models
├── Program.cs
└── appsettings.json

CineSphere
├── css
│   └── style.css
├── js
│   ├── admin.js
│   ├── auth.js
│   ├── config.js
│   ├── home.js
│   ├── members.js
│   ├── movies.js
│   ├── profile.js
│   └── reviews.js
├── admin.html
├── index.html
├── login.html
├── members.html
├── movie-detail.html
├── movies.html
├── profile.html
└── register.html
```

## Veritabanı

Proje SQL Server LocalDB üzerinde `CineSphereDB` adlı veritabanını kullanır.

Temel tablolar:

- Users
- Movies
- Reviews
- ReviewComments
- Follows
- Favorites
- Watchlists

Veritabanında kullanıcılar, film/dizi kayıtları, incelemeler, yorumlar, takip ilişkileri, favoriler ve izleme listeleri tutulur.


## Önemli Not

Frontend'in API'ye bağlanabilmesi için backend projesi çalışıyor olmalıdır. Yani önce Visual Studio üzerinden API başlatılmalı, sonra VS Code üzerinden frontend açılmalıdır.

## Giriş İşlemi

Kullanıcı login ekranından e-posta ve şifre ile giriş yapar. Giriş başarılı olursa backend JWT token döndürür. Frontend bu tokenı `localStorage` içinde saklar ve gerekli işlemlerde API'ye gönderir.

Login sonrası kullanıcı film/dizi keşfetme, inceleme yazma, yorum yapma, favoriye ekleme, izleme listesi oluşturma, profil görüntüleme ve diğer kullanıcıları takip etme özelliklerini kullanabilir.

## Admin Kullanımı

Admin rolüne sahip kullanıcılar admin paneline erişebilir.

Admin panelinde yapılabilen işlemler:

- Sistem istatistiklerini görüntüleme
- Kullanıcıları listeleme
- Kullanıcı rollerini değiştirme
- Film/dizi ekleme
- Film/dizi düzenleme
- İncelemeleri gizleme veya geri açma
- Yorumları gizleme veya geri açma

Admin sayfası:

```text
http://[::1]:5500/admin.html
```

## Ana Sayfalar

| Sayfa | Açıklama |
| --- | --- |
| `login.html` | Kullanıcı giriş ekranı |
| `register.html` | Kullanıcı kayıt ekranı |
| `index.html` | Ana akış ve öneriler |
| `movies.html` | Film ve dizi keşfetme ekranı |
| `movie-detail.html` | Film/dizi detay, inceleme ve yorum ekranı |
| `members.html` | Üyeleri listeleme ve takip etme ekranı |
| `profile.html` | Kullanıcı profil ekranı |
| `admin.html` | Admin yönetim paneli |

## Test Etme

Backend endpointleri Swagger üzerinden test edilebilir.

Örnek test sırası:

1. `POST /api/Auth/register` ile kullanıcı oluşturun.
2. `POST /api/Auth/login` ile giriş yapın.
3. Dönen tokenı Swagger'daki Authorize butonuna girin.
4. `GET /api/Movies` ile film listesini kontrol edin.
5. `POST /api/Reviews` ile inceleme ekleyin.
6. `POST /api/Comments` ile yorum ekleyin.
7. `POST /api/Follows` ile kullanıcı takip edin.
8. `GET /api/Recommendations/{userId}` ile önerileri kontrol edin.

## Çalıştırma Sırası

Projeyi düzgün çalıştırmak için önerilen sıra:

1. SQL Server LocalDB'nin çalıştığından emin olun.
2. Visual Studio 2022'de backend API projesini başlatın.
3. Swagger'ın açıldığını kontrol edin.
4. VS Code terminalinde frontend serverını başlatın.
5. Tarayıcıdan `login.html` sayfasını açın.
6. Giriş yaparak sistemi kullanmaya başlayın.

## Projenin Amacı

CineSphere'in amacı, kullanıcıların izledikleri film ve diziler hakkında sosyal medya benzeri bir ortamda inceleme paylaşabilmesini sağlamaktır. Kullanıcılar içeriklere puan verebilir, yorum yazabilir, diğer kullanıcıları takip edebilir, kişisel izleme listeleri oluşturabilir ve sistemden öneriler alabilir.

Bu proje, veritabanı tasarımı, backend geliştirme, frontend geliştirme, JWT tabanlı giriş sistemi, rol bazlı yetkilendirme ve API entegrasyonu konularını birlikte uygulayan bir tez projesi olarak hazırlanmıştır.
