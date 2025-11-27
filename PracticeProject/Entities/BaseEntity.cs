using System.ComponentModel.DataAnnotations;

namespace PracticeProject.Entities;

public class BaseEntity
{
    [Key]
    public long Id { get; set; }
}