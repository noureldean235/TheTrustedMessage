using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TheTrustedMessage.Data;

namespace TheTrustedMessage.Controllers;

[ApiController]
[Authorize(Roles = "ScholarshipReviewer")]
[Route("api/reviewer")]
public sealed class ReviewerController(LabStore store) : ControllerBase
{
    [HttpGet("dashboard")]
    public IActionResult Dashboard()
    {
        return Ok(new
        {
            message = "Scholarship Reviewer dashboard is available.",
            pendingAnnouncements = new[]
            {
                new { id = "ANN-104", title = "Spring Scholarship Applications", status = "Pending" },
                new { id = "ANN-108", title = "Campus Research Grants", status = "Pending" }
            },
            simulationEventsCount = store.Events.Count
        });
    }
}
