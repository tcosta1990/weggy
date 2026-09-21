using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Weggy.Api.Models;

namespace Weggy.Api.Data;

/// <summary>
/// DbContext principal. Estende IdentityDbContext para termos gestão de
/// utilizadores/roles do ASP.NET Identity integrada no mesmo modelo.
/// </summary>
public class AppDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<ItemImage> ItemImages => Set<ItemImage>();
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Category: auto-relação para subcategorias
        builder.Entity<Category>()
            .HasOne(c => c.ParentCategory)
            .WithMany(c => c.SubCategories)
            .HasForeignKey(c => c.ParentCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Category>()
            .HasIndex(c => c.Slug)
            .IsUnique();

        // Item
        builder.Entity<Item>()
            .Property(i => i.Price)
            .HasPrecision(10, 2);

        builder.Entity<Item>()
            .HasOne(i => i.Seller)
            .WithMany(u => u.Items)
            .HasForeignKey(i => i.SellerId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<Item>()
            .HasOne(i => i.Category)
            .WithMany(c => c.Items)
            .HasForeignKey(i => i.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Item>()
            .HasIndex(i => i.Status);

        // ItemImage
        builder.Entity<ItemImage>()
            .HasOne(img => img.Item)
            .WithMany(i => i.Images)
            .HasForeignKey(img => img.ItemId)
            .OnDelete(DeleteBehavior.Cascade);

        // Message: evitar cascade múltiplo entre Sender/Receiver (ambos User)
        builder.Entity<Message>()
            .HasOne(m => m.Sender)
            .WithMany()
            .HasForeignKey(m => m.SenderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Message>()
            .HasOne(m => m.Receiver)
            .WithMany()
            .HasForeignKey(m => m.ReceiverId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Message>()
            .HasOne(m => m.Item)
            .WithMany(i => i.Messages)
            .HasForeignKey(m => m.ItemId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
