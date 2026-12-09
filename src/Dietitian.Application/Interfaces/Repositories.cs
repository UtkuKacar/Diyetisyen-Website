using Dietitian.Domain.Entities;

namespace Dietitian.Application.Interfaces;

public interface IDietitianProfileRepository
{
    Task<DietitianProfile> GetAsync(CancellationToken cancellationToken = default);
}
public interface IServiceRepository
{
    Task<IReadOnlyList<Service>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Service?> FindByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
public interface IBlogRepository
{
    Task<IReadOnlyList<BlogPost>> GetAllAsync(CancellationToken cancellationToken = default);
}
public interface IAppointmentRepository
{
    Task<bool> TryAddAsync(AppointmentRequest request, CancellationToken cancellationToken = default);
}
public interface IContactRepository
{
    Task<bool> TryAddAsync(ContactMessage message, CancellationToken cancellationToken = default);
}
