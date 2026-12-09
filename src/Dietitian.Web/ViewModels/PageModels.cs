using Dietitian.Domain.Entities;

namespace Dietitian.Web.ViewModels;

public sealed record HomeViewModel(DietitianProfile Profile, IReadOnlyList<Service> Services, IReadOnlyList<BlogPost> Posts);
public sealed record BlogIndexViewModel(IReadOnlyList<BlogPost> Posts, IReadOnlyList<BlogCategory> Categories, string? Category);
public sealed record BlogDetailViewModel(BlogPost Post, IReadOnlyList<BlogPost> Related);
public sealed record SectionHeader(string Eyebrow, string Title, string? Description = null);
public sealed record HeroViewModel(string Eyebrow, string Title, string Description);
public sealed record Breadcrumb(string Title, string? ParentTitle = null, string? ParentUrl = null);
