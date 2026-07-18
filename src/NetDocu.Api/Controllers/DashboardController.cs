using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetDocu.Application.Dashboard;

namespace NetDocu.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/dashboard")]
[Route("dashboard")]
public sealed class DashboardController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public Task<DashboardStats> Get(CancellationToken cancellationToken) =>
        mediator.Send(new GetDashboardQuery(), cancellationToken);
}
