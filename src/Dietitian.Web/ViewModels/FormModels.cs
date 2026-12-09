using System.ComponentModel.DataAnnotations;
using Dietitian.Domain.Entities;
using Dietitian.Domain.Enums;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Dietitian.Web.ViewModels;

[AttributeUsage(AttributeTargets.Property)]
public sealed class MustBeTrueAttribute : ValidationAttribute
{
    public override bool IsValid(object? value) => value is true;
}

public sealed class AppointmentViewModel
{
    [Required(ErrorMessage = "Ad soyadınızı girin."), StringLength(100, MinimumLength = 2, ErrorMessage = "Ad soyad 2–100 karakter olmalıdır."), Display(Name = "Ad soyad")]
    public string FullName { get; set; } = "";
    [Required(ErrorMessage = "E-posta adresinizi girin."), EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin."), StringLength(254, ErrorMessage = "E-posta en fazla 254 karakter olabilir."), Display(Name = "E-posta")]
    public string Email { get; set; } = "";
    [StringLength(20, ErrorMessage = "Telefon en fazla 20 karakter olabilir."), RegularExpression(@"^[+0-9() \-]*$", ErrorMessage = "Telefon numarasını kontrol edin."), Display(Name = "Telefon (isteğe bağlı)")]
    public string? Phone { get; set; }
    [Required(ErrorMessage = "Bir hizmet seçin."), Display(Name = "İlgilendiğiniz hizmet")]
    public Guid? ServiceId { get; set; }
    [Required(ErrorMessage = "Tercih ettiğiniz tarihi seçin."), DataType(DataType.Date), Display(Name = "Tercih ettiğiniz tarih")]
    public DateOnly? PreferredDate { get; set; }
    [Required(ErrorMessage = "Görüşme türünü seçin."), EnumDataType(typeof(ConsultationType), ErrorMessage = "Geçerli bir görüşme türü seçin."), Display(Name = "Görüşme türü")]
    public ConsultationType? ConsultationType { get; set; }
    [MustBeTrue(ErrorMessage = "Lütfen aydınlatma metnini okuduğunuzu belirtin.")]
    public bool PrivacyNoticeRead { get; set; }
    [StringLength(200)] public string? Website { get; set; }
    [BindNever] public IReadOnlyList<Service> Services { get; set; } = [];
    [BindNever] public DateOnly Today { get; set; }
}

public sealed class ContactViewModel
{
    [Required(ErrorMessage = "Ad soyadınızı girin."), StringLength(100, MinimumLength = 2, ErrorMessage = "Ad soyad 2–100 karakter olmalıdır."), Display(Name = "Ad soyad")]
    public string FullName { get; set; } = "";
    [Required(ErrorMessage = "E-posta adresinizi girin."), EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin."), StringLength(254, ErrorMessage = "E-posta en fazla 254 karakter olabilir."), Display(Name = "E-posta")]
    public string Email { get; set; } = "";
    [Required(ErrorMessage = "Bir konu girin."), StringLength(150, MinimumLength = 3, ErrorMessage = "Konu 3–150 karakter olmalıdır."), Display(Name = "Konu")]
    public string Subject { get; set; } = "";
    [Required(ErrorMessage = "Mesajınızı girin."), StringLength(2000, MinimumLength = 10, ErrorMessage = "Mesaj 10–2000 karakter olmalıdır."), Display(Name = "Mesajınız")]
    public string Message { get; set; } = "";
    [MustBeTrue(ErrorMessage = "Lütfen aydınlatma metnini okuduğunuzu belirtin.")]
    public bool PrivacyNoticeRead { get; set; }
    [StringLength(200)] public string? Website { get; set; }
}
