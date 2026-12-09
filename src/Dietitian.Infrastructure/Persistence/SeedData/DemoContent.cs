using Dietitian.Domain.Entities;

namespace Dietitian.Infrastructure.Persistence.SeedData;

public static class DemoContent
{
    public static readonly DietitianProfile Profile = new("Eylül Deniz", "Beslenme ve diyet danışmanlığı",
        "Beslenmeyi günlük yaşamın keyifli ve sürdürülebilir bir parçası olarak görüyorum. Alışkanlıklarınızı, tercihlerinizi ve yaşam ritminizi birlikte değerlendirerek size uygun adımları belirlemeyi önemsiyorum.",
        "/images/profile.webp", "merhaba@example.invalid", "Online ve yüz yüze görüşme",
        Array.AsReadOnly(new[] { "Günlük yaşamla uyumlu beslenme alışkanlıkları", "Esnek ve sürdürülebilir bir mutfak düzeni", "Kişisel tercihlere saygılı, açık iletişim" }));

    public static readonly IReadOnlyList<Service> Services = Array.AsReadOnly(new[]
    {
        MakeService(1, "Bireysel beslenme", "bireysel-beslenme", "Size, alışkanlıklarınıza ve günlük yaşamınıza uygun bir yol haritası.", "Her insanın günlük düzeni, tercihleri ve beklentileri farklıdır. Bireysel danışmanlık, bu farklılıkları birlikte anlamakla başlar.\n\nİlk görüşmede hedefler, günlük rutin ve beslenmeye yaklaşım konuşulur. Süreçte planın günlük yaşama uyumu düzenli olarak değerlendirilir.", "sprout", "bowl"),
        MakeService(2, "Online danışmanlık", "online-danismanlik", "Bulunduğunuz yerden, günlük düzeninize uyum sağlayan görüşmeler.", "Online danışmanlık, görüşmelerin uzaktan yapılmasını sağlayan bir çalışma biçimidir. Görüşme sıklığı ve uygun iletişim kanalı başlangıçta birlikte belirlenir.\n\nİnternet bağlantısı ve sessiz bir ortam görüşme için yeterlidir. Görüşmeye hazırlanırken günlük programınızı, beklentilerinizi ve konuşmak istediğiniz konuları not edebilirsiniz.", "laptop", "notebook"),
        MakeService(3, "Sporcu beslenmesi", "sporcu-beslenmesi", "Hareketli yaşamınıza eşlik eden, kişiye özel danışmanlık yaklaşımı.", "Antrenman düzeni, günlük yaşam ve kişisel tercihler bir arada değerlendirilir. Herkese uygulanan tek bir beslenme planı yerine bireysel ihtiyaçların uzmanla konuşulması hedeflenir.\n\nGörüşmelerde antrenman saatleri, öğün düzeni ve yemek hazırlığına ayrılabilen zaman birlikte ele alınır. Süreç, yaşamınızdaki değişikliklere göre yeniden değerlendirilir.", "activity", "table"),
        MakeService(4, "Ailede beslenme", "ailede-beslenme", "Sofranızda ortak alışkanlıklar, her birey için ayrı ihtiyaçlar.", "Ortak sofra düzeni, alışveriş ve yemek hazırlığı ailece ele alınabilecek başlıklardır. Danışmanlık yaklaşımı, aile üyelerinin yaşlarına ve tercihlerine saygı gösterir.\n\nHaftalık alışverişi birlikte planlamak, farklı damak zevklerine yer açmak ve hazırlık sorumluluklarını paylaşmak ortak rutinin bir parçasıdır.", "heart-handshake", "meal-prep"),
        MakeService(5, "Bitkisel beslenme", "bitkisel-beslenme", "Tercihlerinizi merkeze alan, çeşitliliği birlikte keşfeden bir süreç.", "Bitkisel ağırlıklı beslenmede alışverişten mutfak düzenine kadar pek çok günlük konu birlikte konuşulabilir. Tercihler, uygulanabilirlik ve çeşitlilik danışmanlığın başlangıç noktalarıdır.\n\nGörüşmelerde kullanılan malzemeler, yemek hazırlama alışkanlıkları ve günlük program ele alınır. Amaç, kişisel tercihlerin günlük yaşama nasıl uyarlanabileceğini birlikte değerlendirmektir.", "leaf", "harvest"),
        MakeService(6, "Kurumsal çalışmalar", "kurumsal-calismalar", "Ekipler için beslenme farkındalığı ve birlikte öğrenme atölyeleri.", "Kurumlara yönelik çalışma konuları arasında mutfak planlama, ofiste öğün düzeni ve gıda etiketlerini okuma atölyeleri bulunur. İçerik ve format kurumun ihtiyaçlarına göre görüşülür.\n\nAtölye başlıkları, süre ve katılım biçimi ekiplerin çalışma düzeni dikkate alınarak planlanır.", "users", "office")
    });

    public static readonly IReadOnlyList<BlogCategory> Categories = Array.AsReadOnly(new[]
    {
        new BlogCategory(Guid.Parse("20000000-0000-0000-0000-000000000001"), "Günlük yaşam", "gunluk-yasam"),
        new BlogCategory(Guid.Parse("20000000-0000-0000-0000-000000000002"), "Mutfak notları", "mutfak-notlari"),
        new BlogCategory(Guid.Parse("20000000-0000-0000-0000-000000000003"), "Farkındalık", "farkindalik")
    });

    public static readonly IReadOnlyList<BlogPost> Posts = Array.AsReadOnly(new[]
    {
        MakePost(1, 0, "Küçük adımlar, daha sürdürülebilir alışkanlıklar", "kucuk-adimlar", "Günlük rutininizde yer açabileceğiniz küçük değişiklikleri keşfetmek üzerine.", "Yeni bir alışkanlığı düşünürken hayatınızda nereye oturacağını sormak iyi bir başlangıçtır. Bir anda bütün rutini değiştirmeye çalışmak yerine uygulanabilir bir adım seçebilirsiniz.\n\nBaşlangıç noktanızı keşfedin\nBir hafta boyunca yemek hazırlamaya ayırabildiğiniz zamanı ve gün içindeki düzeninizi gözlemleyin. Bu bir başarı testi değil, kendinizi tanıma fırsatıdır.\n\nSize uygun olanı seçin\nÖrneğin alışveriş listesini bir gün önceden hazırlamak veya mutfakta kullanacağınız malzemeleri düzenlemek gibi bir adımla başlayabilirsiniz.\n\nSüreci yeniden değerlendirin\nBir alışkanlık günlük yaşama uymuyorsa onu yeniden düzenlemek mümkündür. Küçük adımınızı birkaç gün deneyip neyin kolay, neyin zor geldiğini not ederek başlayabilirsiniz.", "table"),
        MakePost(2, 1, "Haftalık mutfak planını sadeleştirmek", "haftalik-mutfak-plani", "Alışveriş listesinden hazırlık zamanına, mutfakta daha düzenli bir hafta.", "Mutfak planı, her günü en ince ayrıntısına kadar belirlemek zorunda değildir. Evdeki malzemelere bakmak ve yoğun günleri önceden fark etmek hazırlığı kolaylaştırabilir.\n\nÖnce elinizdekilere bakın\nDolap ve buzdolabındaki malzemeleri listeleyin. Saklama koşullarını ve son tüketim tarihlerini ambalaj bilgisine göre kontrol edin.\n\nEsnek bir liste hazırlayın\nHaftanın programına uygun birkaç yemek fikri seçin. Planınızı beklenmeyen günlere yer bırakacak kadar esnek tutun.", "meal-prep"),
        MakePost(3, 2, "Sofrada kendinize alan açın", "sofrada-kendinize-alan", "Yoğun bir günün içinde yemek deneyimine dikkatle bakmak.", "Gün içindeki koşturmaca bazen yemek zamanlarını da hızlandırır. Sofraya otururken ortamı ve o anki deneyiminizi fark etmek için küçük bir mola verebilirsiniz.\n\nDeneyiminize dikkat edin\nYemeğin kokusu, dokusu ve rengi gibi ayrıntıları gözlemleyin. Her öğünü aynı şekilde geçirmek zorunda değilsiniz; dikkatinizi çekebilen küçük ayrıntılara yer vermeniz yeterlidir.\n\nYargılamadan gözlemleyin\nBeslenme deneyimi herkes için farklıdır. Zorlayıcı düşünceler veya sağlıkla ilgili kaygılar yaşıyorsanız ilgili uzmandan kişisel destek alın.", "bowl"),
        MakePost(4, 1, "Mevsimin renklerini mutfağa taşımak", "mevsimin-renkleri", "Pazar alışverişini ve farklı malzemelerle yemek hazırlamayı keşfedin.", "Mevsim ürünlerini tanımak, mutfakta yeni tarifler denemek için bir ilham kaynağı olabilir. Bulunduğunuz yer ve mevsim, ulaşabildiğiniz ürünleri etkiler.\n\nAlışverişte merakınıza yer açın\nDaha önce kullanmadığınız bir malzemenin nasıl hazırlandığını araştırın. Alerjiniz veya özel bir sağlık durumunuz varsa size uygunluğu konusunda uzmanla görüşün.\n\nİsrafı azaltan hazırlık\nYalnızca kullanabileceğiniz miktarda alışveriş yapmak ve gıdaları ambalaj talimatlarına göre saklamak planlamanın bir parçasıdır.", "harvest"),
        MakePost(5, 0, "İlk danışmanlık görüşmesine hazırlanırken", "ilk-gorusme", "Beklentilerinizi ve sorularınızı düşünmek için kısa bir rehber.", "İlk görüşmeden önce danışmanlıktan ne beklediğinizi düşünmek, konuşmaya bir başlangıç noktası sağlar. Günlük düzeninizi ve merak ettiğiniz konuları kendiniz için not edebilirsiniz.\n\nSorularınıza yer açın\nGörüşmelerin nasıl ilerleyeceğini, iletişim yöntemini ve sonraki adımları uzmana sorabilirsiniz.\n\nBilgi paylaşımını güvenli tutun\nİlk iletişimde görüşmek istediğiniz konuyu kısaca belirtmeniz yeterlidir. Tahlil, tanı veya sağlık geçmişi gibi ayrıntıları iletişim formuna yazmayın; gerekli bilgi paylaşımı görüşmede ele alınabilir.", "notebook"),
        MakePost(6, 2, "Beslenme bilgisini değerlendirirken", "beslenme-bilgisi", "Bir içerikle karşılaştığınızda kaynağına ve kapsamına bakmak üzerine.", "Beslenme hakkında çok farklı içeriklerle karşılaşabilirsiniz. İçeriği kimin hazırladığına, ne zaman yayımlandığına ve hangi kaynağa dayandığına bakmak değerlendirmeye yardımcı olur.\n\nKesin vaatlere dikkat edin\nBir içerik herkes için aynı sonucu vaat ediyorsa kapsamını sorgulayın. Bir kişinin deneyimi, herkesin ihtiyacını temsil etmez.\n\nKişisel soruları uzmana taşıyın\nGenel içerikler kişisel değerlendirme yerine geçmez. Kendi durumunuza ilişkin sorularınızı bir diyetisyenle görüşmek, okuduklarınızı günlük yaşamınızla birlikte ele almanıza yardımcı olur.", "office")
    });

    private static Service MakeService(int n, string name, string slug, string summary, string description, string icon, string image) =>
        new(Guid.Parse($"10000000-0000-0000-0000-{n:000000000000}"), name, slug, summary, description, icon, $"/images/{image}.webp", n, ImageAlt: DescribeImage(image));

    private static BlogPost MakePost(int n, int category, string title, string slug, string summary, string content, string image) =>
        new(Guid.Parse($"30000000-0000-0000-0000-{n:000000000000}"), Categories[category], title, slug, summary, content,
            $"/images/{image}.webp", new DateTimeOffset(2026, 11, 24 - n * 2, 9, 0, 0, TimeSpan.Zero), Math.Max(1, (int)Math.Ceiling(content.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length / 180d)), ImageAlt: DescribeImage(image));

    private static string DescribeImage(string image) => image switch
    {
        "bowl" => "Avokado, nohut, domates ve yeşilliklerle hazırlanmış salata kasesi",
        "meal-prep" => "Sebze, tahıl ve baklagillerle hazırlanmış üç cam öğün kabı",
        "profile" => "Ahşap kesme tahtasında taze yeşillik hazırlayan eller",
        "table" => "Meyveli yoğurt, yulaf ve kahveyle hazırlanmış kahvaltı sofrası",
        "harvest" => "Pazar tezgâhında sergilenen brokoli, havuç ve mevsim sebzeleri",
        "notebook" => "Çalışma masasında açık defter, kalem ve kahve fincanı",
        "office" => "Dizüstü bilgisayarın yanında, beyaz kasede hazırlanmış öğle yemeği",
        _ => "Beslenme danışmanlığı"
    };
}
