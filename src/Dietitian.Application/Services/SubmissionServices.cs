using System.ComponentModel.DataAnnotations;
using Dietitian.Application.DTOs;
using Dietitian.Application.Interfaces;
using Dietitian.Domain.Entities;
using Dietitian.Domain.Enums;

namespace Dietitian.Application.Services;

public static class BusinessDate
{
    private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");
    public static DateOnly Today(TimeProvider clock) => DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(clock.GetUtcNow(), Zone).DateTime);
}

internal static class SubmissionValidation
{
    public const string PrivacyVersion = "demo-v1";
    public static Dictionary<string, string> Validate(object input, bool privacyRead)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(input, new ValidationContext(input), results, true);
        var errors = results.GroupBy(x => x.MemberNames.FirstOrDefault() ?? "")
            .ToDictionary(x => x.Key, x => x.First().ErrorMessage ?? "Alanı kontrol edin.");
        if (!privacyRead) errors["PrivacyNoticeRead"] = "Aydınlatma metnini okuduğunuzu belirtin.";
        return errors;
    }
}

public sealed class AppointmentService(IServiceRepository services, IAppointmentRepository repository, TimeProvider clock) : IAppointmentService
{
    public async Task<SubmissionResult> SubmitAsync(AppointmentInput input, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var errors = SubmissionValidation.Validate(input, input.PrivacyNoticeRead);
        if (input.PreferredDate < BusinessDate.Today(clock)) errors[nameof(input.PreferredDate)] = "Bugün veya gelecekte bir tarih seçin.";
        var service = await services.FindByIdAsync(input.ServiceId, cancellationToken);
        if (service is null || !service.IsActive) errors[nameof(input.ServiceId)] = "Geçerli ve aktif bir hizmet seçin.";
        if (errors.Count > 0) return new(false, errors);
        var request = new AppointmentRequest(Guid.NewGuid(), input.ServiceId, input.FullName.Trim(), input.Email.Trim(),
            string.IsNullOrWhiteSpace(input.Phone) ? null : input.Phone.Trim(), input.PreferredDate, input.ConsultationType,
            AppointmentStatus.Pending, SubmissionValidation.PrivacyVersion, clock.GetUtcNow());
        return await repository.TryAddAsync(request, cancellationToken) ? SubmissionResult.Success()
            : SubmissionResult.Failure("", "Kayıt kapasitesine ulaşıldı. Lütfen daha sonra deneyin.");
    }
}

public sealed class ContactService(IContactRepository repository, TimeProvider clock) : IContactService
{
    public async Task<SubmissionResult> SubmitAsync(ContactInput input, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var errors = SubmissionValidation.Validate(input, input.PrivacyNoticeRead);
        if (errors.Count > 0) return new(false, errors);
        var message = new ContactMessage(Guid.NewGuid(), input.FullName.Trim(), input.Email.Trim(), input.Subject.Trim(),
            input.Message.Trim(), SubmissionValidation.PrivacyVersion, clock.GetUtcNow());
        return await repository.TryAddAsync(message, cancellationToken) ? SubmissionResult.Success()
            : SubmissionResult.Failure("", "Kayıt kapasitesine ulaşıldı. Lütfen daha sonra deneyin.");
    }
}
