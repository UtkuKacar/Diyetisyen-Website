using Dietitian.Application.DTOs;
using Dietitian.Domain.Entities;

namespace Dietitian.Application.Interfaces;

public interface IDietitianProfileService
{
    Task<DietitianProfile> GetAsync(CancellationToken cancellationToken = default);
}
public interface IServiceCatalogService
{
    Task<IReadOnlyList<Service>> GetActiveAsync(CancellationToken cancellationToken = default);
    Task<Service?> FindBySlugAsync(string slug, CancellationToken cancellationToken = default);
}
public interface IBlogService
{
    Task<IReadOnlyList<BlogPost>> GetPublishedAsync(string? category = null, CancellationToken cancellationToken = default);
    Task<BlogPost?> FindBySlugAsync(string slug, CancellationToken cancellationToken = default);
}
public interface IAppointmentService
{
    Task<SubmissionResult> SubmitAsync(AppointmentInput input, CancellationToken cancellationToken = default);
}
public interface IContactService
{
    Task<SubmissionResult> SubmitAsync(ContactInput input, CancellationToken cancellationToken = default);
}
