using Dietitian.Application.Interfaces;
using Dietitian.Domain.Entities;

namespace Dietitian.Application.Services;

public sealed class DietitianProfileService(IDietitianProfileRepository repository) : IDietitianProfileService
{
    public Task<DietitianProfile> GetAsync(CancellationToken cancellationToken = default) => repository.GetAsync(cancellationToken);
}

public sealed class ServiceCatalogService(IServiceRepository repository) : IServiceCatalogService
{
    public async Task<IReadOnlyList<Service>> GetActiveAsync(CancellationToken cancellationToken = default) =>
        (await repository.GetAllAsync(cancellationToken)).Where(x => x.IsActive).OrderBy(x => x.DisplayOrder).ToArray();

    public async Task<Service?> FindBySlugAsync(string slug, CancellationToken cancellationToken = default) =>
        (await GetActiveAsync(cancellationToken)).FirstOrDefault(x => x.Slug == slug);
}

public sealed class BlogService(IBlogRepository repository, TimeProvider timeProvider) : IBlogService
{
    public async Task<IReadOnlyList<BlogPost>> GetPublishedAsync(string? category = null, CancellationToken cancellationToken = default) =>
        (await repository.GetAllAsync(cancellationToken))
            .Where(x => x.IsPublished && x.Category.IsActive && x.PublishedAtUtc.HasValue && x.PublishedAtUtc <= timeProvider.GetUtcNow())
            .Where(x => category is null || x.Category.Slug == category)
            .OrderByDescending(x => x.PublishedAtUtc).ToArray();

    public async Task<BlogPost?> FindBySlugAsync(string slug, CancellationToken cancellationToken = default) =>
        (await GetPublishedAsync(cancellationToken: cancellationToken)).FirstOrDefault(x => x.Slug == slug);
}
