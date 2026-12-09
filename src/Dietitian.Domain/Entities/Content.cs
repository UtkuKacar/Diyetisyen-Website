namespace Dietitian.Domain.Entities;

public sealed record DietitianProfile(string FullName, string Title, string Biography, string ImageUrl,
    string Email, string Address, IReadOnlyList<string> Education);

public sealed record Service(Guid Id, string Name, string Slug, string Summary, string Description,
    string Icon, string ImageUrl, int DisplayOrder, bool IsActive = true, string ImageAlt = "");

public sealed record BlogCategory(Guid Id, string Name, string Slug, bool IsActive = true);

public sealed record BlogPost(Guid Id, BlogCategory Category, string Title, string Slug, string Summary,
    string Content, string ImageUrl, DateTimeOffset? PublishedAtUtc, int ReadingMinutes, bool IsPublished = true, string ImageAlt = "");
