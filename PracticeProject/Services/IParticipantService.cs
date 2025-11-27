using PracticeProject.Entities;
using PracticeProject.Filters;

namespace PracticeProject.Services;

public interface IParticipantService
{
    Task<Participant> AddParticipantAsync(Participant group);
    Task<Participant> UpdateParticipantAsync(Participant group);
    Task DeleteParticipantAsync(long groupId);
    Task<Participant> GetParticipantAsync(long groupId);
    Task<List<Participant>> GetParticipantsAsync(ParticipantFilter filter);
}