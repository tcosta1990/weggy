namespace Weggy.Api.Models;

public class Message
{
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>Artigo que dá contexto à conversa (opcional para mensagens gerais).</summary>
    public Guid? ItemId { get; set; }
    public Item? Item { get; set; }

    public Guid SenderId { get; set; }
    public User Sender { get; set; } = null!;

    public Guid ReceiverId { get; set; }
    public User Receiver { get; set; } = null!;

    public string Content { get; set; } = string.Empty;

    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAt { get; set; }
}
