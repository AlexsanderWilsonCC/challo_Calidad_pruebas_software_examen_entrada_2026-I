using EventTicket.Application.Models;
using EventTicket.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventTicket.API.Controllers;

[ApiController]
[Authorize(Roles = "ADMIN,ORGANIZER")]
[Route("reports")]
public class ReportsController(IReportService reports) : ControllerBase
{
    [HttpPost("sales")]
    public async Task<IActionResult> Sales([FromBody] ReportRequest request) => Ok(await reports.SalesAsync(request));

    [HttpPost("attendance")]
    public async Task<IActionResult> Attendance([FromBody] ReportRequest request) => Ok(await reports.AttendanceAsync(request));
}
