using DocuMind.Domain.Entities;

namespace DocuMind.Application.Repositories;

public interface IOutboxRepository
{
    Task<IReadOnlyList<OutboxMessage>> GetPendingAsync(
        int batchSize,
        CancellationToken cancellationToken = default);

    Task MarkAsProcessingAsync(
        Guid messageId,
        CancellationToken cancellationToken = default);

    Task MarkAsPublishedAsync(
        Guid messageId,
        CancellationToken cancellationToken = default);

    Task MarkAsFailedAsync(
        Guid messageId,
        string error,
        DateTime nextAttemptAt,
        bool permanentlyFailed,
        CancellationToken cancellationToken = default);
}