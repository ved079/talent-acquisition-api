using Microsoft.AspNetCore.Mvc;
using TalentAcquisition.Api.Enums;
using TalentAcquisition.Api.Models;
using TalentAcquisition.Api.Services;
using TalentAcquisition.Api.Validators;
using FluentValidation;

namespace TalentAcquisition.Api.Controllers;

[ApiController]
[Route("api")]
public class RootController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(ApiResponse<object>.Success(new
        {
            message = "Talent Acquisition API is running.",
            endpoints = new
            {
                list = "GET /api/requisitions",
                create = "POST /api/requisitions",
                update = "PUT /api/requisitions/:id",
                clone = "POST /api/requisitions/:id/clone",
                delete = "DELETE /api/requisitions/:id",
                counts = "GET /api/requisitions/counts",
                export = "GET /api/requisitions/export",
                activityLog = "GET /api/activity-log"
            }
        }));
    }
}
