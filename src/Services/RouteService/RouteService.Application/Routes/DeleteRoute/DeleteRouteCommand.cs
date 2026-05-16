using MediatR;

namespace RouteService.Application.Routes.DeleteRoute;

public sealed record DeleteRouteCommand(Guid Id) : IRequest<bool>;
