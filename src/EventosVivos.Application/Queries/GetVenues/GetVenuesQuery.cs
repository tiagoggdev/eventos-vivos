using EventosVivos.Application.DTOs;
using MediatR;

namespace EventosVivos.Application.Queries.GetVenues;

public record GetVenuesQuery : IRequest<List<VenueResponse>>;
