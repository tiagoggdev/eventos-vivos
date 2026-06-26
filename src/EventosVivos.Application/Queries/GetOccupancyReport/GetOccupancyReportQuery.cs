using EventosVivos.Application.DTOs;
using MediatR;

namespace EventosVivos.Application.Queries.GetOccupancyReport;

public record GetOccupancyReportQuery(long EventId) : IRequest<OccupancyReportResponse>;
