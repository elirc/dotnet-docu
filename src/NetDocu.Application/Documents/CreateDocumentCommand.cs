using System.Security.Cryptography;
using System.Text;
using FluentValidation;
using MediatR;
using NetDocu.Application.Abstractions;
using NetDocu.Domain.Audit;
using NetDocu.Domain.Documents;

namespace NetDocu.Application.Documents;

public sealed record CreateDocumentCommand(string Name) : IRequest<DocumentSummary>;

public sealed class CreateDocumentCommandValidator : AbstractValidator<CreateDocumentCommand>
{
    public CreateDocumentCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(240);
    }
}

public sealed class CreateDocumentCommandHandler(
    IAppDbContext dbContext,
    ICurrentUser currentUser) : IRequestHandler<CreateDocumentCommand, DocumentSummary>
{
    public async Task<DocumentSummary> Handle(CreateDocumentCommand request, CancellationToken cancellationToken)
    {
        var bytes = Encoding.UTF8.GetBytes($"Placeholder content for {request.Name}");
        var checksum = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        var document = new Document(
            currentUser.UserId,
            request.Name,
            "application/pdf",
            bytes.LongLength,
            $"documents/{Guid.NewGuid():N}-{request.Name}",
            checksum);

        dbContext.Documents.Add(document);
        dbContext.AuditEvents.Add(new AuditEvent(currentUser.UserId, "document.created", nameof(Document), document.Id, request.Name, currentUser.CorrelationId));
        await dbContext.SaveChangesAsync(cancellationToken);

        return new DocumentSummary(document.Id, document.FileName, document.CreatedAt, "You", FormatSize(document.SizeBytes));
    }

    private static string FormatSize(long bytes) => bytes < 1024 ? $"{bytes} B" : $"{bytes / 1024d:0.#} KB";
}
