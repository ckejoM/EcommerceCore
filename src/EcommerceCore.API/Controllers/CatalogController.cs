using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceCore.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class CatalogController : ControllerBase
{
    private readonly IMediator _mediator;
    public CatalogController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] CreateProductCommand command)
    {
        var productId = await _mediator.Send(command);
        return Created($"/api/catalog/{productId}", new { id = productId });
    }
}
