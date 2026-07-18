using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NetDocu.Application.Common;
using NetDocu.Application.Documents;

namespace NetDocu.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/documents")]
[Route("documents")]
public sealed class DocumentsController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public Task<PagedResult<DocumentSummary>> List(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] string? sortBy = "uploadedAt",
        [FromQuery] string? sortDirection = "desc",
        CancellationToken cancellationToken = default) =>
        mediator.Send(new ListDocumentsQuery(page, pageSize, search, sortBy, sortDirection), cancellationToken);

    [HttpPost]
    public Task<DocumentSummary> Create(CreateDocumentCommand command, CancellationToken cancellationToken) =>
        mediator.Send(command, cancellationToken);
}
