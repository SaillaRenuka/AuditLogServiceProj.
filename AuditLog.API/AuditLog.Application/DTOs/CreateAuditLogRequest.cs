namespace AuditLog.Application.DTOs;

using System.ComponentModel.DataAnnotations;

public class CreateAuditLogRequest
{
    [Required]
    [StringLength(100)]
    public string EventType { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string ActorId { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string ResourceType { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string ResourceId { get; set; } = string.Empty;


    [StringLength(4000)]
    public string Payload { get; set; } = string.Empty;
}