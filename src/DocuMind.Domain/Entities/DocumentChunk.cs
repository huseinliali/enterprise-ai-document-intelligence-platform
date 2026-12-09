using DocuMind.Domain.Common;

namespace DocuMind.Domain.Entities;

public class DocumentChunk : BaseEntity
{
    public Guid DocumentId { get; set; }

    public Guid TenantId { get; set; }

    public int ChunkIndex { get; set; }

    public string Content { get; set; } = string.Empty;

    public float[] Embedding { get; set; } = [];

    public int TokenCount { get; set; }
}