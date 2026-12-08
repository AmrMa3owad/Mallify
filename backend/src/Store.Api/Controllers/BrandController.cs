using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Store.Api.Branding;

namespace Store.Api.Controllers;

/// <summary>Exposes the brand settings so the web client can theme itself at start-up.</summary>
[ApiController]
[Route("api/brand")]
public sealed class BrandController(IOptions<BrandOptions> brand) : ControllerBase
{
    [HttpGet]
    public BrandOptions Get() => brand.Value;
}
