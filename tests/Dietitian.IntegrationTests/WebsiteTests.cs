using System.Net;
using System.Text.RegularExpressions;
using Dietitian.Infrastructure.Persistence.SeedData;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.DataProtection;
using Xunit;

namespace Dietitian.IntegrationTests;

public sealed class WebsiteTests
{
    [Theory]
    [InlineData("/")]
    [InlineData("/hakkimda")]
    [InlineData("/hizmetler")]
    [InlineData("/hizmetler/bireysel-beslenme")]
    [InlineData("/blog")]
    [InlineData("/blog?category=mutfak-notlari")]
    [InlineData("/blog/kucuk-adimlar")]
    [InlineData("/randevu")]
    [InlineData("/iletisim")]
    [InlineData("/kvkk")]
    [InlineData("/gizlilik")]
    public async Task Pages_render_Turkish_semantic_HTML_with_unique_metadata(string path)
    {
        await using var factory = new SiteFactory();
        using var client = factory.Client();
        var response = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains("lang=\"tr\"", html);
        Assert.Single(Regex.Matches(html, "<h1(?: |>)"));
        Assert.Contains("name=\"description\"", html);
        Assert.Contains("rel=\"canonical\"", html);
        Assert.Contains("id=\"main-content\"", html);
        Assert.Contains("noindex", html);
    }

    [Theory]
    [InlineData("/missing-page")]
    [InlineData("/hizmetler/missing")]
    [InlineData("/blog/missing")]
    [InlineData("/blog?category=missing")]
    public async Task Unknown_routes_and_slugs_have_custom_404(string path)
    {
        await using var factory = new SiteFactory();
        using var client = factory.Client();
        var response = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Contains("Sayfa bulunamadı", await Decoded(response));
    }

    [Fact]
    public async Task Every_seeded_service_and_article_detail_is_reachable()
    {
        await using var factory = new SiteFactory();
        using var client = factory.Client();
        foreach (var service in DemoContent.Services)
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/hizmetler/" + service.Slug)).StatusCode);
        foreach (var post in DemoContent.Posts)
            Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/blog/" + post.Slug)).StatusCode);
    }

    [Theory]
    [InlineData("/randevu")]
    [InlineData("/iletisim")]
    public async Task Missing_antiforgery_token_is_rejected(string path)
    {
        await using var factory = new SiteFactory();
        using var client = factory.Client();
        var response = await client.PostAsync(path, new FormUrlEncodedContent([]));
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData("/randevu", "Talebiniz kaydedildi.")]
    [InlineData("/iletisim", "Mesajınız kaydedildi.")]
    public async Task Valid_forms_use_PRG_and_do_not_claim_email_delivery(string path, string expected)
    {
        await using var factory = new SiteFactory();
        using var client = factory.Client();
        var form = await ValidForm(client, path);
        var response = await client.PostAsync(path, new FormUrlEncodedContent(form));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(path, response.Headers.Location?.OriginalString);
        var destination = await client.GetAsync(response.Headers.Location);
        var html = await Decoded(destination);
        Assert.Contains(expected, html);
        Assert.Contains("E-posta bildirimi gönderilmez", html);
        Assert.Contains("silinir", html);
        Assert.DoesNotContain("demo@example.invalid\" value", html);
        Assert.DoesNotContain(expected, await Decoded(await client.GetAsync(path)));
    }

    [Fact]
    public async Task Invalid_appointment_preserves_errors_and_does_not_redirect()
    {
        await using var factory = new SiteFactory();
        using var client = factory.Client();
        var form = await ValidForm(client, "/randevu");
        form["ServiceId"] = Guid.NewGuid().ToString();
        form["PreferredDate"] = "2020-01-01";
        var response = await client.PostAsync("/randevu", new FormUrlEncodedContent(form));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await Decoded(response);
        Assert.Contains("Bugün veya gelecekte", html);
        Assert.Contains("aktif bir hizmet", html);
        Assert.DoesNotContain("Talebiniz kaydedildi.", html);
    }

    [Fact]
    public async Task Invalid_email_enum_and_privacy_are_rejected_by_server()
    {
        await using var factory = new SiteFactory();
        using var client = factory.Client();
        var form = await ValidForm(client, "/randevu");
        form["Email"] = "invalid";
        form["ConsultationType"] = "99";
        form["PrivacyNoticeRead"] = "false";
        var response = await client.PostAsync("/randevu", new FormUrlEncodedContent(form));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await Decoded(response);
        Assert.Contains("validation-summary-errors", html);
        Assert.Contains("Geçerli bir e-posta", html);
        Assert.Contains("aydınlatma metnini", html);
    }

    [Fact]
    public async Task Contact_input_is_encoded_when_redisplayed_and_honeypot_is_rejected()
    {
        await using var factory = new SiteFactory();
        using var client = factory.Client();
        var form = await ValidForm(client, "/iletisim");
        form["Subject"] = "<script>alert(1)</script>";
        form["Website"] = "bot.example.invalid";
        var response = await client.PostAsync("/iletisim", new FormUrlEncodedContent(form));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("<script>alert(1)</script>", html);
        Assert.Contains("&lt;script&gt;", html);
        Assert.DoesNotContain("Mesajınız kaydedildi.", await Decoded(response));
    }

    [Fact]
    public async Task Contact_length_limit_is_enforced_without_browser_validation()
    {
        await using var factory = new SiteFactory();
        using var client = factory.Client();
        var form = await ValidForm(client, "/iletisim");
        form["Message"] = new string('x', 2001);
        var response = await client.PostAsync("/iletisim", new FormUrlEncodedContent(form));
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("10–2000", await Decoded(response));
    }

    [Fact]
    public async Task Rate_limit_is_five_posts_per_policy_and_does_not_limit_GET()
    {
        await using var factory = new SiteFactory();
        using var client = factory.Client();
        var appointment = await ValidForm(client, "/randevu");
        for (var i = 0; i < 5; i++)
            Assert.Equal(HttpStatusCode.Redirect, (await client.PostAsync("/randevu", new FormUrlEncodedContent(appointment))).StatusCode);
        var rejected = await client.PostAsync("/randevu", new FormUrlEncodedContent(appointment));
        Assert.Equal(HttpStatusCode.TooManyRequests, rejected.StatusCode);
        Assert.True(rejected.Headers.Contains("Retry-After"));
        Assert.Contains("Kısa bir mola", await Decoded(rejected));
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/randevu")).StatusCode);
        Assert.Equal(HttpStatusCode.Redirect, (await client.PostAsync("/iletisim", new FormUrlEncodedContent(await ValidForm(client, "/iletisim")))).StatusCode);
    }

    [Fact]
    public async Task Security_headers_apply_to_HTML_and_static_assets()
    {
        await using var factory = new SiteFactory();
        using var client = factory.Client();
        foreach (var path in new[] { "/", "/css/site.css", "/images/bowl.webp", "/missing" })
        {
            var response = await client.GetAsync(path);
            Assert.Equal("DENY", response.Headers.GetValues("X-Frame-Options").Single());
            Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
            var policy = response.Headers.GetValues("Content-Security-Policy").Single();
            Assert.DoesNotContain("unsafe-inline", policy);
            Assert.DoesNotContain("unsafe-eval", policy);
            Assert.Contains("frame-ancestors 'none'", policy);
            Assert.True(response.Headers.Contains("Permissions-Policy"));
            Assert.Contains("noindex", response.Headers.GetValues("X-Robots-Tag").Single());
        }
    }

    [Fact]
    public async Task Sitemap_and_robots_are_valid_and_demo_is_disallowed()
    {
        await using var factory = new SiteFactory();
        using var client = factory.Client();
        Assert.Contains("Disallow: /", await client.GetStringAsync("/robots.txt"));
        var sitemap = System.Xml.Linq.XDocument.Parse(await client.GetStringAsync("/sitemap.xml"));
        Assert.Equal(20, sitemap.Root!.Elements().Count());
        Assert.DoesNotContain("missing", sitemap.ToString());
    }

    [Fact]
    public async Task Exceptions_render_500_without_stack_trace()
    {
        await using var factory = new SiteFactory();
        using var client = factory.Client();
        var response = await client.GetAsync("/test-only/failure");
        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        var html = await Decoded(response);
        Assert.Contains("İşlem tamamlanamadı", html);
        Assert.DoesNotContain("SyntheticInternalFailure", html);
        Assert.DoesNotContain("StackTrace", html);
    }

    [Fact]
    public async Task Production_https_has_HSTS_and_secure_antiforgery_cookie()
    {
        await using var factory = new SiteFactory(production: true);
        using var client = factory.Client();
        var response = await client.GetAsync("/randevu");
        Assert.True(response.StatusCode == HttpStatusCode.OK, string.Join("\n", factory.Logs.Messages));
        Assert.True(response.Headers.Contains("Strict-Transport-Security"));
        var cookie = response.Headers.GetValues("Set-Cookie").First(x => x.StartsWith("Denge.Antiforgery", StringComparison.Ordinal));
        Assert.Contains("secure", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("httponly", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("samesite=strict", cookie, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("no-store", response.Headers.CacheControl!.ToString());
    }

    [Fact]
    public async Task Oversized_body_is_rejected_before_form_parsing()
    {
        await using var factory = new SiteFactory();
        using var client = factory.Client();
        var response = await client.PostAsync("/iletisim", new FormUrlEncodedContent(new Dictionary<string, string> { ["Message"] = new string('x', 40000) }));
        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, response.StatusCode);
    }

    [Fact]
    public async Task Token_from_another_browser_cookie_cannot_be_reused()
    {
        await using var factory = new SiteFactory();
        using var first = factory.Client();
        using var second = factory.Client();
        var form = await ValidForm(first, "/iletisim");
        await second.GetAsync("/iletisim");
        Assert.Equal(HttpStatusCode.BadRequest, (await second.PostAsync("/iletisim", new FormUrlEncodedContent(form))).StatusCode);
    }

    private static async Task<string> Decoded(HttpResponseMessage response) => WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync());

    private static async Task<Dictionary<string, string>> ValidForm(HttpClient client, string path)
    {
        var html = await client.GetStringAsync(path);
        var tokenTag = Regex.Match(html, "<input[^>]+name=\"__RequestVerificationToken\"[^>]*>").Value;
        var token = WebUtility.HtmlDecode(Regex.Match(tokenTag, "value=\"([^\"]+)\"").Groups[1].Value);
        Assert.NotEmpty(token);
        var fields = new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = token, ["FullName"] = "Demo Danışan", ["Email"] = "demo@example.invalid",
            ["PrivacyNoticeRead"] = "true", ["Website"] = ""
        };
        if (path == "/randevu")
        {
            fields["ServiceId"] = DemoContent.Services[0].Id.ToString();
            fields["ConsultationType"] = "1";
            fields["PreferredDate"] = "2026-12-20";
        }
        else { fields["Subject"] = "Örnek konu"; fields["Message"] = "Bu yalnızca sentetik bir demo mesajıdır."; }
        return fields;
    }
}

public sealed class SiteFactory(bool production = false) : WebApplicationFactory<Program>
{
    public TestLogs Logs { get; } = new();
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureLogging(logging => logging.AddProvider(Logs));
        builder.UseEnvironment(production ? "Production" : "Development");
        builder.ConfigureAppConfiguration((_, config) => config.AddInMemoryCollection(new Dictionary<string, string?>
        {
            ["DataProtection:KeyPath"] = Path.Combine(Path.GetTempPath(), "DengeIntegrationTests", "keys"),
            ["AllowedHosts"] = "localhost;denge.test"
        }));
        builder.ConfigureServices(services =>
        {
            services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(Path.GetTempPath(), "DietitianWebsite", "keys")));
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(new TestClock());
            services.AddControllers().AddApplicationPart(typeof(FailureController).Assembly);
        });
    }
    public HttpClient Client() => CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, BaseAddress = new Uri(production ? "https://denge.test" : "https://localhost") });
    private sealed class TestClock : TimeProvider { public override DateTimeOffset GetUtcNow() => new(2026, 12, 9, 12, 0, 0, TimeSpan.Zero); }
}

public sealed class TestLogs : ILoggerProvider
{
    public System.Collections.Concurrent.ConcurrentQueue<string> Messages { get; } = new();
    public ILogger CreateLogger(string categoryName) => new CaptureLogger(Messages);
    public void Dispose() { }
    private sealed class CaptureLogger(System.Collections.Concurrent.ConcurrentQueue<string> messages) : ILogger
    {
        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
        public bool IsEnabled(LogLevel logLevel) => logLevel >= LogLevel.Warning;
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        { if (IsEnabled(logLevel)) messages.Enqueue(formatter(state, exception) + " " + exception); }
    }
}

// Registered by the test host only; never included in the web application.
public sealed class FailureController : Controller
{
    [HttpGet("/test-only/failure")]
    public IActionResult Fail() => throw new InvalidOperationException("SyntheticInternalFailure");
}
