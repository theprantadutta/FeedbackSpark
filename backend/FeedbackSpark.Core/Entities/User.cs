using System.ComponentModel.DataAnnotations;

namespace FeedbackSpark.Core.Entities;

public class User
{
    public Guid Id { get; set; }
    
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    public string PasswordHash { get; set; } = string.Empty;
    
    public PlanType PlanType { get; set; } = PlanType.Free;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public virtual ICollection<Form> Forms { get; set; } = new List<Form>();
    public virtual ICollection<TeamMember> TeamMembers { get; set; } = new List<TeamMember>();
    public virtual ICollection<TeamMember> OwnedTeams { get; set; } = new List<TeamMember>();
}

public enum PlanType
{
    Free = 0,
    Pro = 1,
    Team = 2
}
