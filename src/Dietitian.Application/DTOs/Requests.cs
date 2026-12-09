using System.ComponentModel.DataAnnotations;
using Dietitian.Domain.Enums;

namespace Dietitian.Application.DTOs;

public sealed record AppointmentInput(
    [property: Required(ErrorMessage = "Ad soyad zorunludur."), StringLength(100, MinimumLength = 2, ErrorMessage = "Ad soyad 2–100 karakter olmalıdır.")] string FullName,
    [property: Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin."), StringLength(254)] string Email,
    [property: StringLength(20), RegularExpression(@"^[+0-9() \-]*$", ErrorMessage = "Telefon numarasını kontrol edin.")] string? Phone,
    Guid ServiceId, DateOnly PreferredDate,
    [property: EnumDataType(typeof(ConsultationType), ErrorMessage = "Görüşme türünü seçin.")] ConsultationType ConsultationType,
    bool PrivacyNoticeRead);

public sealed record ContactInput(
    [property: Required(ErrorMessage = "Ad soyad zorunludur."), StringLength(100, MinimumLength = 2)] string FullName,
    [property: Required(ErrorMessage = "E-posta zorunludur."), EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin."), StringLength(254)] string Email,
    [property: Required(ErrorMessage = "Konu zorunludur."), StringLength(150, MinimumLength = 3)] string Subject,
    [property: Required(ErrorMessage = "Mesaj zorunludur."), StringLength(2000, MinimumLength = 10)] string Message,
    bool PrivacyNoticeRead);

public sealed record SubmissionResult(bool Succeeded, IReadOnlyDictionary<string, string> Errors)
{
    public static SubmissionResult Success() => new(true, new Dictionary<string, string>());
    public static SubmissionResult Failure(string field, string error) => new(false, new Dictionary<string, string> { [field] = error });
}
