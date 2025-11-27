namespace PracticeProject.Filters;

public class ParticipantFilter
{
    public long? Id { get; set; }
    public string? Fullname { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    
    public long? GroupId { get; set; }
}