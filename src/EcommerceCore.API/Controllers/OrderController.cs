using EcommerceCore.Order.Features;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EcommerceCore.API.Controllers;
[ApiController]
[Route("/api/[controller]")]
public class OrderController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrderController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("/checkout")]
    public async Task<ActionResult<Guid>> Checkout([FromBody] CheckoutCommand request)
    {
        var orderId = await _mediator.Send(request);
        return Ok(new {OrderId = orderId });
    }
}
