using System.ComponentModel.DataAnnotations;

namespace FeedbackSpark.Core.Entities;

public class Form
{
    public Guid Id { get; set; }
    
    public Guid UserId { get; set; }
    
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;
    
    [Required]
    [MaxLength(50)]
    public string PublicId { get; set; } = string.Empty;
    
    public string Settings { get; set; } = "{}"; // JSON settings
    
    public bool IsActive { get; set; } = true;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual ICollection<FeedbackEntry> FeedbackEntries { get; set; } = new List<FeedbackEntry>();
}
