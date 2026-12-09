using DocuMind.Domain.Entities;

namespace DocuMind.Application.Repositories;

public interface IDocumentChunkRepository
{
    Task AddManyAsync(IEnumerable<DocumentChunk> chunks, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<DocumentChunk>> GetByDocumentIdAsync(Guid documentId, Guid tenantId, CancellationToken cancellationToken = default);
}
