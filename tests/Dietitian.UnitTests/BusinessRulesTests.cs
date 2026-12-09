using Dietitian.Application.DTOs;
using Dietitian.Application.Interfaces;
using Dietitian.Application.Services;
using Dietitian.Domain.Entities;
using Dietitian.Domain.Enums;
using Dietitian.Infrastructure.Persistence.SeedData;
using Dietitian.Infrastructure.Repositories;
using Xunit;

namespace Dietitian.UnitTests;

public sealed class BusinessRulesTests
{
    private readonly FixedClock _clock = new(new DateTimeOffset(2026, 12, 9, 22, 30, 0, TimeSpan.Zero));
    private static AppointmentInput ValidInput() => new("Demo Danışan", "demo@example.invalid", null,
        DemoContent.Services[0].Id, new DateOnly(2026, 12, 10), ConsultationType.Online, true);

    [Fact]
    public async Task Valid_appointment_is_pending_and_trimmed_without_personal_data_in_result()
    {
        var store = new AppointmentSpy();
        var service = new AppointmentService(new InMemoryServiceRepository(), store, _clock);
        var result = await service.SubmitAsync(ValidInput() with { FullName = " Demo Danışan ", Phone = " " });
        Assert.True(result.Succeeded);
        var saved = Assert.Single(store.Items);
        Assert.Equal("Demo Danışan", saved.FullName);
        Assert.Null(saved.Phone);
        Assert.Equal(AppointmentStatus.Pending, saved.Status);
        Assert.Equal("demo-v1", saved.PrivacyNoticeVersion);
        Assert.Equal(_clock.GetUtcNow(), saved.CreatedAtUtc);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public async Task Yesterday_in_Istanbul_is_rejected_even_when_UTC_day_is_earlier()
    {
        var store = new AppointmentSpy();
        var result = await new AppointmentService(new InMemoryServiceRepository(), store, _clock)
            .SubmitAsync(ValidInput() with { PreferredDate = new DateOnly(2026, 12, 9) });
        Assert.False(result.Succeeded);
        Assert.Contains("PreferredDate", result.Errors.Keys);
        Assert.Empty(store.Items);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Missing_or_inactive_service_cannot_be_booked(bool inactive)
    {
        var repository = new ServiceStub(inactive ? [DemoContent.Services[0] with { IsActive = false }] : []);
        var store = new AppointmentSpy();
        var result = await new AppointmentService(repository, store, _clock).SubmitAsync(ValidInput());
        Assert.False(result.Succeeded);
        Assert.Contains("ServiceId", result.Errors.Keys);
        Assert.Empty(store.Items);
    }

    [Fact]
    public async Task Undefined_enum_and_unread_notice_are_rejected()
    {
        var store = new AppointmentSpy();
        var result = await new AppointmentService(new InMemoryServiceRepository(), store, _clock)
            .SubmitAsync(ValidInput() with { ConsultationType = (ConsultationType)99, PrivacyNoticeRead = false });
        Assert.Contains("ConsultationType", result.Errors.Keys);
        Assert.Contains("PrivacyNoticeRead", result.Errors.Keys);
        Assert.Empty(store.Items);
    }

    [Fact]
    public async Task Application_validates_email_and_length_without_MVC()
    {
        var result = await new AppointmentService(new InMemoryServiceRepository(), new AppointmentSpy(), _clock)
            .SubmitAsync(ValidInput() with { Email = "invalid", FullName = new string('x', 101) });
        Assert.Contains("Email", result.Errors.Keys);
        Assert.Contains("FullName", result.Errors.Keys);
    }

    [Fact]
    public async Task Published_blog_excludes_drafts_future_dates_missing_dates_and_disabled_categories()
    {
        var visible = DemoContent.Posts[0];
        var items = new[] { visible, visible with { IsPublished = false }, visible with { PublishedAtUtc = null },
            visible with { PublishedAtUtc = _clock.GetUtcNow().AddDays(1) }, visible with { Category = visible.Category with { IsActive = false } } };
        var service = new BlogService(new BlogStub(items), _clock);
        Assert.Equal(visible, Assert.Single(await service.GetPublishedAsync()));
        Assert.Empty(await service.GetPublishedAsync("missing"));
        Assert.Null(await service.FindBySlugAsync("missing"));
    }

    [Fact]
    public async Task Draft_slug_is_not_exposed()
    {
        var draft = DemoContent.Posts[0] with { IsPublished = false };
        Assert.Null(await new BlogService(new BlogStub([draft]), _clock).FindBySlugAsync(draft.Slug));
    }

    [Fact]
    public async Task Inactive_service_is_not_listed_or_resolved_by_slug()
    {
        var inactive = DemoContent.Services[0] with { IsActive = false };
        var service = new ServiceCatalogService(new ServiceStub([inactive]));
        Assert.Empty(await service.GetActiveAsync());
        Assert.Null(await service.FindBySlugAsync(inactive.Slug));
    }

    [Fact]
    public async Task Valid_contact_is_stored_and_invalid_contact_is_not()
    {
        var store = new ContactSpy();
        var service = new ContactService(store, _clock);
        var valid = new ContactInput(" Demo Kişi ", "demo@example.invalid", " Örnek konu ", " Bu sentetik bir demo mesajıdır. ", true);
        Assert.True((await service.SubmitAsync(valid)).Succeeded);
        Assert.Equal("Örnek konu", Assert.Single(store.Items).Subject);
        var rejected = await service.SubmitAsync(valid with { Message = " ", PrivacyNoticeRead = false });
        Assert.False(rejected.Succeeded);
        Assert.Single(store.Items);
        Assert.Contains("Message", rejected.Errors.Keys);
    }

    [Fact]
    public async Task Bounded_repository_rejects_overflow_under_concurrent_writes()
    {
        var store = new InMemoryAppointmentRepository();
        var request = new AppointmentRequest(Guid.NewGuid(), DemoContent.Services[0].Id, "Demo", "demo@example.invalid", null,
            new DateOnly(2026, 12, 10), ConsultationType.Online, AppointmentStatus.Pending, "demo-v1", _clock.GetUtcNow());
        var results = await Task.WhenAll(Enumerable.Range(0, 1100).Select(_ => Task.Run(() => store.TryAddAsync(request with { Id = Guid.NewGuid() }))));
        Assert.Equal(1000, results.Count(x => x));
        Assert.Equal(100, results.Count(x => !x));
    }

    [Fact]
    public async Task Cancellation_does_not_create_a_record()
    {
        var store = new AppointmentSpy();
        await Assert.ThrowsAsync<OperationCanceledException>(() => new AppointmentService(new InMemoryServiceRepository(), store, _clock)
            .SubmitAsync(ValidInput(), new CancellationToken(true)));
        Assert.Empty(store.Items);
    }

    [Fact]
    public async Task Capacity_failure_is_returned_as_validation_result()
    {
        var result = await new AppointmentService(new InMemoryServiceRepository(), new AppointmentSpy { Accept = false }, _clock).SubmitAsync(ValidInput());
        Assert.False(result.Succeeded);
        Assert.Contains("", result.Errors.Keys);
    }

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider { public override DateTimeOffset GetUtcNow() => now; }
    private sealed class ServiceStub(IReadOnlyList<Service> items) : IServiceRepository
    {
        public Task<IReadOnlyList<Service>> GetAllAsync(CancellationToken cancellationToken = default) => Task.FromResult(items);
        public Task<Service?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default) => Task.FromResult(items.FirstOrDefault(x => x.Id == id));
    }
    private sealed class BlogStub(IReadOnlyList<BlogPost> items) : IBlogRepository
    {
        public Task<IReadOnlyList<BlogPost>> GetAllAsync(CancellationToken cancellationToken = default) => Task.FromResult(items);
    }
    private sealed class AppointmentSpy : IAppointmentRepository
    {
        public bool Accept { get; init; } = true;
        public List<AppointmentRequest> Items { get; } = [];
        public Task<bool> TryAddAsync(AppointmentRequest request, CancellationToken cancellationToken = default)
        { if (Accept) Items.Add(request); return Task.FromResult(Accept); }
    }
    private sealed class ContactSpy : IContactRepository
    {
        public List<ContactMessage> Items { get; } = [];
        public Task<bool> TryAddAsync(ContactMessage message, CancellationToken cancellationToken = default)
        { Items.Add(message); return Task.FromResult(true); }
    }
}
