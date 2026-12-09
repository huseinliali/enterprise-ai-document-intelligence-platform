using DocuMind.Domain.Common;
using DocuMind.Domain.StableModels;

namespace DocuMind.Domain.Entities;

public class User : BaseEntity
{
    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.User;

    public Guid TenantId { get; set; }

    public bool IsActive { get; set; } = true;
}