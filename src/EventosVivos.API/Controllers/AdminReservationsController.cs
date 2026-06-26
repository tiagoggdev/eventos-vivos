using EventosVivos.Application.Commands.CancelReservation;
using EventosVivos.Application.Commands.PayReservation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EventosVivos.API.Controllers;

[ApiController]
[Route("api/admin/reservations")]
public class AdminReservationsController(IMediator mediator) : ControllerBase
{
    [HttpPut("{id}/pay")]
    public async Task<IActionResult> PayReservation(int id)
    {
        var result = await mediator.Send(new PayReservationCommand(id));
        return Ok(result);
    }

    [HttpPut("{id}/cancel")]
    public async Task<IActionResult> CancelReservation(int id)
    {
        var result = await mediator.Send(new CancelReservationCommand(id));
        return Ok(result);
    }
}
