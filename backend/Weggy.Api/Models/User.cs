using Microsoft.AspNetCore.Identity;

namespace Weggy.Api.Models;

/// <summary>
/// Utilizador da plataforma. Estende o IdentityUser para aproveitar
/// autenticação, hashing de password e gestão de roles do ASP.NET Identity.
/// </summary>
public class User : IdentityUser<Guid>
{
    public string DisplayName { get; set; } = string.Empty;

    public string? AvatarUrl { get; set; }

    public string? Bio { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navegação
    public ICollection<Item> Items { get; set; } = new List<Item>();
}
