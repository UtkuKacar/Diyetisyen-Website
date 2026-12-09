# Kalite ve doğrulama — 9 Aralık 2026

## Derleme ve paket

Release solution build: **0 hata, 0 uyarı**. .NET SDK 10.0.405 / C# 14. Web publish komutu başarıyla tamamlandı; framework-dependent çıktı üretildi. Teknik kapsam PROJECT_PLAN.md dosyasında belgelenmiştir.

## Otomatik testler

**44/44 geçti: 13 unit + 31 integration; atlanan test yok.** Test özeti test-results.json içindedir. Fotoğraf ve erişilebilir görsel açıklaması güncellemesinden sonra tüm testler yeniden başarıyla çalıştırıldı.

Unit testler: geçerli randevu, trim/pending/sürüm/zaman bilgileri, İstanbul gece yarısı/geçmiş tarih, geçersiz ve pasif hizmet, enum/aydınlatma/e-posta/uzunluk, taslak/gelecek tarih/pasif kategori, geçerli ve geçersiz iletişim, cancellation, kapasite hatası, paralel 1100 yazımda tam 1000 kabul.

Integration testler: sayfalar ve tüm seed detayları, kategori filtresi, bilinmeyen route/slug 404, eksik ve başka cookie'ye ait CSRF token 400, geçerli POST/PRG/tek kullanımlık başarı, geçersiz model, encode edilmiş XSS denemesi, honeypot, mesaj uzunluğu, bağımsız 5 POST/10 dakika limitleri ve 429/Retry-After, 413, statik/HTML header'ları, sitemap/robots, güvenli 500, production HSTS/Secure cookie/no-store.

## Gerçek HTTP kontrolü

Kaynak klasöründen bağımsız publish çıktısı Kestrel ile başlatıldı. Bütün 20 sayfa, 30 iç bağlantı ve 32 CSS/font/icon/görsel/JS varlığı HTTP 200 verdi; duplicate id ve dış origin runtime varlığı bulunmadı. Büyük Content-Length isteği 413 ile reddedildi, HTTP gzip yanıtı doğrulandı. Ayrıntılı sayfa listesi http-checks.json içindedir.

## Tarayıcı kontrolü

1440 px masaüstü ana sayfa ve tam sayfa düzeni; 390 px mobilde taşma olmaması; 820 px tablette iki sütun hizmet kartları kontrol edildi. Mobil menü açma/kapama ve Escape, blog kategori filtresi, sentetik randevu ve iletişim gönderimi çalıştı. Başarı mesajına klavye odağı taşındı. Kontrol edilen akışlarda konsol hata/uyarı kaydı yoktu. Viewport override'ları sıfırlandı; kontrol sunucuları teslim sonunda durduruldu.

Semantik landmark, tek h1, başlık sırası, label, hata bağlantısı, skip link, focus-visible ve reduced-motion desteği vardır. Bu kontroller kapsamlı WCAG uygunluk denetimi yerine geçmez.

## Bağımlılıklar ve CI

NuGet vulnerable/include-transitive taraması altı projenin tamamında mevcut kaynaklara göre bilinen açık raporlamadı. Bu sonuç gelecekte açık bulunmayacağı garantisi değildir. Yerel komut, bu ortamın süreç kısıtları nedeniyle normal izinli süreçte tamamlandı.

GitHub Actions workflow hazırlanmıştır; remote repo yoktur ve GitHub CI üzerinde çalıştırılmamıştır. Gerçek hosting/domain/deployment yapılmadı.

## Ölçülmeyenler

Lighthouse skorları, üretim yük testi, çok instance rate limiting ve gerçek TLS/proxy uçtan uca kurulumu ölçülmedi. Plandaki Lighthouse 90+/95+ hedeflerinin sağlandığı iddia edilmez. Gerçek veri, KVKK yayına uygunluğu ve operasyonel güvenlik bu demonun kapsamı değildir.

## Fotoğraflar

Yedi fotoğraf, ana sayfa, profil alanı, hizmet detayları ve altı blog konusu için eşleştirildi. Her fotoğrafın 640 ve 1600 piksel genişliğinde yerel WebP sürümü bulunur. Srcset/sizes ile uygun sürüm seçilir. Masaüstü ve mobil kırpımlar kontrol edildi; mobilde küçük dosyanın seçildiği doğrulandı. Kaynaklar docs/photography.md içindedir.

## İçerik düzenlemesi

Sayfa metinleri, hizmet açıklamaları ve altı blog yazısı gözden geçirildi. Tanıtım alanlarındaki tekrarlar kaldırıldı; eğitim ve sertifika iddiaları yerine çalışma yaklaşımı gösterilir. Geçici form kayıtları ve bildirim işleyişi yalnızca ilgili form ve gizlilik sayfalarında açıklanır. Okuma süreleri içerikteki kelime sayısından hesaplanır. Düzenleme sonrası 44 test geçti; 20 sayfanın render edilen metni ayrıca kontrol edildi.
