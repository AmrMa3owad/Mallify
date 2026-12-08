using System.Net;
using System.Net.Http.Json;
using Store.Application.Categories;
using Store.Application.Common;
using Store.Application.Products;

namespace Store.IntegrationTests;

public sealed class CatalogTests(StoreApiFactory factory) : IClassFixture<StoreApiFactory>
{
    [Fact]
    public async Task Anyone_can_browse_the_seeded_catalog()
    {
        var client = factory.CreateClient();

        var categories = await (await client.GetAsync("/api/categories")).ReadAsync<List<CategoryDto>>();
        var products = await (await client.GetAsync("/api/products?pageSize=5")).ReadAsync<PagedResult<ProductDto>>();

        Assert.NotEmpty(categories);
        Assert.Equal(5, products.Items.Count);
        Assert.True(products.TotalCount > 5);
    }

    [Fact]
    public async Task Products_can_be_filtered_and_sorted_by_price()
    {
        var client = factory.CreateClient();

        var page = await (await client.GetAsync("/api/products?minPrice=20&maxPrice=100&sort=PriceLowToHigh&pageSize=100"))
            .ReadAsync<PagedResult<ProductDto>>();

        Assert.NotEmpty(page.Items);
        Assert.All(page.Items, product => Assert.InRange(product.Price, 20m, 100m));
        Assert.Equal(page.Items.OrderBy(product => product.Price).Select(p => p.Id), page.Items.Select(p => p.Id));
    }

    [Fact]
    public async Task Managing_products_requires_an_administrator()
    {
        var anonymous = factory.CreateClient();
        var customer = await factory.SignInAsNewCustomerAsync();
        var request = await NewProductRequestAsync(anonymous);

        Assert.Equal(HttpStatusCode.Unauthorized, (await anonymous.PostAsJsonAsync("/api/products", request)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await customer.PostAsJsonAsync("/api/products", request)).StatusCode);
    }

    [Fact]
    public async Task Administrators_can_create_update_and_delete_products()
    {
        var admin = await factory.SignInAsAdminAsync();
        var request = await NewProductRequestAsync(admin);

        var created = await (await admin.PostAsJsonAsync("/api/products", request)).ReadAsync<ProductDto>();
        var updated = await (await admin.PutAsJsonAsync($"/api/products/{created.Id}", request with { Price = 15m }))
            .ReadAsync<ProductDto>();
        var deleted = await admin.DeleteAsync($"/api/products/{created.Id}");

        Assert.Equal(request.Name, created.Name);
        Assert.Equal(15m, updated.Price);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await admin.GetAsync($"/api/products/{created.Id}")).StatusCode);
    }

    [Fact]
    public async Task Invalid_input_returns_validation_problems()
    {
        var admin = await factory.SignInAsAdminAsync();
        var request = await NewProductRequestAsync(admin) with { Name = "", Price = 0m };

        var response = await admin.PostAsJsonAsync("/api/products", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Unknown_api_routes_return_404()
    {
        var response = await factory.CreateClient().GetAsync("/api/does-not-exist");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static async Task<SaveProductRequest> NewProductRequestAsync(HttpClient client)
    {
        var categories = await (await client.GetAsync("/api/categories")).ReadAsync<List<CategoryDto>>();
        return new SaveProductRequest(
            $"Test product {Guid.NewGuid():N}", "Created by an integration test.", 12.34m, null, 7, categories[0].Id);
    }
}
