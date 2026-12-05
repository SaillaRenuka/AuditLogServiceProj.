using System.ComponentModel.DataAnnotations;

namespace AuditLog.Application.DTOs;

public class AuditLogQuery:IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (From.HasValue && To.HasValue && From.Value > To.Value)
        {
            yield return new ValidationResult(
                "'From' must be earlier than or equal to 'To'.",
                new[] { nameof(From), nameof(To) });
        }
    }

    [StringLength(100)]
    public string? EventType { get; set; }

    [StringLength(100)]
    public string? ActorId { get; set; }

    [StringLength(100)]
    public string? ResourceType { get; set; }

    [StringLength(100)]
    public string? ResourceId { get; set; }

    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 20;

    public DateTime? From { get; set; }

    public DateTime? To { get; set; }
}