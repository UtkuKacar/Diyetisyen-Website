using Dietitian.Domain.Enums;

namespace Dietitian.Domain.Entities;

public sealed record AppointmentRequest(Guid Id, Guid ServiceId, string FullName, string Email,
    string? Phone, DateOnly PreferredDate, ConsultationType ConsultationType,
    AppointmentStatus Status, string PrivacyNoticeVersion, DateTimeOffset CreatedAtUtc);

public sealed record ContactMessage(Guid Id, string FullName, string Email, string Subject,
    string Message, string PrivacyNoticeVersion, DateTimeOffset CreatedAtUtc, bool IsRead = false);
