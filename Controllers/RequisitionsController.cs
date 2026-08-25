using Microsoft.AspNetCore.Mvc;
using TalentAcquisition.Api.Enums;
using TalentAcquisition.Api.Models;
using TalentAcquisition.Api.Services;
using TalentAcquisition.Api.Validators;
using FluentValidation;

namespace TalentAcquisition.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RequisitionsController : ControllerBase
{
    private readonly RequisitionService _reqService;
    private readonly ActivityLogService _logService;
    private readonly ExportCsvService _csvService;
    private readonly IValidator<RequisitionFormData> _validator;

    public RequisitionsController(
        RequisitionService reqService,
        ActivityLogService logService,
        ExportCsvService csvService,
        IValidator<RequisitionFormData> validator)
    {
        _reqService = reqService;
        _logService = logService;
        _csvService = csvService;
        _validator = validator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var requisitions = await _reqService.GetAllAsync();
        return Ok(ApiResponse<List<Requisition>>.Success(requisitions));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var requisition = await _reqService.GetByIdAsync(id);
        if (requisition == null)
            return NotFound(ApiResponse<Requisition>.Fail("Requisition not found", 404));

        return Ok(ApiResponse<Requisition>.Success(requisition));
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] RequisitionFormData formData)
    {
        var validation = await _validator.ValidateAsync(formData);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return BadRequest(ApiResponse<object>.Fail(errors, 400));
        }

        var requisition = await _reqService.CreateAsync(formData, RequisitionStatus.Submitted);
        await _logService.LogAsync(
            requisition.Id,
            requisition.RequisitionNumber,
            "created",
            $"Created and submitted {requisition.PositionTitle}");

        return CreatedAtAction(nameof(GetById), new { id = requisition.Id },
            ApiResponse<Requisition>.Success(requisition, "Requisition created successfully", 201));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] RequisitionFormData formData)
    {
        var validation = await _validator.ValidateAsync(formData);
        if (!validation.IsValid)
        {
            var errors = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            return BadRequest(ApiResponse<object>.Fail(errors, 400));
        }

        var requisition = await _reqService.UpdateAsync(id, formData);
        if (requisition == null)
            return NotFound(ApiResponse<Requisition>.Fail("Requisition not found", 404));

        await _logService.LogAsync(
            requisition.Id,
            requisition.RequisitionNumber,
            "edited",
            $"Updated {requisition.PositionTitle}");

        return Ok(ApiResponse<Requisition>.Success(requisition, "Requisition updated successfully"));
    }

    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] StatusUpdateRequest request)
    {
        if (!Enum.TryParse<RequisitionStatus>(request.Status, true, out var status))
            return BadRequest(ApiResponse<object>.Fail("Invalid status value", 400));

        var requisition = await _reqService.UpdateStatusAsync(id, status);
        if (requisition == null)
            return NotFound(ApiResponse<Requisition>.Fail("Requisition not found", 404));

        await _logService.LogAsync(
            requisition.Id,
            requisition.RequisitionNumber,
            "status_changed",
            $"Status changed to {status}");

        return Ok(ApiResponse<Requisition>.Success(requisition, "Status updated successfully"));
    }

    [HttpPost("{id:guid}/clone")]
    public async Task<IActionResult> Clone(Guid id)
    {
        var cloned = await _reqService.CloneAsync(id);
        if (cloned == null)
            return NotFound(ApiResponse<Requisition>.Fail("Source requisition not found", 404));

        await _logService.LogAsync(
            cloned.Id,
            cloned.RequisitionNumber,
            "cloned",
            $"Cloned from source requisition");

        return Ok(ApiResponse<Requisition>.Success(cloned, "Requisition cloned successfully"));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var requisition = await _reqService.GetByIdAsync(id);
        if (requisition == null)
            return NotFound(ApiResponse<Requisition>.Fail("Requisition not found", 404));

        await _logService.LogAsync(
            requisition.Id,
            requisition.RequisitionNumber,
            "deleted",
            $"Deleted {requisition.PositionTitle}");

        var deleted = await _reqService.DeleteAsync(id);
        if (!deleted)
            return StatusCode(500, ApiResponse<object>.Fail("Failed to delete requisition", 500));

        return Ok(ApiResponse<object>.Success(null, "Requisition deleted successfully"));
    }

    [HttpGet("counts")]
    public async Task<IActionResult> GetCounts()
    {
        var counts = await _reqService.GetCountsAsync();
        return Ok(ApiResponse<Dictionary<string, int>>.Success(counts));
    }

    [HttpGet("export")]
    public async Task<IActionResult> ExportCsv()
    {
        var requisitions = await _reqService.GetAllAsync();
        var csv = _csvService.ToCsv(requisitions);
        var bytes = System.Text.Encoding.UTF8.GetBytes(csv);
        var timestamp = DateTime.UtcNow.ToString("yyyy-MM-dd");
        return File(bytes, "text/csv", $"siemens_requisitions_{timestamp}.csv");
    }
}

public class StatusUpdateRequest
{
    public string Status { get; set; } = string.Empty;
}
