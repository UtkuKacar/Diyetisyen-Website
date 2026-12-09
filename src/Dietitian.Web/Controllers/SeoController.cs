using System.Xml.Linq;
using Dietitian.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Dietitian.Web.Controllers;

public sealed class SeoController(IServiceCatalogService services, IBlogService blog, IConfiguration configuration) : Controller
{
    [HttpGet("/robots.txt")]
    public IActionResult Robots() => Content("User-agent: *\nDisallow: /\n", "text/plain");

    [HttpGet("/sitemap.xml")]
    public async Task<IActionResult> Sitemap(CancellationToken cancellationToken)
    {
        var origin = configuration["Site:BaseUrl"]!.TrimEnd('/');
        var paths = new List<string> { "/", "/hakkimda", "/hizmetler", "/blog", "/randevu", "/iletisim", "/kvkk", "/gizlilik" };
        paths.AddRange((await services.GetActiveAsync(cancellationToken)).Select(x => $"/hizmetler/{x.Slug}"));
        paths.AddRange((await blog.GetPublishedAsync(cancellationToken: cancellationToken)).Select(x => $"/blog/{x.Slug}"));
        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
        var xml = new XDocument(new XElement(ns + "urlset", paths.Select(x => new XElement(ns + "url", new XElement(ns + "loc", origin + x)))));
        return Content(xml.ToString(), "application/xml");
    }
}
