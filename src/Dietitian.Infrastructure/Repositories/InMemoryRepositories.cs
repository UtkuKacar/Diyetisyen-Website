using Dietitian.Application.Interfaces;
using Dietitian.Domain.Entities;
using Dietitian.Infrastructure.Persistence.SeedData;

namespace Dietitian.Infrastructure.Repositories;

public sealed class InMemoryProfileRepository : IDietitianProfileRepository
{
    public Task<DietitianProfile> GetAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(DemoContent.Profile);
    }
}

public sealed class InMemoryServiceRepository : IServiceRepository
{
    public Task<IReadOnlyList<Service>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(DemoContent.Services);
    }
    public Task<Service?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(DemoContent.Services.FirstOrDefault(x => x.Id == id));
    }
}

public sealed class InMemoryBlogRepository : IBlogRepository
{
    public Task<IReadOnlyList<BlogPost>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return Task.FromResult(DemoContent.Posts);
    }
}

// Private, bounded storage: no PII read endpoint and no unbounded memory growth.
public sealed class InMemoryAppointmentRepository : IAppointmentRepository
{
    private readonly Lock _gate = new();
    private readonly List<AppointmentRequest> _requests = [];
    public Task<bool> TryAddAsync(AppointmentRequest request, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_gate)
        {
            if (_requests.Count >= 1000) return Task.FromResult(false);
            _requests.Add(request);
            return Task.FromResult(true);
        }
    }
}

public sealed class InMemoryContactRepository : IContactRepository
{
    private readonly Lock _gate = new();
    private readonly List<ContactMessage> _messages = [];
    public Task<bool> TryAddAsync(ContactMessage message, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        lock (_gate)
        {
            if (_messages.Count >= 1000) return Task.FromResult(false);
            _messages.Add(message);
            return Task.FromResult(true);
        }
    }
}
