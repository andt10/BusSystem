using Bus.BuildingBlocks.Common.Paging;
using MediatR;

namespace RouteService.Application.Routes.GetRoutes;

public sealed record GetRoutesQuery(int Page = 1, int PageSize = 20)
    : IRequest<PagedResult<RouteDto>>;

public sealed record RouteDto(Guid Id, string Name, string RouteType, decimal DistanceKm, DateTimeOffset CreatedAt);
