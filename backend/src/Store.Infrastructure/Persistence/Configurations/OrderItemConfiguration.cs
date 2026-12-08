using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Store.Domain.Catalog;
using Store.Domain.Orders;

namespace Store.Infrastructure.Persistence.Configurations;

internal sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasKey(item => item.Id);
        builder.Property(item => item.Id).ValueGeneratedNever();
        builder.Property(item => item.ProductName).HasMaxLength(Product.NameMaxLength).IsRequired();
        builder.Ignore(item => item.LineTotal);

        // ProductId is a snapshot reference, not a foreign key: deleting a product keeps order history intact.
        builder.HasIndex(item => item.ProductId);
    }
}
