# Mimari

## Katman sınırları

| Katman | Mevcut içerik | Bağımlılık |
| --- | --- | --- |
| Domain | Immutable entity record'ları, ConsultationType/AppointmentStatus | Yok |
| Application | Input DTO, validation sonucu, beş servis ve küçük repository arayüzleri | Domain |
| Infrastructure | Sentetik seed, üç okuma repository'si, iki sınırlı kayıt deposu, DI | Application, Domain |
| Web | MVC controller, input ViewModel, Razor, güvenlik middleware'i, composition root | Application, Infrastructure |

Domain ve Application ASP.NET Core veya persistence framework paketlerine bağlı değildir. Infrastructure yalnızca DI abstraction paketini ekler. Web veri depolarına doğrudan erişmez. Generic repository, CQRS, MediatR ve ayrı REST API yoktur.

## Akışlar

İçerik: Controller → katalog/blog/profil servisi → repository. Pasif hizmetler, taslaklar, gelecekte yayımlanacak yazılar ve pasif kategoriler servis katmanında filtrelenir. Bilinmeyen slug 404 döner. Yazı metni düz metindir; paragraflar Razor ile encode edilerek render edilir.

Form: GET → CSRF token/cookie → POST rate limit → antiforgery → ViewModel validation → açık DTO mapping → application validation → bellek içi repository → 302 redirect → tek kullanımlık başarı bildirimi. Formlar no-store'dur; çereze yalnızca başarı bayrağı yazılır. Sağlık alanı yoktur; serbest mesaj alanında sağlık verisi paylaşılmaması belirtilir.

## Yaşam süreleri ve sınırlar

Repository'ler singleton, uygulama servisleri scoped'dur. Seed koleksiyonları read-only ve entity'ler immutable'dır. Kayıt listeleri private'dır; System.Threading.Lock altında atomik kapasite kontrolü/yazım yapılır. Randevu ve iletişim için ayrı 1000 kayıt sınırı vardır. Kayıt okuma/listeme HTTP endpoint'i bulunmaz. Restart tüm kayıtları siler.

Application katmanı Data Annotations ile MVC'den bağımsız giriş doğrulaması yapar. TimeProvider enjekte edilir. İş tarihi UTC zamanından Europe/Istanbul'a çevrilir; gece yarısı sınırı unit testle doğrulanır. Saat dilimi başka bir kurum için yapılandırılacaksa BusinessDate politikası güncellenmelidir.

## Tasarım

CSS custom property'leri planın paletini kullanır. Bootstrap yalnızca yerel grid için kullanılır. Ortak _Navbar, _Footer, _Hero, _SectionHeader, _ServiceCard, _BlogCard, _CallToAction, _Breadcrumb ve _ValidationScriptsPartial vardır. Inter ve Playfair Display yerel WOFF2; Fotoğraflar yerel WebP dosyalarıdır; kaynak ve kullanım bilgileri docs/photography.md içindedir.

## Gelecek değişiklikler

EF Core repository'leri aynı arayüzleri uygulayabilir; DI singleton kayıtları scoped yapılmalıdır. AppDbContext, migrations, bildirim adaptörleri ve Identity bu çalışmaya eklenmemiştir. Veri modeli docs/database-design.md içindedir.
