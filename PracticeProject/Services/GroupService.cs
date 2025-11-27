using Microsoft.EntityFrameworkCore;
using PracticeProject.Entities;
using PracticeProject.Filters;

namespace PracticeProject.Services;

public class GroupService(DataContext context) : IGroupService
{
    public async Task<Group> AddGroupAsync(Group group)
    {
        context.Groups.Add(group);
        await context.SaveChangesAsync();
        return group;
    }

    public async Task<Group> UpdateGroupAsync(Group group)
    {
        context.Groups.Update(group);
        await context.SaveChangesAsync();
        return group;
    }

    public async Task DeleteGroupAsync(long groupId)
    {
        var course = await context.Groups.FindAsync(groupId);
        if (course != null)
        {
            context.Groups.Remove(course);
            await context.SaveChangesAsync();
        }
    }

    public async Task<Group?> GetGroupAsync(long groupId)
    {
        return await context.Groups
            .FirstOrDefaultAsync(c => c.Id == groupId);
    }

    public async Task<List<Group>> GetGroupsAsync(GroupFilter filter)
    {
        var query = context.Groups.AsQueryable();

        if (filter.Id.HasValue)
            query = query.Where(c => c.Id == filter.Id.Value);

        if (!string.IsNullOrEmpty(filter.GroupNick))
            query = query.Where(c => c.GroupNick.Contains(filter.GroupNick));

        return await query.ToListAsync();
    }
}