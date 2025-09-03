using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using FeedbackSpark.Core.DTOs;
using FeedbackSpark.Core.Interfaces;

namespace FeedbackSpark.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FeedbackController : ControllerBase
{
    private readonly IFeedbackService _feedbackService;

    public FeedbackController(IFeedbackService feedbackService)
    {
        _feedbackService = feedbackService;
    }

    [HttpPost("submit/{publicId}")]
    [AllowAnonymous]
    public async Task<ActionResult> SubmitFeedback(string publicId, [FromBody] SubmitFeedbackRequest request)
    {
        try
        {
            var metadata = new FeedbackMetadata
            {
                IpAddress = GetClientIpAddress(),
                UserAgent = Request.Headers.UserAgent.ToString(),
                Referrer = Request.Headers.Referer.ToString()
            };

            var success = await _feedbackService.SubmitFeedbackAsync(publicId, request, metadata);
            
            if (!success)
                return NotFound(new { message = "Form not found or inactive" });

            return Ok(new { message = "Feedback submitted successfully" });
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "An error occurred while submitting feedback" });
        }
    }

    [HttpGet("forms/{formId}")]
    [Authorize]
    public async Task<ActionResult<FeedbackListResponse>> GetFormFeedback(
        Guid formId, 
        [FromQuery] FeedbackListRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            var response = await _feedbackService.GetFormFeedbackAsync(userId, formId, request);
            return Ok(response);
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving feedback" });
        }
    }

    [HttpDelete("{feedbackId}")]
    [Authorize]
    public async Task<ActionResult> DeleteFeedback(Guid feedbackId)
    {
        try
        {
            var userId = GetCurrentUserId();
            var success = await _feedbackService.DeleteFeedbackAsync(userId, feedbackId);
            
            if (!success)
                return NotFound(new { message = "Feedback not found" });

            return NoContent();
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "An error occurred while deleting feedback" });
        }
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            throw new UnauthorizedAccessException("Invalid user token");
        }
        return userId;
    }

    private string GetClientIpAddress()
    {
        var ipAddress = Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (string.IsNullOrEmpty(ipAddress))
        {
            ipAddress = Request.Headers["X-Real-IP"].FirstOrDefault();
        }
        if (string.IsNullOrEmpty(ipAddress))
        {
            ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        }
        return ipAddress ?? "Unknown";
    }
}
