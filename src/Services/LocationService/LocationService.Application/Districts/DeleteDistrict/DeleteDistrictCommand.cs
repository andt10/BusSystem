using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocationService.Application.Districts.DeleteDistrict;

public sealed record DeleteDistrictCommand(Guid Id) : IRequest<bool>;
