using DocuMind.Domain.Entities;

namespace DocuMind.Application.Repositories;

public interface IDocumentRepository
{
    Task<Document> GetById(Guid documentId, Guid tenantId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Document>> GetByTenantIdAsync(Guid tenantId, CancellationToken cancellationToken = default);
    Task UpdateAsync(Document document, CancellationToken cancellationToken = default);
}