namespace Weggy.Api.Models;

public class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Slug { get; set; } = string.Empty;

    /// <summary>
    /// Permite subcategorias (ex: "Roupa" -> "Roupa de Homem" -> "Camisolas").
    /// Null significa categoria de topo.
    /// </summary>
    public int? ParentCategoryId { get; set; }
    public Category? ParentCategory { get; set; }

    public ICollection<Category> SubCategories { get; set; } = new List<Category>();
    public ICollection<Item> Items { get; set; } = new List<Item>();
}
