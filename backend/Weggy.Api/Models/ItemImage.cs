namespace Weggy.Api.Models;

public class ItemImage
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid ItemId { get; set; }
    public Item Item { get; set; } = null!;

    public string Url { get; set; } = string.Empty;

    /// <summary>Ordem de exibição no carrossel de fotos do anúncio.</summary>
    public int SortOrder { get; set; }
}
