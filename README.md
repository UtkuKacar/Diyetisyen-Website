# Denge · Diyetisyen Web Sitesi

Türkçe, responsive, server-rendered diyetisyen sitesi case çalışması. C# 14, .NET 10 ve ASP.NET Core MVC; dört katmanlı hafif Clean Architecture. Profil, eğitim ve içerikler kurgusaldır. Gerçek sağlık hizmeti sunulmaz.

## Çalıştırma

Bu klasörde PowerShell açın:

```powershell
.\dotnet.ps1 restore DietitianWebsite.slnx --disable-parallel
.\dotnet.ps1 build DietitianWebsite.slnx -c Release --no-restore --disable-build-servers '-m:1'
.\dotnet.ps1 run --project src/Dietitian.Web -c Release --no-build --launch-profile http
```

Adres: http://localhost:5180. Durdurmak için Ctrl+C. HTTP yalnızca yerel geliştirme içindir.

`dotnet.ps1` çalışma alanındaki `work/dotnet` SDK'sını tercih eder; bulunamazsa PATH üzerinden dotnet kullanır. SDK ve NuGet/test önbellekleri kaynak kodundan ayrı `work/` altında tutulur; kalıcı PATH değiştirilmez. Başka bilgisayarda global.json ile uyumlu .NET 10.0.405 SDK veya aynı feature band içinde daha yeni patch gerekir. Uyumlu SDK kuruluysa standart `dotnet` komutları kullanılabilir; Windows sarmalayıcısı zorunlu değildir. PowerShell sarmalayıcısında `-m:1` gibi iki noktalı native seçenekleri tırnak içinde kullanın.

## Uygulanan kapsam

- Ana sayfa, hakkımda, altı hizmet ve hizmet detayları.
- Altı makale, üç kategori, kategori filtreleri, ilgili yazılar ve makale detayları.
- Sunucu doğrulamalı randevu ve iletişim formları; antiforgery, honeypot, PRG ve erişilebilir geri bildirim.
- Örnek KVKK/gizlilik metinleri, özel 404/500 ve 429 geri bildirimi.
- Ortak Razor partials, merkezi CSS tokenları, mobile-first grid, klavye menüsü ve reduced-motion desteği.
- Yerel Bootstrap grid, Lucide ikonları, Inter/Playfair Display WOFF2 fontları ve yerel WebP fotoğrafları. Ziyarette CDN isteği yoktur.
- Sayfa başına SEO meta alanları, canonical/Open Graph, Article/WebSite microdata, sitemap.xml, robots.txt. Demo her zaman noindex/nofollow'dur.

Randevu bir talep akışıdır; kesin rezervasyon değildir. E-posta/SMS gönderilmez. Formlarda yalnızca sentetik örnek bilgi kullanın. Kayıtlar bellek içindedir ve restart ile silinir; her form için kapasite 1000 kayıttır. Admin, authentication, ödeme ve gerçek DB kapsam dışıdır.

## Test ve publish

```powershell
.\dotnet.ps1 test DietitianWebsite.slnx -c Release --disable-build-servers '-m:1'
.\dotnet.ps1 list DietitianWebsite.slnx package --vulnerable --include-transitive --no-restore
.\dotnet.ps1 publish src/Dietitian.Web -c Release --no-build --no-restore --disable-build-servers '-m:1' --output '..\..\work\publish'
```

13 unit test, 31 WebApplicationFactory integration testi bulunur. Testler sabit bir saat ve sentetik veriler kullanır. Son sonuçlar docs/quality.md ve docs/progress.md içindedir.

GitHub Actions workflow restore/audit, build, test ve publish artifact adımlarını içerir. Remote GitHub deposu ve gerçek deployment oluşturulmamıştır; GitHub CI çalışmış gibi raporlanmaz.

## Route'lar

| Route | İşlev |
| --- | --- |
| `/` | Ana sayfa |
| `/hakkimda` | Temsili profil ve yaklaşım |
| `/hizmetler`, `/hizmetler/{slug}` | Katalog ve detay |
| `/blog`, `/blog?category=mutfak-notlari`, `/blog/{slug}` | Blog ve filtre |
| `/randevu`, `/randevu?service=online-danismanlik` | GET/POST talep formu |
| `/iletisim` | GET/POST iletişim formu |
| `/kvkk`, `/gizlilik` | Örnek yasal metinler |
| `/robots.txt`, `/sitemap.xml` | Demo SEO çıktıları |

## Mimari ve belgeler

Domain → bağımsız; Application → Domain; Infrastructure → Application/Domain; Web → Application/Infrastructure. Controller → Application Service → Repository interface → InMemory repository. Repository singleton, servis scoped; kayıt yazımları kilitle korunur. Tüm sözleşmeler CancellationToken taşır.

PROJECT_PLAN.md kaynak plandır. docs/architecture.md, database-design.md, security.md, deployment.md ve quality.md uygulamayı ve sınırlarını açıklar. Üçüncü taraf lisansları THIRD_PARTY_NOTICES.md içindedir.

Production için gerçek domain/BaseUrl, HTTPS, güvenli kalıcı Data Protection anahtarları, hukuki inceleme ve operasyonel hazırlık gerekir. Lighthouse puanları ölçülmemiştir; hedeflerin sağlandığı iddia edilmez.
