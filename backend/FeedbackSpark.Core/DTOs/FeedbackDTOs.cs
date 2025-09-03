using System.ComponentModel.DataAnnotations;

namespace FeedbackSpark.Core.DTOs;

public class SubmitFeedbackRequest
{
    [Required]
    [Range(1, 5)]
    public int Rating { get; set; }
    
    [MaxLength(2000)]
    public string Message { get; set; } = string.Empty;
    
    [EmailAddress]
    public string? UserEmail { get; set; }
}

public class FeedbackResponse
{
    public Guid Id { get; set; }
    public int Rating { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? UserEmail { get; set; }
    public DateTime CreatedAt { get; set; }
    public FeedbackMetadata Metadata { get; set; } = new();
}

public class FeedbackMetadata
{
    public string IpAddress { get; set; } = string.Empty;
    public string UserAgent { get; set; } = string.Empty;
    public string Referrer { get; set; } = string.Empty;
}

public class FeedbackListRequest
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public int? MinRating { get; set; }
    public int? MaxRating { get; set; }
    public string? SearchTerm { get; set; }
}

public class FeedbackListResponse
{
    public List<FeedbackResponse> Items { get; set; } = new();
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}
