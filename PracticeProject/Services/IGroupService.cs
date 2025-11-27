using PracticeProject.Entities;
using PracticeProject.Filters;

namespace PracticeProject.Services;

public interface IGroupService
{
    Task<Group> AddGroupAsync(Group group);
    Task<Group> UpdateGroupAsync(Group group);
    Task DeleteGroupAsync(long groupId);
    Task<Group> GetGroupAsync(long groupId);
    Task<List<Group>> GetGroupsAsync(GroupFilter filter);
}