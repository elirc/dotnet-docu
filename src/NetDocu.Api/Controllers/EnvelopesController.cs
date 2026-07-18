using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetDocu.Application.Common;
using NetDocu.Application.Envelopes;

namespace NetDocu.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/envelopes")]
[Route("envelopes")]
public sealed class EnvelopesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<EnvelopeSummary>> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] string? status = null,
        [FromQuery] string? sortBy = "updatedAt",
        [FromQuery] string? sortDirection = "desc",
        CancellationToken cancellationToken = default) =>
        mediator.Send(new ListEnvelopesQuery(page, pageSize, search, status, sortBy, sortDirection), cancellationToken);

    [HttpPost]
    public Task<EnvelopeDetail> Create(CreateEnvelopeCommand command, CancellationToken cancellationToken) =>
        mediator.Send(command, cancellationToken);

    [HttpGet("{id:guid}")]
    public Task<EnvelopeDetail> Get(Guid id, CancellationToken cancellationToken) =>
        mediator.Send(new GetEnvelopeQuery(id), cancellationToken);

    [HttpPost("{id:guid}/send")]
    public Task<EnvelopeDetail> Send(Guid id, CancellationToken cancellationToken) =>
        mediator.Send(new SendEnvelopeCommand(id), cancellationToken);

    [HttpPost("{id:guid}/sign")]
    public Task<EnvelopeDetail> Sign(Guid id, SignEnvelopeRequest request, CancellationToken cancellationToken) =>
        mediator.Send(new SignEnvelopeCommand(id, request.Fields), cancellationToken);
}

public sealed record SignEnvelopeRequest(IReadOnlyList<SignFieldRequest> Fields);
