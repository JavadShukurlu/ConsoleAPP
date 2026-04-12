using RepositoryLayer.Repositories.Implementations;
using DomainLayer.Entities;
using RepositoryLayer.Data;
namespace ServiceLayer.Services.Implementations;

public class GroupService:IGroupService
{
    private GroupRepository _groupRepository;
    private int _count = 1;

    public GroupService()
    {
        _groupRepository = new GroupRepository();
    }
    
    public CourseGroup CreateGroup(CourseGroup group)
    {
        group.Id = _count;
        _groupRepository.Create(group);
        _count++;
        return group;
    }

    public CourseGroup UpdateGroup(int id, CourseGroup group)
    {
        _groupRepository.Update(group);
        return group;


    }

    public void DeleteGroup(int id)
    {
         CourseGroup group=_groupRepository.Get(l=>l.Id == id);
        _groupRepository.Delete(group); 

    }

    public CourseGroup GetGroupById(int id)
    {
        CourseGroup group = _groupRepository.Get(l=>l.Id == id );
        if (group is null) return null;
        return group;
    }

    public List<CourseGroup> GetAllGroups()
    {
        return _groupRepository.GetAll();
    }
    public CourseGroup GetAllGroupsByTeacher(string teacher)
    {
        CourseGroup group = _groupRepository.Get(l=>l.Teacher == teacher);
        if (group is null) return null;
        return group;
    }   

    public CourseGroup GetAllGroupsByRoomCount(int roomCount)
    {
        CourseGroup group = _groupRepository.Get(l=>l.RoomCount == roomCount);
        if (group is null) return null;
        return group;
    }

    public CourseGroup SearchGroupsByName(string name)
    {
        CourseGroup group = _groupRepository.Get(l=>l.Name.ToLower().Trim() == name.ToLower().Trim());
        if (group is null) return null;
        return group;
    }







}

