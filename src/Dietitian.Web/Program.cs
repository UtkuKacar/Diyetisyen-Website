using System.Globalization;
using System.Threading.RateLimiting;
using Dietitian.Application.Interfaces;
using Dietitian.Application.Services;
using Dietitian.Infrastructure;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 32768);
var configuredKeyPath = builder.Configuration["DataProtection:KeyPath"];
if (builder.Environment.IsDevelopment() || !string.IsNullOrWhiteSpace(configuredKeyPath))
{
    var protection = builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(configuredKeyPath ?? Path.Combine(Path.GetTempPath(), "DietitianWebsite", "keys")))
        .SetApplicationName("DietitianWebsite");
    if (OperatingSystem.IsWindows()) protection.ProtectKeysWithDpapi();
}
var baseUrl = builder.Configuration["Site:BaseUrl"];
if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var siteUri) || siteUri.Scheme is not ("http" or "https"))
    throw new InvalidOperationException("Site:BaseUrl must be an absolute HTTP(S) URL.");

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddInMemoryInfrastructure();
builder.Services.AddScoped<IDietitianProfileService, DietitianProfileService>();
builder.Services.AddScoped<IServiceCatalogService, ServiceCatalogService>();
builder.Services.AddScoped<IBlogService, BlogService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IContactService, ContactService>();
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    options.ModelBindingMessageProvider.SetValueMustNotBeNullAccessor(_ => "Bu alan zorunludur.");
    options.ModelBindingMessageProvider.SetAttemptedValueIsInvalidAccessor((_, field) => $"{field} alanına geçerli bir değer girin.");
});
builder.Services.Configure<FormOptions>(options =>
{
    options.ValueCountLimit = 32;
    options.ValueLengthLimit = 4096;
    options.MultipartBodyLengthLimit = 32768;
});
builder.Services.AddAntiforgery(options =>
{
    options.Cookie.Name = "Denge.Antiforgery";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
});
builder.Services.Configure<CookieTempDataProviderOptions>(options =>
{
    options.Cookie.Name = "Denge.Feedback";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Strict;
    options.Cookie.SecurePolicy = builder.Environment.IsDevelopment() ? CookieSecurePolicy.SameAsRequest : CookieSecurePolicy.Always;
});
builder.Services.AddResponseCompression(options =>
{
    // Avoid HTTPS compression of pages containing antiforgery tokens.
    options.Providers.Add<BrotliCompressionProvider>();
    options.Providers.Add<GzipCompressionProvider>();
});
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    foreach (var name in new[] { "appointment", "contact" })
        options.AddPolicy(name, context => RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5, Window = TimeSpan.FromMinutes(10), QueueLimit = 0, AutoReplenishment = true
            }));
    options.OnRejected = (context, _) =>
    {
        context.HttpContext.Response.Headers.RetryAfter = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retry)
            ? Math.Ceiling(retry.TotalSeconds).ToString(CultureInfo.InvariantCulture) : "600";
        return ValueTask.CompletedTask;
    };
});

var app = builder.Build();
app.Use(async (context, next) =>
{
    var headers = context.Response.Headers;
    headers["Content-Security-Policy"] = "default-src 'self'; script-src 'self'; style-src 'self'; img-src 'self'; font-src 'self'; connect-src 'self'; object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'";
    headers["X-Content-Type-Options"] = "nosniff";
    headers["X-Frame-Options"] = "DENY";
    headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
    headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
    headers["X-Robots-Tag"] = "noindex, nofollow";
    if (context.Request.ContentLength > 32768)
    {
        context.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
        context.Response.ContentType = "text/plain; charset=utf-8";
        await context.Response.WriteAsync("İstek en fazla 32 KB olabilir.", context.RequestAborted);
        return;
    }
    await next(context);
});
app.UseExceptionHandler("/hata");
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseStatusCodePagesWithReExecute("/durum/{0}");
app.UseRequestLocalization(new RequestLocalizationOptions().SetDefaultCulture("tr-TR").AddSupportedCultures("tr-TR").AddSupportedUICultures("tr-TR"));
app.UseResponseCompression();
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = context => context.Context.Response.Headers.CacheControl = "public,max-age=604800"
});
app.UseRouting();
app.UseRateLimiter();
app.MapControllers();
app.Run();
public partial class Program;
