using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using Punkt201025.CQRS.CommandList;

namespace Punkt201025.Controllers
{
    [ApiController]
    [Route("[controller]")]
    private readonly IApplicationService _applicationService;

    public ApplicationsController(IApplicationService applicationService)
    {
        _applicationService = applicationService;
    }

    [HttpPost("personal")]
    public async Task<IActionResult> CreatePersonalApplication([FromBody] CreatePersonalApplicationDto dto)
    {
        try
        {
            var application = await _applicationService.CreatePersonalApplicationAsync(dto);
            return Ok(MapToDto(application));
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("group")]
    public async Task<IActionResult> CreateGroupApplication([FromBody] CreateGroupApplicationDto dto)
    {
        try
        {
            var application = await _applicationService.CreateGroupApplicationAsync(dto);
            return Ok(MapToDto(application));
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetApplication(int id)
    {
        var application = await _applicationService.GetApplicationByIdAsync(id);
        if (application == null)
            return NotFound();

        return Ok(MapToDto(application));
    }

    [HttpGet("personal/{email}")]
    public async Task<IActionResult> GetPersonalApplications(string email)
    {
        var applications = await _applicationService.GetPersonalApplicationsByEmailAsync(email);
        return Ok(applications.Select(a => MapToDto(a)).ToList());
    }

    [HttpGet("group/{email}")]
    public async Task<IActionResult> GetGroupApplications(string email)
    {
        var applications = await _applicationService.GetGroupApplicationsByEmailAsync(email);
        return Ok(applications.Select(a => MapToDto(a)).ToList());
    }

    private ApplicationDto MapToDto(Application application)
    {
        return new ApplicationDto
        {
            Id = application.Id,
            ApplicationType = application.ApplicationType?.Name ?? string.Empty,
            Status = application.Status?.Name ?? string.Empty,
            RejectionReason = application.RejectionReason,
            StartDate = application.StartDate,
            EndDate = application.EndDate,
            Purpose = application.Purpose,
            DepartmentName = application.Department?.Name ?? string.Empty,
            EmployeeName = application.Employee?.FullName ?? string.Empty,
            ApplicantEmail = application.ApplicantEmail,
            CreatedAt = application.CreatedAt
        };
    }
}

