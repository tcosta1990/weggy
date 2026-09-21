namespace Weggy.Api.Models;

public class Item
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public ItemCondition Condition { get; set; }

    public ItemStatus Status { get; set; } = ItemStatus.Available;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public Guid SellerId { get; set; }
    public User Seller { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navegação
    public ICollection<ItemImage> Images { get; set; } = new List<ItemImage>();
    public ICollection<Message> Messages { get; set; } = new List<Message>();
}
