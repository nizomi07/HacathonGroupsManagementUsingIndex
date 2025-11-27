using System.ComponentModel.DataAnnotations;

namespace PracticeProject.Entities;

public class Participant : BaseEntity
{
    [Required]
    [MaxLength(50)]
    public string Fullname { get; set; }
    
    [Required]
    [MaxLength(50)]
    [EmailAddress]
    public string Email { get; set; }
    
    [Required]
    [MaxLength(12)]
    public string Phone { get; set; }
    
    [MaxLength(50)]
    public string Password { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public long GroupId { get; set; }
    public Group? Group { get; set; }
}