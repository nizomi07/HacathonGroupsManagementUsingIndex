using Microsoft.EntityFrameworkCore;
using PracticeProject.Entities;
using PracticeProject.Filters;

namespace PracticeProject.Services;

public class ParticipantService(DataContext context) : IParticipantService
{
    public async Task<Participant> AddParticipantAsync(Participant participant)
    {
        context.Participants.Add(participant);
        await context.SaveChangesAsync();
        return participant;
    }

    public async Task<Participant> UpdateParticipantAsync(Participant participant)
    {
        context.Participants.Update(participant);
        await context.SaveChangesAsync();
        return participant;
    }

    public async Task DeleteParticipantAsync(long participantId)
    {
        var participant = context.Participants.Find(participantId);
        if (participant != null)
        {
            context.Participants.Remove(participant);
            await context.SaveChangesAsync();
        }
    }

    public async Task<Participant> GetParticipantAsync(long participantId)
    {
        return await context.Participants.FirstOrDefaultAsync(participant => participant.Id == participantId);
    }

    public async Task<List<Participant>> GetParticipantsAsync(ParticipantFilter filter)
    {
        var query = context.Participants.AsQueryable();
        
        if (filter.Id.HasValue)
            query = query.Where(c => c.Id == filter.Id.Value);
        
        if (!string.IsNullOrEmpty(filter.Fullname))
            query = query.Where(c => c.Fullname.Contains(filter.Fullname));
        
        if (!string.IsNullOrEmpty(filter.Email))
            query = query.Where(c => c.Email.Contains(filter.Email));
        
        if (!string.IsNullOrEmpty(filter.Phone))
            query = query.Where(c => c.Phone.Contains(filter.Phone));
        
        if(filter.GroupId.HasValue)
            query = query.Where(c => c.GroupId == filter.GroupId.Value);

        return await query.ToListAsync();        
    }
}