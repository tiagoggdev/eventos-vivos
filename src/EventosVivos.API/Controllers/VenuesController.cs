using EventosVivos.Application.Queries.GetVenues;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EventosVivos.API.Controllers;

[ApiController]
[Route("api/venues")]
public class VenuesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetVenues()
    {
        var result = await mediator.Send(new GetVenuesQuery());
        return Ok(result);
    }
}
