using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TheTrustedMessage.Data;
using TheTrustedMessage.DTOs;
using TheTrustedMessage.Services;

namespace TheTrustedMessage.Controllers;

[ApiController]
[Authorize(Roles = "Student")]
[Route("api/labs/trusted-message")]
public sealed class LabController(
    LabStore store,
    TrustedMessageWorkflow workflow,
    IConfiguration configuration) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost("start")]
    public IActionResult Start()
    {
        var progress = store.GetProgress(UserId);

        if (!progress.Started)
        {
            progress.Started = true;
            progress.SessionId = Guid.NewGuid().ToString("N");
            progress.StartedAt = DateTimeOffset.UtcNow;
        }

        return Ok(new
        {
            message = "Lab started.",
            progress.SessionId,
            progress.StartedAt
        });
    }

    [HttpGet("status")]
    public IActionResult Status()
    {
        var progress = store.GetProgress(UserId);

        return Ok(new
        {
            progress.Started,
            progress.SessionId,
            progress.StartedAt,
            progress.MessageHandlerInspected,
            progress.MessageSourceInspected,
            progress.SinkInspected,
            progress.MessageSimulationSent,
            progress.DomXssSimulationConfirmed,
            progress.Completed,
            progress.CompletedAt
        });
    }

    [HttpPost("reset")]
    public IActionResult Reset()
    {
        store.Reset(UserId);
        return Ok(new { message = "Your lab session has been reset." });
    }

    [HttpPost("inspect/{stage}")]
    public IActionResult Inspect(string stage)
    {
        var progress = store.GetProgress(UserId);

        if (!progress.Started)
            return Conflict(new { message = "Start the lab before recording inspection stages." });

        switch (stage.ToLowerInvariant())
        {
            case "message-handler":
                progress.MessageHandlerInspected = true;
                break;
            case "message-source":
                progress.MessageSourceInspected = true;
                break;
            case "url-sink":
                progress.SinkInspected = true;
                break;
            default:
                return BadRequest(new
                {
                    message = "Unknown stage. Use message-handler, message-source, or url-sink."
                });
        }

        return Ok(new { message = "Inspection stage recorded.", stage });
    }

    [HttpPost("message-simulation")]
    public IActionResult MessageSimulation(MessageSimulationRequest request)
    {
        var progress = store.GetProgress(UserId);

        if (!progress.Started || string.IsNullOrWhiteSpace(progress.SessionId))
            return Conflict(new { message = "Start the lab first." });

        if (!progress.MessageHandlerInspected ||
            !progress.MessageSourceInspected ||
            !progress.SinkInspected)
        {
            return Conflict(new
            {
                message = "Inspect the message handler, message source, and URL sink first."
            });
        }

        try
        {
            var result = workflow.RunSimulation(
                UserId,
                progress.SessionId,
                request.SenderOrigin,
                request.TargetOrigin,
                request.MessageKind);

            return Ok(new
            {
                message = "Message flow simulation completed.",
                simulationOnly = true,
                javascriptExecuted = false,
                result.Id,
                result.OriginWasTrusted,
                result.VulnerableHandlerAccepted,
                result.Timestamp
            });
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new { message = exception.Message });
        }
    }

    [HttpGet("monitor")]
    public IActionResult Monitor()
    {
        var progress = store.GetProgress(UserId);
        var events = store.Events
            .Where(item => item.StudentId == UserId &&
                           item.SessionId == progress.SessionId)
            .OrderBy(item => item.Timestamp)
            .Select(item => new
            {
                item.Id,
                item.SenderOrigin,
                item.TargetOrigin,
                item.MessageKind,
                item.OriginWasTrusted,
                item.VulnerableHandlerAccepted,
                item.JavaScriptExecuted,
                item.Timestamp
            });

        return Ok(new { simulationOnly = true, events });
    }

    [HttpGet("flag")]
    public IActionResult Flag()
    {
        var progress = store.GetProgress(UserId);

        if (!progress.Started ||
            !progress.DomXssSimulationConfirmed ||
            string.IsNullOrWhiteSpace(progress.LastSimulationId))
        {
            return Conflict(new
            {
                message = "Complete the required message-flow simulation first."
            });
        }

        progress.Completed = true;
        progress.CompletedAt = DateTimeOffset.UtcNow;

        return Ok(new
        {
            message = "Lab completed.",
            completed = true,
            simulationOnly = true,
            flag = configuration["Lab:FinalFlag"]
        });
    }
}
