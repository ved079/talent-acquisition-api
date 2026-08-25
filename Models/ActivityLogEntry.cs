using System.ComponentModel.DataAnnotations;

namespace TalentAcquisition.Api.Models;

public class ActivityLogEntry
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid RequisitionId { get; set; }

    [Required]
    [MaxLength(50)]
    public string RequisitionNumber { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Action { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Description { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
