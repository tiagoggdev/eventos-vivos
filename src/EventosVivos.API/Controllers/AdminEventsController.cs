using EventosVivos.Application.Commands.CancelEvent;
using EventosVivos.Application.Commands.CreateEvent;
using EventosVivos.Application.Queries.GetOccupancyReport;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EventosVivos.API.Controllers;

[ApiController]
[Route("api/admin/events")]
public class AdminEventsController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateEvent([FromBody] CreateEventCommand command)
    {
        var result = await mediator.Send(command);
        return CreatedAtAction(nameof(GetEventById), "Events", new { id = result.Id }, result);
    }

    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> CancelEvent(int id)
    {
        var result = await mediator.Send(new CancelEventCommand(id));
        return Ok(result);
    }

    [HttpGet("{id}/report")]
    public async Task<IActionResult> GetReport(int id)
    {
        var result = await mediator.Send(new GetOccupancyReportQuery(id));
        return Ok(result);
    }

    private IActionResult GetEventById(int id) => Ok();
}
