using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Store.Application.Abstractions;
using Store.Domain.Catalog;
using Store.Domain.Orders;
using Store.Domain.Users;

namespace Store.Infrastructure.Persistence.Seeding;

/// <summary>Fills an empty database with the configured accounts and, optionally, demo data. Safe to run on every start.</summary>
internal sealed class DatabaseSeeder(
    StoreDbContext context,
    IPasswordHasher passwordHasher,
    IOptions<SeedOptions> options,
    TimeProvider timeProvider,
    ILogger<DatabaseSeeder> logger)
{
    private DateTime UtcNow => timeProvider.GetUtcNow().UtcDateTime;

    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var settings = options.Value;

        if (settings.Admin is { IsConfigured: true } admin)
        {
            await EnsureUserAsync(admin, UserRole.Admin, cancellationToken);
        }

        if (settings.SampleData && !await context.Categories.AnyAsync(cancellationToken))
        {
            var products = SeedCatalog();
            if (settings.DemoCustomer is { IsConfigured: true } demo)
            {
                var customer = await EnsureUserAsync(demo, UserRole.Customer, cancellationToken);
                SeedOrders(customer, products);
            }

            logger.LogInformation("Seeded sample catalog with {ProductCount} products", products.Count);
        }

        await context.SaveChangesAsync(cancellationToken);
    }

    private async Task<User> EnsureUserAsync(SeedAccount account, UserRole role, CancellationToken cancellationToken)
    {
        var email = User.NormalizeEmail(account.Email);
        var existing = await context.Users.FirstOrDefaultAsync(user => user.Email == email, cancellationToken);
        if (existing is not null)
        {
            return existing;
        }

        var fullName = string.IsNullOrWhiteSpace(account.FullName) ? role.ToString() : account.FullName;
        var user = new User(email, fullName, role, UtcNow);
        user.SetPasswordHash(passwordHasher.Hash(user, account.Password));
        context.Users.Add(user);
        logger.LogInformation("Created {Role} account {Email}", role, email);
        return user;
    }

    private List<Product> SeedCatalog()
    {
        var products = new List<Product>();
        var createdAt = UtcNow;

        foreach (var sample in SampleCatalog.Categories)
        {
            var category = new Category(sample.Name, sample.Description);
            context.Categories.Add(category);

            foreach (var item in sample.Products)
            {
                // Spread creation times so "Newest" sorting has a stable, meaningful order.
                createdAt = createdAt.AddMinutes(-7);
                var details = new ProductDetails(item.Name, item.Description, item.Price, ImageUrl: null, category.Id);
                products.Add(new Product(details, item.Stock, createdAt));
            }
        }

        context.Products.AddRange(products);
        return products;
    }

    private void SeedOrders(User customer, List<Product> products)
    {
        var address = new ShippingAddress(customer.FullName, "221B Baker Street", "London", "NW1 6XE", "United Kingdom", "+44 20 7946 0000");

        var delivered = Order.Place(customer.Id, address, [(products[0], 1), (products[7], 2)], UtcNow.AddDays(-12));
        delivered.ChangeStatus(OrderStatus.Processing, products);
        delivered.ChangeStatus(OrderStatus.Shipped, products);
        delivered.ChangeStatus(OrderStatus.Delivered, products);

        var shipped = Order.Place(customer.Id, address, [(products[13], 1), (products[9], 1)], UtcNow.AddDays(-3));
        shipped.ChangeStatus(OrderStatus.Processing, products);
        shipped.ChangeStatus(OrderStatus.Shipped, products);

        var placed = Order.Place(customer.Id, address, [(products[17], 2)], UtcNow.AddHours(-5));

        context.Orders.AddRange(delivered, shipped, placed);
    }
}
