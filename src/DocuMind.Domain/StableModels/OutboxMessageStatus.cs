namespace DocuMind.Domain.StableModels;

public enum OutboxMessageStatus
{
    Pending = 1,
    Processing,
    Published,
    Failed
}