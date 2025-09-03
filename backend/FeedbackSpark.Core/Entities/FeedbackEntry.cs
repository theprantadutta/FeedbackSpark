using System.ComponentModel.DataAnnotations;

namespace FeedbackSpark.Core.Entities;

public class FeedbackEntry
{
    public Guid Id { get; set; }
    
    public Guid FormId { get; set; }
    
    [Range(1, 5)]
    public int Rating { get; set; }
    
    [MaxLength(2000)]
    public string Message { get; set; } = string.Empty;
    
    [EmailAddress]
    public string? UserEmail { get; set; }
    
    public string Metadata { get; set; } = "{}"; // JSON metadata (IP, browser, etc.)
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual Form Form { get; set; } = null!;
}
