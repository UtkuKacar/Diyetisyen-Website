using Dietitian.Application.DTOs;
using Dietitian.Application.Interfaces;
using Dietitian.Application.Services;
using Dietitian.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Dietitian.Web.Controllers;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class AppointmentController(IServiceCatalogService catalog, IAppointmentService appointments,
    TimeProvider clock, ILogger<AppointmentController> logger) : Controller
{
    [HttpGet("/randevu")]
    public async Task<IActionResult> Index(string? service, CancellationToken cancellationToken)
    {
        var selected = service is null ? null : await catalog.FindBySlugAsync(service, cancellationToken);
        return View(await PrepareAsync(new() { ServiceId = selected?.Id }, cancellationToken));
    }

    [HttpPost("/randevu")]
    [EnableRateLimiting("appointment")]
    [RequestSizeLimit(32768)]
    public async Task<IActionResult> Submit(AppointmentViewModel model, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(model.Website)) ModelState.AddModelError("", "Talep işlenemedi. Lütfen formu yeniden doldurun.");
        if (ModelState.IsValid)
        {
            var input = new AppointmentInput(model.FullName, model.Email, model.Phone, model.ServiceId!.Value,
                model.PreferredDate!.Value, model.ConsultationType!.Value, model.PrivacyNoticeRead);
            var result = await appointments.SubmitAsync(input, cancellationToken);
            if (result.Succeeded)
            {
                logger.LogInformation("Demo appointment request stored in memory.");
                TempData["AppointmentSuccess"] = true;
                return RedirectToAction(nameof(Index));
            }
            foreach (var error in result.Errors) ModelState.AddModelError(error.Key, error.Value);
        }
        return View("Index", await PrepareAsync(model, cancellationToken));
    }

    private async Task<AppointmentViewModel> PrepareAsync(AppointmentViewModel model, CancellationToken cancellationToken)
    {
        model.Services = await catalog.GetActiveAsync(cancellationToken);
        model.Today = BusinessDate.Today(clock);
        return model;
    }
}
