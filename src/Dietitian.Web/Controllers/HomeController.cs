using Microsoft.AspNetCore.Mvc;
using Dietitian.Application.Interfaces;
using Dietitian.Web.ViewModels;

namespace Dietitian.Web.Controllers;

public sealed class HomeController(IDietitianProfileService profile, IServiceCatalogService services, IBlogService blog) : Controller
{
    [HttpGet("/")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) => View(new HomeViewModel(
        await profile.GetAsync(cancellationToken), (await services.GetActiveAsync(cancellationToken)).Take(3).ToArray(),
        (await blog.GetPublishedAsync(cancellationToken: cancellationToken)).Take(3).ToArray()));

    [IgnoreAntiforgeryToken]
    [Route("/hata")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        Response.StatusCode = StatusCodes.Status500InternalServerError;
        return View();
    }

    [IgnoreAntiforgeryToken]
    [Route("/durum/{code:int}")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult StatusPage()
    {
        // No form-bound parameters: error rendering must also work after an unreadable body.
        if (Response.StatusCode is < 400 or > 599) Response.StatusCode = 404;
        return View("Status", Response.StatusCode);
    }
}
