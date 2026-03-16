using EcommerceCore.Basket.Domain;
using EcommerceCore.Basket.Features;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceCore.API.Controllers;
[ApiController]
[Route("api/[controller]")]
public class BasketController : ControllerBase
{
    private IMediator _mediator;

    public BasketController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult<ShoppingCart>> UpdateBasket([FromBody] UpdateBasketCommand request)
    {
        var updatedCart = await _mediator.Send(request);

        return Ok(updatedCart);
    }
}
