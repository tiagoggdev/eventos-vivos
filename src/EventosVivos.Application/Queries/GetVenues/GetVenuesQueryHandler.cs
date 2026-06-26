using EventosVivos.Application.DTOs;
using EventosVivos.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EventosVivos.Application.Queries.GetVenues;

public class GetVenuesQueryHandler : IRequestHandler<GetVenuesQuery, List<VenueResponse>>
{
    private readonly ApplicationDbContext _context;

    public GetVenuesQueryHandler(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<VenueResponse>> Handle(
        GetVenuesQuery request, CancellationToken cancellationToken)
    {
        return await _context.Venues
            .Select(v => new VenueResponse(v.Id, v.Name, v.Capacity, v.City))
            .ToListAsync(cancellationToken);
    }
}
