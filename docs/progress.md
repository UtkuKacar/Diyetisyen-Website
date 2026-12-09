# Geliştirme durumu

## Tamamlanan MVP aşamaları

1. .NET 10.0.405 yerel SDK, solution, proje referansları, ortak build ayarları ve katkı kuralları.
2. Domain entity/enum; Application DTO, repository/servis sözleşmeleri ve iş kuralları.
3. Read-only sentetik seed, thread-safe sınırlı InMemory repository ve DI.
4. Yeşil/krem tasarım tokenları, yerel font/ikon/grid, WebP fotoğrafları ve ortak partials.
5. Ana sayfa, hakkımda, 6 hizmet/detail, 6 blog/detail, kategori filtresi, ilgili yazılar ve yasal sayfalar.
6. Randevu/iletişim formları, iki katmanda validation, honeypot, antiforgery ve PRG.
7. CSP/header'lar, rate limit, body/form limit, güvenli hata sayfaları, cookie ve production HTTPS/HSTS.
8. Unit/integration testleri ve tarayıcıda responsive/akış kontrolü.
9. README, mimari/veri/güvenlik/deployment belgeleri, lisanslar ve GitHub CI yapılandırması.

## Doğrulama kaydı

Son komut sonuçları docs/quality.md içinde tutulur. Teknik kapsam PROJECT_PLAN.md dosyasında tutulur. İlk geliştirmede oluşan SDK/cache dizin izinleri, Data Protection test dizini ve büyük form gövdesi durum kodu sorunları giderilmiştir.

## Bilinçli sınırlar

Gerçek DB/admin/auth/e-posta/ödeme yoktur. Profil ve içerikler kurgusaldır. Formlar yalnızca sentetik veri içindir; kayıtlar kalıcı değildir. Remote GitHub ve hosting oluşturulmadı; CI sunucusunda çalıştırma doğrulanmadı. Lighthouse puanı ve kapsamlı WCAG uygunluk sertifikasyonu yapılmadı.
