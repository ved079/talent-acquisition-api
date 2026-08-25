namespace TalentAcquisition.Api.Validators;

public class RequisitionFormData
{
    public string PositionTitle { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string HiringManager { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string RequiredSkills { get; set; } = string.Empty;
    public int Experience { get; set; }
    public decimal Budget { get; set; }
    public int ContractDuration { get; set; }
    public int NumberOfPositions { get; set; }
    public string Priority { get; set; } = string.Empty;
    public string ExpectedJoiningDate { get; set; } = string.Empty;
}
