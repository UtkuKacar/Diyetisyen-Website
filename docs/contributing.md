# Katkı kuralları

- C# 14 ve .NET 10 kullanılır; arayüz Türkçe, tanımlayıcılar İngilizcedir.
- Domain bağımsızdır. Application yalnızca Domain'e; Infrastructure, Application ve Domain'e; Web, Application ve Infrastructure'a bağlıdır.
- Controller HTTP ve ViewModel/DTO eşlemesini, servis iş kurallarını, repository veri erişimini üstlenir.
- Repository sözleşmeleri küçük tutulur; CancellationToken ve asenkron I/O desteklenir.
- Demo kayıtları thread-safe, sınırlı bellek depolarında tutulur. Gerçek kişisel veri kullanılmaz.
- Form değişikliklerinde sunucu doğrulaması, antiforgery, PRG, boyut ve hız sınırları korunur. Kişisel veriler loglanmaz.
- Kullanıcı girdisi Razor ile encode edilir. Inline script/style ve Html.Raw kullanılmaz.
- Yeni bağımlılık ve görsellerin kaynak/lisans bilgileri kaydedilir.
- Değişiklikten sonra Release build ve ilgili testler çalıştırılır; doğrulama sınırları docs/quality.md içinde açıkça belirtilir.
