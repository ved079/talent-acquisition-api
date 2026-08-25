using Microsoft.EntityFrameworkCore;
using TalentAcquisition.Api.Data;
using TalentAcquisition.Api.Models;

namespace TalentAcquisition.Api.Services;

public class ActivityLogService
{
    private readonly AppDbContext _context;
    private const int MaxEntries = 200;

    public ActivityLogService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ActivityLogEntry> LogAsync(
        Guid requisitionId,
        string requisitionNumber,
        string action,
        string description)
    {
        var entry = new ActivityLogEntry
        {
            Id = Guid.NewGuid(),
            RequisitionId = requisitionId,
            RequisitionNumber = requisitionNumber,
            Action = action,
            Description = description,
            Timestamp = DateTime.UtcNow
        };

        _context.ActivityLogs.Add(entry);
        await _context.SaveChangesAsync();

        // Trim to max entries
        var count = await _context.ActivityLogs.CountAsync();
        if (count > MaxEntries)
        {
            var toRemove = await _context.ActivityLogs
                .OrderByDescending(a => a.Timestamp)
                .Skip(MaxEntries)
                .ToListAsync();
            _context.ActivityLogs.RemoveRange(toRemove);
            await _context.SaveChangesAsync();
        }

        return entry;
    }

    public async Task<List<ActivityLogEntry>> GetAllAsync()
    {
        return await _context.ActivityLogs
            .OrderByDescending(a => a.Timestamp)
            .ToListAsync();
    }

    public async Task<List<ActivityLogEntry>> GetForRequisitionAsync(Guid requisitionId)
    {
        return await _context.ActivityLogs
            .Where(a => a.RequisitionId == requisitionId)
            .OrderByDescending(a => a.Timestamp)
            .ToListAsync();
    }

    public async Task ClearAsync()
    {
        var all = await _context.ActivityLogs.ToListAsync();
        _context.ActivityLogs.RemoveRange(all);
        await _context.SaveChangesAsync();
    }
}
