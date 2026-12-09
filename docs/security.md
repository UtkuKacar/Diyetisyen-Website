# Güvenlik

## Uygulanan kontroller

| Alan | Davranış |
| --- | --- |
| CSRF | Global AutoValidateAntiforgeryToken; cookie + form token eşleştirmesi. Eksik ve başka cookie'ye ait token 400 ile reddedilir. |
| XSS | Varsayılan Razor encoding, kullanıcı girdisinde Html.Raw yok. Metinlerin hatayla yeniden gösterilmesi encode edilir. |
| CSP | self kaynakları; inline/eval yok, object-src none, frame-ancestors none, form-action/base-uri self. |
| Diğer header'lar | nosniff, DENY, strict-origin-when-cross-origin, kamera/mikrofon/konum kapalı, noindex. Statik dosyalara da uygulanır. |
| Spam | Randevu ve iletişim POST'larında ayrı IP partition; 10 dakikada 5 istek, kuyruk yok; 429 ve Retry-After. Honeypot. |
| Boyut | Kestrel ve action üzerinde 32768 byte; Content-Length sınırı erken middleware ile 413. Form değer sayısı 32, tek değer 4096 karakter. |
| Mass assignment | Ayrı ViewModel ve explicit DTO mapping; hazırlanan katalog/tarih alanları BindNever. |
| İş doğrulaması | Uzunluk, e-posta, enum, aktif hizmet, İstanbul iş tarihi, aydınlatma kontrolü; MVC dışında da uygulanır. |
| Hatalar | Merkezi exception handler; üretimde stack trace gösterilmez. Durum sayfası bozuk form gövdesini yeniden bind etmez. |
| Çerezler | HttpOnly, SameSite Strict; production Secure Always. Formlar cache no-store. |
| Bellek | Her form deposu 1000 kayıtla sınırlı; thread-safe atomik yazım; dışarıya PII okuma endpoint'i yok. |
| Loglar | Yalnızca sabit kayıt olayı; ad, e-posta, telefon ve mesaj loglanmaz. Altyapı hataları ILogger üzerinden kaydedilir. |

HTTP development içindir. Production HTTPS redirect ve HSTS kullanır. HSTS loopback/localhost için framework varsayılanıyla dışlanır; integration testi temsili dış host üzerinden yapılır. Reverse proxy forwarded header middleware'i açık değildir; X-Forwarded-For istemci girdisi güvenilir kabul edilmez. Yayında yalnızca bilinen proxy'ler için açıkça yapılandırılmalıdır.

## Data Protection

Development varsayılanı geçici dizindeki DietitianWebsite/keys'tir. Windows'ta DPAPI kullanılır. Production'da `DataProtection__KeyPath` ile kalıcı, uygulama kullanıcısına özel bir dizin belirtin; verilmezse framework'ün platform deposu kullanılır. Linux deployment'ta disk erişim izinleri ve anahtarların dinlenirken şifrelenmesi için certificate/key vault entegrasyonu ayrıca hazırlanmalıdır. Anahtarlar kaynak kodu veya publish arşivine konulmaz. Test hostu ayrı yapılandırma kullanır.

## Sınırlar

Bellek içi IP limitleri yalnızca tek instance içindir; DDoS koruması değildir ve çok instance paylaşımı yoktur. Bellek kayıtlarının zaman tabanlı silinmesi bulunmaz; süreç restart ile temizlenir. Gerçek veri toplamak için uygun değildir. Rich text, DB, e-posta, authentication ve admin endpoint'i yoktur.

Production HTTPS sayfalarında antiforgery içeren yanıtların compression'ı kapalı tutulur; yerel HTTP'de Brotli/Gzip aktiftir. Statik dosyalar 7 gün cache edilir ve layout CSS/JS/font-CSS referansları hash ile sürümlenir.

Örnek aydınlatma onayı açık rıza olarak sunulmaz. Gerçek veri sorumlusu, hukuki sebep, saklama/silme ve başvuru kanalı yoktur. Gerçek yayın öncesinde KVKK/sağlık verisi/tanıtım mevzuatı uzman incelemesi gereklidir. Hiçbir kontrol mutlak güvenlik garantisi oluşturmaz.

Referans: [ASP.NET Core rate limiting örnekleri (.NET 10)](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit-samples?view=aspnetcore-10.0). Test sonuçları docs/quality.md içindedir.
