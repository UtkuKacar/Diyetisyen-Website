using Dietitian.Application.DTOs;
using Dietitian.Application.Interfaces;
using Dietitian.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Dietitian.Web.Controllers;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
public sealed class ContactController(IContactService contacts, ILogger<ContactController> logger) : Controller
{
    [HttpGet("/iletisim")]
    public IActionResult Index() => View(new ContactViewModel());

    [HttpPost("/iletisim")]
    [EnableRateLimiting("contact")]
    [RequestSizeLimit(32768)]
    public async Task<IActionResult> Submit(ContactViewModel model, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(model.Website)) ModelState.AddModelError("", "Mesaj işlenemedi. Lütfen formu yeniden doldurun.");
        if (ModelState.IsValid)
        {
            var result = await contacts.SubmitAsync(new ContactInput(model.FullName, model.Email, model.Subject,
                model.Message, model.PrivacyNoticeRead), cancellationToken);
            if (result.Succeeded)
            {
                logger.LogInformation("Demo contact message stored in memory.");
                TempData["ContactSuccess"] = true;
                return RedirectToAction(nameof(Index));
            }
            foreach (var error in result.Errors) ModelState.AddModelError(error.Key, error.Value);
        }
        return View("Index", model);
    }
}
