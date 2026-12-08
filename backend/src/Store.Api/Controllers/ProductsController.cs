using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Store.Api.Security;
using Store.Application.Common;
using Store.Application.Products;

namespace Store.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<ProductDto>> Search([FromQuery] ProductSearchQuery query, CancellationToken cancellationToken) =>
        productService.SearchAsync(query, cancellationToken);

    [HttpGet("{id:guid}")]
    public Task<ProductDto> GetById(Guid id, CancellationToken cancellationToken) =>
        productService.GetByIdAsync(id, cancellationToken);

    [Authorize(Policy = AuthPolicies.Admin)]
    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(SaveProductRequest request, CancellationToken cancellationToken)
    {
        var product = await productService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }

    [Authorize(Policy = AuthPolicies.Admin)]
    [HttpPut("{id:guid}")]
    public Task<ProductDto> Update(Guid id, SaveProductRequest request, CancellationToken cancellationToken) =>
        productService.UpdateAsync(id, request, cancellationToken);

    [Authorize(Policy = AuthPolicies.Admin)]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await productService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
