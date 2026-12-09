namespace DocuMind.Domain.Entities;

public class OutboxMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Type { get; set; } = string.Empty;

    public string Payload { get; set; } = string.Empty;

    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;

    public DateTime? ProcessedAt { get; set; }

    public DateTime NextAttemptAt { get; set; } = DateTime.UtcNow;

    public int Attempts { get; set; }

    public string? Error { get; set; }

    public OutboxMessageStatus Status { get; set; }
        = OutboxMessageStatus.Pending;
}