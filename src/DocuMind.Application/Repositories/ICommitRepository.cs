using DocuMind.Domain.Entities;

namespace DocuMind.Application.Repositories;

public interface ICommitRepository
{
    Task SaveAsync(Document document, OutboxMessage message, CancellationToken cancellationToken = default);
}
