using System.ComponentModel.DataAnnotations;
using TalentAcquisition.Api.Enums;

namespace TalentAcquisition.Api.Models;

public class Requisition
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(50)]
    public string RequisitionNumber { get; set; } = string.Empty;

    [Required]
    public RequisitionStatus Status { get; set; } = RequisitionStatus.Draft;

    [Required]
    [MaxLength(100)]
    public string PositionTitle { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Department { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string HiringManager { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Location { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string RequiredSkills { get; set; } = string.Empty;

    public int Experience { get; set; }

    public decimal Budget { get; set; }

    public int ContractDuration { get; set; }

    public int NumberOfPositions { get; set; } = 1;

    [Required]
    [MaxLength(20)]
    public string Priority { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string ExpectedJoiningDate { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public int Version { get; set; } = 1;
}
