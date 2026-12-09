# Çalıştırma ve dağıtım

## Yerel

README'deki komutlarla localhost:5180 çalıştırılır. Node, DB, Docker veya e-posta hesabı gerekli değildir. Sistem sertifika deposu değiştirilmemiştir. Development Data Protection anahtarları kaynak klasörünün dışındaki temp dizinindedir.

## Publish

```powershell
.\dotnet.ps1 publish src/Dietitian.Web -c Release --no-build --no-restore --disable-build-servers '-m:1' --output '..\..\work\publish'
```

Çıktı .NET 10 ASP.NET Core runtime gerektirir; self-contained değildir. `dotnet Dietitian.Web.dll` ile Kestrel üzerinde başlatılır. Source içindeki HTTP launch profili publish'e uygulanmaz. Production HTTPS bir TLS reverse proxy üzerinden sonlandırılmalı veya Kestrel sertifikası sağlanmalıdır.

## Production yapılandırması

Ortam değişkenleri:

| Anahtar | Gereken değer |
| --- | --- |
| ASPNETCORE_ENVIRONMENT | Production |
| ASPNETCORE_URLS | Private interface/loopback üzerindeki Kestrel adresi |
| Site__BaseUrl | Gerçek HTTPS origin; canonical/sitemap için |
| AllowedHosts | Gerçek domain(ler), noktalı virgülle ayrılmış |
| DataProtection__KeyPath | Kalıcı, yalnızca uygulama kullanıcısının erişebildiği anahtar dizini |

Bu case için gerçek sunucu, TLS sertifikası, domain veya hosting oluşturulmamıştır. Demo noindex/nofollow her ortamda korunur. Production internet yayını öncesinde proxy güven zinciri ve HTTPS scheme algısı açıkça kurulmalıdır; forwarded headers şu an varsayılan olarak işlenmez. Linux'ta anahtar şifreleme ve klasör erişim politikası ayrıca hazırlanmalıdır.

Hedef mimari: HTTPS/domain → Nginx → Kestrel → gelecekte private PostgreSQL ve bildirim servisi. DB kullanıcısında minimum yetki, kapalı DB portları, migration kontrolü, yedekleme/restore testi, log takibi ve health check gerçek ürün aşamasında eklenmelidir.

## CI

.github/workflows/ci.yml, GitHub push/pull_request üzerinde restore ve transitive NuGet audit, Release build, xUnit integration/unit test, dependency raporu ve publish artifact üretir. Read-only contents izni, 15 dakika timeout ve 7 gün artifact saklama kullanılır. Hosting deployment yapmaz.

Remote repo tanımlı değildir; GitHub Actions gerçekten çalıştırılmamıştır. Yerel eşdeğer komutlar doğrulanmıştır. Referans: [GitHub .NET build/test rehberi](https://docs.github.com/en/actions/tutorials/build-and-test-code/net), [setup-dotnet](https://github.com/actions/setup-dotnet).
