using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Store.Domain.Orders;

namespace Store.Infrastructure.Persistence.Configurations;

internal sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasKey(order => order.Id);
        builder.Property(order => order.Id).ValueGeneratedNever();
        builder.Property(order => order.Status).HasConversion<string>().HasMaxLength(20);
        builder.Ignore(order => order.Total);
        builder.Ignore(order => order.CanBeCancelledByCustomer);

        builder.ComplexProperty(order => order.ShippingAddress, address =>
        {
            address.Property(a => a.FullName).HasColumnName("ShipToName").HasMaxLength(ShippingAddress.FieldMaxLength);
            address.Property(a => a.AddressLine).HasColumnName("ShipToAddress").HasMaxLength(ShippingAddress.FieldMaxLength);
            address.Property(a => a.City).HasColumnName("ShipToCity").HasMaxLength(ShippingAddress.FieldMaxLength);
            address.Property(a => a.PostalCode).HasColumnName("ShipToPostalCode").HasMaxLength(ShippingAddress.FieldMaxLength);
            address.Property(a => a.Country).HasColumnName("ShipToCountry").HasMaxLength(ShippingAddress.FieldMaxLength);
            address.Property(a => a.Phone).HasColumnName("ShipToPhone").HasMaxLength(ShippingAddress.FieldMaxLength);
        });

        builder.HasMany(order => order.Items)
            .WithOne()
            .HasForeignKey("OrderId")
            .OnDelete(DeleteBehavior.Cascade);
        builder.Navigation(order => order.Items).UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.HasIndex(order => order.CustomerId);
        builder.HasIndex(order => order.PlacedAtUtc);
    }
}
