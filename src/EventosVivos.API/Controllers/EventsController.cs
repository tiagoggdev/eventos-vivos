using EventosVivos.Application.Queries.GetEventById;
using EventosVivos.Application.Queries.GetEvents;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EventosVivos.API.Controllers;

[ApiController]
[Route("api/events")]
public class EventsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetEvents(
        [FromQuery] string? type,
        [FromQuery] long? venueId,
        [FromQuery] string? status,
        [FromQuery] DateTime? startDateFrom,
        [FromQuery] DateTime? startDateTo,
        [FromQuery] string? search)
    {
        var result = await mediator.Send(new GetEventsQuery(
            type, venueId, status, startDateFrom, startDateTo, search));
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetEventById(int id)
    {
        var result = await mediator.Send(new GetEventByIdQuery(id));
        return Ok(result);
    }
}
