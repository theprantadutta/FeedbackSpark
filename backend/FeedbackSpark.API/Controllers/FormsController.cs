using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using FeedbackSpark.Core.DTOs;
using FeedbackSpark.Core.Interfaces;

namespace FeedbackSpark.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class FormsController : ControllerBase
{
    private readonly IFormService _formService;

    public FormsController(IFormService formService)
    {
        _formService = formService;
    }

    [HttpPost]
    public async Task<ActionResult<FormResponse>> CreateForm([FromBody] CreateFormRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            var response = await _formService.CreateFormAsync(userId, request);
            return CreatedAtAction(nameof(GetForm), new { id = response.Id }, response);
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "An error occurred while creating the form" });
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<FormResponse>>> GetForms()
    {
        try
        {
            var userId = GetCurrentUserId();
            var forms = await _formService.GetUserFormsAsync(userId);
            return Ok(forms);
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving forms" });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FormResponse>> GetForm(Guid id)
    {
        try
        {
            var userId = GetCurrentUserId();
            var form = await _formService.GetFormAsync(userId, id);
            
            if (form == null)
                return NotFound(new { message = "Form not found" });

            return Ok(form);
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving the form" });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<FormResponse>> UpdateForm(Guid id, [FromBody] UpdateFormRequest request)
    {
        try
        {
            var userId = GetCurrentUserId();
            var form = await _formService.UpdateFormAsync(userId, id, request);
            
            if (form == null)
                return NotFound(new { message = "Form not found" });

            return Ok(form);
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "An error occurred while updating the form" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteForm(Guid id)
    {
        try
        {
            var userId = GetCurrentUserId();
            var success = await _formService.DeleteFormAsync(userId, id);
            
            if (!success)
                return NotFound(new { message = "Form not found" });

            return NoContent();
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "An error occurred while deleting the form" });
        }
    }

    [HttpGet("p/{publicId}")]
    [AllowAnonymous]
    public async Task<ActionResult<PublicFormResponse>> GetPublicForm(string publicId)
    {
        try
        {
            var form = await _formService.GetPublicFormAsync(publicId);
            
            if (form == null)
                return NotFound(new { message = "Form not found" });

            return Ok(form);
        }
        catch (Exception)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving the form" });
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
}
