# Veri tasarımı — henüz uygulanmadı

MVP'de veritabanı bağlantısı kurulmayacak. Bir sentetik profil, 4–6 hizmet, 3–6 blog yazısı ve kategoriler seed verisinden gelecektir. Randevu/iletişim verileri thread-safe bellek içi koleksiyonlarda tutulacak ve süreç yeniden başladığında silinecektir.

Gelecekte PostgreSQL + EF Core / Npgsql:

| Tablo | Ana alanlar |
| --- | --- |
| DietitianProfiles | UUID Id, FullName, Title, Biography, ImageUrl, Email, Phone, Address |
| Services | UUID Id, Name, unique Slug, Description, ImageUrl, DisplayOrder, IsActive |
| BlogCategories | UUID Id, Name, unique Slug, IsActive |
| BlogPosts | UUID Id, CategoryId, Title, unique Slug, Summary, Content, ImageUrl, PublishedAtUtc, IsPublished |
| AppointmentRequests | UUID Id, ServiceId, FullName, Email, nullable Phone, PreferredDate, ConsultationType, Status, PrivacyNoticeVersion, CreatedAtUtc |
| ContactMessages | UUID Id, FullName, Email, Subject, Message, PrivacyNoticeVersion, CreatedAtUtc, IsRead |

Category → BlogPost ve Service → AppointmentRequest ilişkileri 1:N olacaktır. Geçmiş randevular için hizmet silme işlemi RESTRICT; hizmeti pasife alma tercih edilir. Yazısı bulunan kategori silme işlemi RESTRICT; yeniden atama veya pasife alma gerekir. FK ve unique slug indexleri tanımlanır. DATE tercih günü için, TIMESTAMPTZ UTC olay zamanları için kullanılır. Alan uzunlukları PROJECT_PLAN.md bölüm 6 ile uyumlu tutulur.

Migration, bağlantı bilgisi ve DB paketi henüz eklenmemiştir. Gelecekte connection string secret store üzerinden verilecek; production migration, yedekleme ve restore işlemleri kontrollü uygulanacaktır.
