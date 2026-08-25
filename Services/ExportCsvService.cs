using System.Text;
using TalentAcquisition.Api.Enums;
using TalentAcquisition.Api.Models;

namespace TalentAcquisition.Api.Services;

public class ExportCsvService
{
    private static readonly (string Key, string Label)[] Columns =
    [
        ("RequisitionNumber", "Requisition Number"),
        ("Status", "Status"),
        ("PositionTitle", "Position Title"),
        ("Department", "Department"),
        ("HiringManager", "Hiring Manager"),
        ("Location", "Location"),
        ("RequiredSkills", "Required Skills"),
        ("Experience", "Experience (Years)"),
        ("Budget", "Budget (USD)"),
        ("ContractDuration", "Contract Duration (Months)"),
        ("NumberOfPositions", "Number of Positions"),
        ("Priority", "Priority"),
        ("ExpectedJoiningDate", "Expected Joining Date"),
        ("CreatedAt", "Created At"),
        ("UpdatedAt", "Last Updated")
    ];

    public string ToCsv(List<Requisition> requisitions)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(",", Columns.Select(c => EscapeCell(c.Label))));

        foreach (var req in requisitions)
        {
            var values = Columns.Select(c => c.Key switch
            {
                "Status" => GetStatusLabel(req.Status),
                "Experience" => req.Experience.ToString(),
                "Budget" => req.Budget.ToString("F2"),
                "ContractDuration" => req.ContractDuration.ToString(),
                "NumberOfPositions" => req.NumberOfPositions.ToString(),
                "CreatedAt" => req.CreatedAt.ToString("o"),
                "UpdatedAt" => req.UpdatedAt.ToString("o"),
                _ => GetPropertyValue(req, c.Key)
            });
            sb.AppendLine(string.Join(",", values.Select(EscapeCell)));
        }

        return sb.ToString();
    }

    private static string GetStatusLabel(RequisitionStatus status) => status switch
    {
        RequisitionStatus.Draft => "Draft",
        RequisitionStatus.Submitted => "Submitted",
        RequisitionStatus.UnderReview => "Under Review",
        RequisitionStatus.Approved => "Approved",
        RequisitionStatus.Rejected => "Rejected",
        RequisitionStatus.Closed => "Closed",
        RequisitionStatus.Cancelled => "Cancelled",
        _ => status.ToString()
    };

    private static string GetPropertyValue(Requisition req, string key)
    {
        return key switch
        {
            nameof(Requisition.RequisitionNumber) => req.RequisitionNumber,
            nameof(Requisition.PositionTitle) => req.PositionTitle,
            nameof(Requisition.Department) => req.Department,
            nameof(Requisition.HiringManager) => req.HiringManager,
            nameof(Requisition.Location) => req.Location,
            nameof(Requisition.RequiredSkills) => req.RequiredSkills,
            nameof(Requisition.Priority) => req.Priority,
            nameof(Requisition.ExpectedJoiningDate) => req.ExpectedJoiningDate,
            _ => string.Empty
        };
    }

    private static string EscapeCell(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        return value;
    }
}
