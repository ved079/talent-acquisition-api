using Microsoft.EntityFrameworkCore;
using TalentAcquisition.Api.Data;
using TalentAcquisition.Api.Enums;
using TalentAcquisition.Api.Models;

namespace TalentAcquisition.Api.Services;

public class RequisitionService
{
    private readonly AppDbContext _context;
    private const string Prefix = "REQ";

    public RequisitionService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Requisition>> GetAllAsync()
    {
        return await _context.Requisitions
            .OrderByDescending(r => r.UpdatedAt)
            .ToListAsync();
    }

    public async Task<Requisition?> GetByIdAsync(Guid id)
    {
        return await _context.Requisitions.FindAsync(id);
    }

    public async Task<Requisition> CreateAsync(RequisitionFormData formData, RequisitionStatus status = RequisitionStatus.Draft)
    {
        var reqNumber = await GenerateRequisitionNumberAsync(formData.Department);
        var now = DateTime.UtcNow;

        var requisition = new Requisition
        {
            Id = Guid.NewGuid(),
            RequisitionNumber = reqNumber,
            Status = status,
            PositionTitle = formData.PositionTitle,
            Department = formData.Department,
            HiringManager = formData.HiringManager,
            Location = formData.Location,
            RequiredSkills = formData.RequiredSkills,
            Experience = formData.Experience,
            Budget = formData.Budget,
            ContractDuration = formData.ContractDuration,
            NumberOfPositions = formData.NumberOfPositions,
            Priority = formData.Priority,
            ExpectedJoiningDate = formData.ExpectedJoiningDate,
            CreatedAt = now,
            UpdatedAt = now,
            Version = 1
        };

        _context.Requisitions.Add(requisition);
        await _context.SaveChangesAsync();
        return requisition;
    }

    public async Task<Requisition?> UpdateAsync(Guid id, RequisitionFormData formData)
    {
        var existing = await _context.Requisitions.FindAsync(id);
        if (existing == null) return null;

        existing.PositionTitle = formData.PositionTitle;
        existing.Department = formData.Department;
        existing.HiringManager = formData.HiringManager;
        existing.Location = formData.Location;
        existing.RequiredSkills = formData.RequiredSkills;
        existing.Experience = formData.Experience;
        existing.Budget = formData.Budget;
        existing.ContractDuration = formData.ContractDuration;
        existing.NumberOfPositions = formData.NumberOfPositions;
        existing.Priority = formData.Priority;
        existing.ExpectedJoiningDate = formData.ExpectedJoiningDate;
        existing.UpdatedAt = DateTime.UtcNow;
        existing.Version += 1;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<Requisition?> UpdateStatusAsync(Guid id, RequisitionStatus status)
    {
        var existing = await _context.Requisitions.FindAsync(id);
        if (existing == null) return null;

        existing.Status = status;
        existing.UpdatedAt = DateTime.UtcNow;
        existing.Version += 1;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<Requisition?> CloneAsync(Guid sourceId)
    {
        var source = await _context.Requisitions.FindAsync(sourceId);
        if (source == null) return null;

        var newReqNumber = await GenerateRequisitionNumberAsync(source.Department);
        var now = DateTime.UtcNow;

        var cloned = new Requisition
        {
            Id = Guid.NewGuid(),
            RequisitionNumber = newReqNumber,
            Status = RequisitionStatus.Draft,
            PositionTitle = source.PositionTitle,
            Department = source.Department,
            HiringManager = source.HiringManager,
            Location = source.Location,
            RequiredSkills = source.RequiredSkills,
            Experience = source.Experience,
            Budget = source.Budget,
            ContractDuration = source.ContractDuration,
            NumberOfPositions = source.NumberOfPositions,
            Priority = source.Priority,
            ExpectedJoiningDate = source.ExpectedJoiningDate,
            CreatedAt = now,
            UpdatedAt = now,
            Version = 1
        };

        _context.Requisitions.Add(cloned);
        await _context.SaveChangesAsync();
        return cloned;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _context.Requisitions.FindAsync(id);
        if (existing == null) return false;

        _context.Requisitions.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<Dictionary<string, int>> GetCountsAsync()
    {
        var all = await _context.Requisitions.ToListAsync();
        var counts = new Dictionary<string, int>();
        foreach (var req in all)
        {
            var key = req.Status.ToString();
            counts[key] = counts.GetValueOrDefault(key, 0) + 1;
        }
        return counts;
    }

    public async Task<string> GenerateRequisitionNumberAsync(string departmentCode)
    {
        var year = DateTime.UtcNow.Year;
        var code = string.IsNullOrEmpty(departmentCode) ? "XX" : departmentCode;
        var count = await _context.Requisitions
            .CountAsync(r => r.Department == code && r.RequisitionNumber.Contains($"REQ-{year}"));
        var sequence = (count + 1).ToString("D5");
        return $"{Prefix}-{year}-{code}-{sequence}";
    }
}
