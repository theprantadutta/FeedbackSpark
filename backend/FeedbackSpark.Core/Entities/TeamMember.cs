using System.ComponentModel.DataAnnotations;

namespace FeedbackSpark.Core.Entities;

public class TeamMember
{
    public Guid Id { get; set; }
    
    public Guid UserId { get; set; }
    
    public Guid TeamOwnerId { get; set; }
    
    public TeamRole Role { get; set; } = TeamRole.Member;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual User User { get; set; } = null!;
    public virtual User TeamOwner { get; set; } = null!;
}

public enum TeamRole
{
    Member = 0,
    Admin = 1,
    Owner = 2
}
