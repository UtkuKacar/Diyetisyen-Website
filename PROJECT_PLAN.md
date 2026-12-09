# Diyetisyen Web Sitesi — Teknik Proje Planı

## 1. Amaç ve kapsam

Sıfırdan C# ile geliştirilen, Türkçe, responsive bir diyetisyen web sitesi case çalışması. WordPress kullanılmayacak. Basit bir MVP oluşturulacak; mimari gelecekte gerçek bir ürüne dönüşmeye uygun olacak. Güvenlik ve SOLID başlangıçtan itibaren uygulanacak.


| Özellik | Case | Gelecekte |
|---|---|---|
| Ana sayfa, hakkımda, hizmetler, blog | Çalışır, örnek içerik | Yönetilebilir içerik |
| Hizmet ve blog detayları | Çalışır | Veritabanı |
| Randevu ve iletişim formları | Bellek içi kayıt | Kalıcı kayıt ve bildirim |
| Responsive, SEO, güvenlik | Temel uygulama | İleri optimizasyon |
| Admin paneli | Yok | ASP.NET Core Identity |
| Veritabanı | InMemory repository | PostgreSQL + EF Core |
| Ödeme, danışan paneli | Kapsam dışı | Opsiyonel |

## 2. Teknolojiler ve kurulum

- C# 14, .NET 10 LTS SDK, ASP.NET Core MVC, Razor Views.
- HTML5, CSS3, Bootstrap 5, Vanilla JavaScript, Lucide Icons.
- Lightweight Clean Architecture, monolith, yerleşik dependency injection.
- Data Annotations, ILogger, xUnit, WebApplicationFactory.
- Git, GitHub Actions, VS Code, C# Dev Kit.
- Gelecekte: EF Core, Npgsql, PostgreSQL, ASP.NET Core Identity, Docker, Linux, Nginx.

MVC seçimi: server-side rendering, SEO, tek deployment ve düşük geliştirme maliyeti. Ayrı React/Angular uygulaması, microservices, CQRS, MediatR, Redis ve Kubernetes bu ölçekte gerekli değil.

### Windows hazırlığı

```powershell
winget install Microsoft.DotNet.SDK.10
dotnet --version
dotnet --list-sdks
git --version
dotnet dev-certs https --trust
mkdir DietitianWebsite
cd DietitianWebsite
code .
```

VS Code eklentileri: C# Dev Kit (`ms-dotnettools.csdevkit`), C# (`ms-dotnettools.csharp`). Git yoksa kur. PostgreSQL, Docker, Node.js, IIS ve EF CLI şimdilik gerekli değil. Mevcut kurulumları doğrulamadan yeniden kurma.

## 3. Mimari

Dört katmanlı, hafif Clean Architecture; tek deploy edilebilir monolith.

| Katman | Sorumluluk | Bağımlılık |
|---|---|---|
| Domain | Entity, enum, iş kuralları | Yok |
| Application | DTO, use case, servis, repository sözleşmeleri | Domain |
| Infrastructure | InMemory repository, seed data, gelecekte EF Core ve e-posta | Application, Domain |
| Web | MVC controller, ViewModel, Razor, DI composition root | Application, Infrastructure |

Controller → Application Service → Repository interface → InMemory implementasyonu. Gelecekte EF Core implementasyonu DI üzerinden değiştirilir. Controller veri erişimi yapmaz. Domain framework bağımlılığı taşımaz.

### Klasör yapısı

```text
DietitianWebsite/
├── src/
│   ├── Dietitian.Domain/ (Entities, Enums)
│   ├── Dietitian.Application/ (Interfaces, Services, DTOs)
│   ├── Dietitian.Infrastructure/
│   │   ├── Persistence/InMemory/
│   │   ├── Persistence/SeedData/
│   │   ├── Repositories/
│   │   └── DependencyInjection.cs
│   └── Dietitian.Web/
│       ├── Controllers/
│       ├── Views/ (Home, About, Services, Blog, Appointment, Contact, Shared)
│       ├── ViewModels/
│       ├── Filters/
│       ├── wwwroot/ (css, js, images, fonts)
│       ├── Program.cs
│       └── appsettings.json
├── tests/ (Dietitian.UnitTests, Dietitian.IntegrationTests)
├── docs/ (architecture.md, database-design.md, security.md, deployment.md)
├── .github/workflows/ci.yml
├── .editorconfig
├── .gitignore
├── README.md
└── DietitianWebsite.slnx
```

### SOLID

- SRP: Controller HTTP, Service iş mantığı, Repository veri erişimi.
- OCP: Yeni veri kaynağı mevcut iş mantığını değiştirmeden eklenebilir.
- LSP: Repository implementasyonları aynı davranış sözleşmesini karşılar.
- ISP: Küçük, ihtiyaca özel interface'ler.
- DIP: Servisler somut repository yerine abstraction kullanır.

Generic repository, gereksiz CRUD ve ek Unit of Work zorunlu değil.

## 4. UI/UX ve tasarım sistemi

Konsept: Modern Wellness & Nutrition; doğal, minimal, profesyonel. Hazır site şablonu kopyalanmayacak.

| Token | HEX | Kullanım |
|---|---|---|
| Primary | #355C4B | Buton, navigasyon |
| Secondary | #A8BFA3 | Dekoratif yüzey |
| Background | #F8F6F0 | Sayfa arka planı |
| Surface | #FFFFFF | Kart ve form |
| Accent | #C68B70 | Dekoratif vurgu |
| Text | #26332C | Ana metin |
| Muted | #626D65 | Yardımcı metin |
| Border | #E2E7DF | Sınırlar |

CSS custom properties ile merkezi yönetim. Başlık fontu Playfair Display, gövde Inter; mümkünse local WOFF2 ve Türkçe karakter desteği. H1 48–56px, H2 32–40px, H3 22–24px, gövde 16px, yardımcı metin 14px. Kart radius 16px, buton 8px, maksimum içerik 1200px, bölüm boşluğu 64–96px. Mobilde ölçekle.

Ortak Razor partials: `_Navbar`, `_Footer`, `_Hero`, `_SectionHeader`, `_ServiceCard`, `_BlogCard`, `_CallToAction`, `_Breadcrumb`, `_ValidationScriptsPartial`; ortak `_Layout`.

### Sayfalar

| Route | İçerik |
|---|---|
| `/` | Navbar, hero, uzmanlık, hizmetler, kısa profil, danışmanlık süreci, blog, CTA, footer |
| `/hakkimda` | Fotoğraf, eğitim, sertifikalar, mesleki yaklaşım |
| `/hizmetler` | Hizmet kartları |
| `/hizmetler/{slug}` | Hizmet detayları |
| `/blog` | Makale kartları, kategori, tarih |
| `/blog/{slug}` | Makale, yazar, ilgili yazılar |
| `/randevu` | Randevu talep formu (GET/POST) |
| `/iletisim` | İletişim bilgileri ve form (GET/POST) |
| `/kvkk`, `/gizlilik` | Örnek yasal metinler, gerçek yayın öncesi uzman incelemesi |
| 404 / 500 | Özel hata sayfaları |

Mobile-first: mobilde 1, tablette 2, desktop 3 kart sütunu; mobil hamburger menü. Semantik HTML, klavye navigasyonu, focus state, label, alt text, WCAG AA kontrast hedefi ve reduced-motion. Gerçek kişi/marka bilgileri verilmediği için sentetik içerik ve lisanslı/izinli görseller kullanılacak.

## 5. Backend

Entity'ler: DietitianProfile, Service, BlogPost, BlogCategory, AppointmentRequest, ContactMessage. AppointmentStatus: Pending, Confirmed, Cancelled, Completed.

Application servisleri: IDietitianProfileService, IServiceCatalogService, IBlogService, IAppointmentService, IContactService.

Repository sözleşmeleri: IDietitianProfileRepository, IServiceRepository, IBlogRepository, IAppointmentRepository, IContactRepository. Her biri için ihtiyaç odaklı InMemory implementasyonu. Thread-safe koleksiyonlar; singleton repository, scoped service. Async sözleşmeler ve CancellationToken. Ayrı REST API gerekmiyor.

### Form işleyişi

Randevu kesin rezervasyon değil, talep oluşturmadır. Alanlar: ad soyad, e-posta, opsiyonel telefon, hizmet, görüşme tipi, tercih edilen tarih, aydınlatma metni bilgisi. İletişim: ad soyad, e-posta, konu, mesaj. Sağlık geçmişi, kilo, tahlil gibi hassas veri istenmeyecek; serbest metinde sağlık bilgisi paylaşılmaması belirtilmeli.

Akış: GET form → POST → antiforgery → server-side validation → ViewModel/DTO mapping → iş kuralları → repository → Post-Redirect-Get. Geçersiz hizmet, geçmiş tarih, enum ve uzunluk kontrolleri. Başarı mesajı demo kaydının kalıcı olmadığını belirtmeli. Gerçek randevu onayı veya e-posta gönderimi taklit edilmemeli.

## 6. Veritabanı tasarımı

PostgreSQL: açık kaynak, ilişkisel yapı, EF Core ve Linux uyumu. Case aşamasında sunucu veya bağlantı yok.

| Tablo | Alanlar (önerilen PostgreSQL tipleri) |
|---|---|
| DietitianProfiles | Id UUID PK; FullName VARCHAR(100); Title VARCHAR(150); Biography TEXT; ImageUrl VARCHAR(500); Email VARCHAR(254); Phone VARCHAR(20); Address VARCHAR(500) |
| Services | Id UUID PK; Name VARCHAR(150); Slug VARCHAR(180) UNIQUE; Description TEXT; ImageUrl VARCHAR(500); DisplayOrder INT; IsActive BOOLEAN |
| BlogCategories | Id UUID PK; Name VARCHAR(100); Slug VARCHAR(120) UNIQUE; IsActive BOOLEAN |
| BlogPosts | Id UUID PK; CategoryId UUID FK; Title VARCHAR(200); Slug VARCHAR(220) UNIQUE; Summary VARCHAR(500); Content TEXT; ImageUrl VARCHAR(500); PublishedAtUtc TIMESTAMPTZ nullable; IsPublished BOOLEAN |
| AppointmentRequests | Id UUID PK; ServiceId UUID FK; FullName VARCHAR(100); Email VARCHAR(254); Phone VARCHAR(20) nullable; PreferredDate DATE; ConsultationType SMALLINT; Status SMALLINT default Pending; PrivacyNoticeVersion VARCHAR(20); CreatedAtUtc TIMESTAMPTZ |
| ContactMessages | Id UUID PK; FullName VARCHAR(100); Email VARCHAR(254); Subject VARCHAR(150); Message VARCHAR(2000); PrivacyNoticeVersion VARCHAR(20); CreatedAtUtc TIMESTAMPTZ; IsRead BOOLEAN |

İlişkiler: BlogCategories 1:N BlogPosts; Services 1:N AppointmentRequests. FK indexleri, unique slug, sorgu ihtiyacına göre status ve publication indexleri. Zorunlu alanlar NOT NULL; opsiyonel görseller/telefon/adres nullable. Silme davranışları açıkça tanımlanmalı; geçmiş randevu kayıtları yanlışlıkla cascade delete edilmemeli.

Case seed: 4–6 hizmet, 3–6 blog, bir örnek profil. Randevu/iletişim kayıtları thread-safe bellek içi koleksiyonda; restart ile silinir. Gerçek veri kullanılmaz.

### Gelecekte entegrasyon

Infrastructure/Persistence altında AppDbContext, Configurations ve Migrations oluştur. EF Core ve Npgsql uyumlu sürümlerini ekle; Fluent API ile constraints tanımla. Repository implementasyonlarını scoped EF Core sınıflarıyla değiştir. Connection string secret store üzerinden sağlanır.

```csharp
services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
```

```powershell
dotnet ef migrations add InitialCreate --project src/Dietitian.Infrastructure --startup-project src/Dietitian.Web
dotnet ef database update --project src/Dietitian.Infrastructure --startup-project src/Dietitian.Web
```

Komutlar gelecekte gerekli EF CLI ve paketleri kurulduktan sonra çalıştırılacak. Production migration kontrollü uygulanmalı; yedekleme ve restore testleri yapılmalı.

## 7. Security by Design

| Risk | Önlem |
|---|---|
| CSRF | Global AutoValidateAntiforgeryToken, Razor form token |
| XSS | Razor encoding, kullanıcı girdisinde Html.Raw yok, CSP; gelecekte rich text sanitization |
| SQL Injection | Gelecekte EF Core parametreli sorgular |
| Mass assignment | Ayrı ViewModel/DTO, explicit mapping |
| Spam | POST endpoint rate limit, honeypot, sınırlı request body |
| Veri sızıntısı | HTTPS, veri minimizasyonu, PII içermeyen loglar |
| Hata detayları | Merkezi exception handling, production 404/500 |
| Bağımlılık açığı | NuGet audit ve güncelleme |
| Access control | Gelecekte Identity, role authorization, MFA, lockout |

Security headers: CSP (same-origin, unsafe-inline/eval olmadan), X-Content-Type-Options nosniff, X-Frame-Options DENY, Referrer-Policy strict-origin-when-cross-origin, Permissions-Policy (kamera/mikrofon/konum kapalı), production HTTPS üzerinde HSTS. CSP ile uyumlu local CSS/JS/fontlar. Rate limit başlangıç önerisi: randevu ve iletişim POST için ayrı ayrı IP başına 10 dakikada 5 istek, HTTP 429. Reverse proxy forwarded headers yalnızca güvenilir proxy'lerden kabul edilmeli. Bu tek başına DDoS koruması değildir.

Server-side validation zorunlu, client-side yalnızca UX. Secrets: local User Secrets, CI GitHub Secrets, production environment/secret store. Kaynak kodda şifre yok. Admin paneli ve sahte authentication yok; gelecekte cookie tabanlı Identity, Secure/HttpOnly/SameSite cookie ayarları, yetki kontrolü.

KVKK: gerçek veri toplama yok; aydınlatma ve açık rıza ayrı kavramlar. Gerçek yayın öncesi hukuki sebep, saklama/silme, erişim, sağlık verisi ve sağlık hizmeti tanıtım mevzuatı uzman tarafından incelenmeli. Güvenlik önlemleri mutlak güvenlik garantisi değildir.

## 8. Logging, SEO ve performans

ILogger ile olay ve hata logları; e-posta, telefon, mesaj, sağlık bilgisi ve secret loglanmaz. Production stack trace gösterilmez.

SEO: sayfaya özel title/description, slug, canonical, Open Graph, sitemap.xml, robots.txt, semantik HTML ve uygun structured data. Demo yayına açılırsa indekslenmesi engellenmeli. WebP, uygun görsel boyutları, ekran dışı lazy loading, local WOFF2, statik cache ve Brotli/Gzip. Lighthouse hedefleri: Performance 90+, Accessibility/Best Practices/SEO 95+; ölçümle doğrulanacak.

## 9. Test ve CI/CD

xUnit unit test: geçerli randevu, geçmiş tarih, geçersiz hizmet, pasif hizmet, yayınlanmamış blog. WebApplicationFactory integration test: HTTP 200, bilinmeyen slug 404, geçerli POST, geçersiz model, CSRF reddi, rate limit 429, security headers. Manuel UI: mobil menü, form hataları, klavye erişimi, responsive görünüm; Playwright opsiyonel.

Git feature branch'leri ve Conventional Commits. GitHub Actions: restore → build → test → dependency audit → publish artifact. Nullable reference types, async/await, CancellationToken, anlamlı İngilizce isimler, Türkçe UI, .editorconfig. Katman sınırları ve katkı kuralları docs/contributing.md dosyasında tanımlanır.

## 10. Gelecekte deployment

Domain/HTTPS → Nginx reverse proxy → Docker/Kestrel ASP.NET Core → private network PostgreSQL ve e-posta servisi. TLS, health check, minimum yetkili DB kullanıcısı, internete kapalı DB portu, yedekleme, log takibi ve kalıcı Data Protection key yönetimi. Case için gerçek hosting veya Docker zorunlu değil.

## 11. Geliştirme aşamaları

| Phase | İş | Tahmin |
|---|---|---|
| 1 | SDK kontrolü, solution, project references, katkı kuralları | 10–20 dk |
| 2 | Domain ve Application | 10–15 dk |
| 3 | InMemory persistence ve DI | 5–10 dk |
| 4 | UI design system ve layout | 10–15 dk |
| 5 | Sayfalar | 20–45 dk |
| 6 | Formlar ve iş kuralları | 10–20 dk |
| 7 | Security hardening | 10–20 dk |
| 8 | Test ve kalite | 15–30 dk |
| 9 | README, docs, CI | 10–15 dk |

Her aşamada build ve ilgili testler çalıştırılır; sonuçlar kalite raporunda tutulur. Tahminler garanti değildir.

## 12. Definition of Done

- [x] Solution hatasız build ediliyor; katman bağımlılıkları doğru.
- [x] Tüm kapsam içi sayfalar ve responsive tasarım çalışıyor.
- [x] Merkezi tasarım tokenları ve reusable partials kullanılıyor.
- [x] Mock veri repository üzerinden geliyor; gerçek DB bağlantısı yok.
- [x] Formlar, server-side validation ve PRG çalışıyor.
- [x] CSRF, CSP, rate limiting, HTTPS ve güvenli hata yönetimi doğrulandı.
- [x] Secret veya gerçek kişisel veri bulunmuyor.
- [x] Unit ve integration testleri başarılı.
- [x] SEO ve erişilebilirlik kontrolleri yapıldı.
- [ ] GitHub Actions uzak depoda çalıştırılacak; workflow dosyası hazır.
- [x] README ile proje çalıştırılabiliyor.
- [x] Database, security, architecture ve deployment planları dokümante edildi.

## 13. Geliştirme kuralları

C# 14 ve .NET 10 kullanılır. Arayüz Türkçe, kod tanımlayıcıları İngilizcedir. Domain ve Application framework bağımlılığı taşımaz. Controller veri erişimi yapmaz. Kayıtlar yalnızca bellek içindedir. Gerçek veritabanı, kimlik doğrulama veya bildirim servisi bu kapsamın dışındadır.

## 14. Varsayımlar ve sınırlar

Marka, logo, gerçek diyetisyen bilgileri ve case değerlendirme kriterleri henüz verilmediği için renkler, sayfalar ve randevu modeli öneri olarak seçildi. Gerçek veritabanı, admin paneli, e-posta ve deployment yalnızca tasarlanmıştır. Uygulama ve test sonuçları docs/quality.md dosyasında belgelenmiştir; ölçülmeyen hedefler ayrıca belirtilmiştir.
