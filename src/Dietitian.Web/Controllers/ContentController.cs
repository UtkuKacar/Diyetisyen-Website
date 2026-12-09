using Dietitian.Application.Interfaces;
using Dietitian.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Dietitian.Web.Controllers;

public sealed class AboutController(IDietitianProfileService profile) : Controller
{
    [HttpGet("/hakkimda")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) => View(await profile.GetAsync(cancellationToken));
}

public sealed class ServicesController(IServiceCatalogService services) : Controller
{
    [HttpGet("/hizmetler")]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) => View(await services.GetActiveAsync(cancellationToken));

    [HttpGet("/hizmetler/{slug}")]
    public async Task<IActionResult> Detail(string slug, CancellationToken cancellationToken)
    {
        var service = await services.FindBySlugAsync(slug, cancellationToken);
        return service is null ? NotFound() : View(service);
    }
}

public sealed class BlogController(IBlogService blog) : Controller
{
    [HttpGet("/blog")]
    public async Task<IActionResult> Index(string? category, CancellationToken cancellationToken)
    {
        var all = await blog.GetPublishedAsync(cancellationToken: cancellationToken);
        var categories = all.Select(x => x.Category).DistinctBy(x => x.Id).ToArray();
        if (category is not null && !categories.Any(x => x.Slug == category)) return NotFound();
        return View(new BlogIndexViewModel(all.Where(x => category is null || x.Category.Slug == category).ToArray(), categories, category));
    }

    [HttpGet("/blog/{slug}")]
    public async Task<IActionResult> Detail(string slug, CancellationToken cancellationToken)
    {
        var post = await blog.FindBySlugAsync(slug, cancellationToken);
        if (post is null) return NotFound();
        var related = (await blog.GetPublishedAsync(cancellationToken: cancellationToken))
            .Where(x => x.Id != post.Id).OrderByDescending(x => x.Category.Id == post.Category.Id).Take(3).ToArray();
        return View(new BlogDetailViewModel(post, related));
    }
}

public sealed class LegalController : Controller
{
    [HttpGet("/kvkk")]
    public IActionResult PrivacyNotice() => View();
    [HttpGet("/gizlilik")]
    public IActionResult Privacy() => View();
}
