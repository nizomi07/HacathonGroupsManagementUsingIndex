using System.ComponentModel.DataAnnotations;

namespace PracticeProject.Entities;

public class Group : BaseEntity
{
    [Required]
    [MaxLength(30)]
    public string GroupNick { get; set; }
    
    [Required]
    public bool NeededMember { get; set; }
    
    [MaxLength(150)]
    public string TeamSlogan { get; set; }
    
    public List<Participant> Participants { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}