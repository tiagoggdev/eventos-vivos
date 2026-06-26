using EventosVivos.Application.Commands.CancelReservation;
using EventosVivos.Application.Commands.CreateReservation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EventosVivos.API.Controllers;

[ApiController]
[Route("api/reservations")]
public class ReservationsController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateReservation([FromBody] CreateReservationCommand command)
    {
        var result = await mediator.Send(command);
        return CreatedAtAction(null, result);
    }

    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> CancelReservation(int id)
    {
        var result = await mediator.Send(new CancelReservationCommand(id));
        return Ok(result);
    }
}
