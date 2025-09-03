using System.ComponentModel.DataAnnotations;

namespace FeedbackSpark.Core.DTOs;

public class CreateFormRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;
    
    public FormSettings? Settings { get; set; }
}

public class UpdateFormRequest
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;
    
    public FormSettings? Settings { get; set; }
    
    public bool IsActive { get; set; } = true;
}

public class FormResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string PublicId { get; set; } = string.Empty;
    public FormSettings Settings { get; set; } = new();
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public int FeedbackCount { get; set; }
    public double AverageRating { get; set; }
}

public class PublicFormResponse
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public FormSettings Settings { get; set; } = new();
}

public class FormSettings
{
    public bool RequireEmail { get; set; } = false;
    public bool AllowAnonymous { get; set; } = true;
    public string ThankYouMessage { get; set; } = "Thank you for your feedback!";
    public bool ShowRating { get; set; } = true;
    public string RatingLabel { get; set; } = "How would you rate your experience?";
    public bool ShowMessage { get; set; } = true;
    public string MessageLabel { get; set; } = "Tell us more about your experience";
    public string SubmitButtonText { get; set; } = "Submit Feedback";
}
