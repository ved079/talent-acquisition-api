using Microsoft.AspNetCore.Mvc;
using TalentAcquisition.Api.Models;
using TalentAcquisition.Api.Services;

namespace TalentAcquisition.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActivityLogController : ControllerBase
{
    private readonly ActivityLogService _logService;

    public ActivityLogController(ActivityLogService logService)
    {
        _logService = logService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var entries = await _logService.GetAllAsync();
        return Ok(ApiResponse<List<ActivityLogEntry>>.Success(entries));
    }

    [HttpGet("requisition/{requisitionId:guid}")]
    public async Task<IActionResult> GetForRequisition(Guid requisitionId)
    {
        var entries = await _logService.GetForRequisitionAsync(requisitionId);
        return Ok(ApiResponse<List<ActivityLogEntry>>.Success(entries));
    }

    [HttpDelete]
    public async Task<IActionResult> Clear()
    {
        await _logService.ClearAsync();
        return Ok(ApiResponse<object>.Success(null, "Activity log cleared"));
    }
}
