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
    
    public Group Create(Group group)
    {
        group.Id = _count;
        _groupRepository.Create(group);
        _count++;
        return group;
    }

    public Group Update(int id, Group group)
    {
        _groupRepository.Update(group);
        return group;


    }

    public void Delete(int id)
    {
         Group group=_groupRepository.Get(l=>l.Id == id);
        _groupRepository.Delete(group); 

    }

    public Group GetById(int id)
    {
        Group group = _groupRepository.Get(l=>l.Id == id );
        if (group is null) return null;
        return group;
    }

    public List<Group> GetAll()
    {
        return _groupRepository.GetAll();
    }
    public Group GetAllGroupsByTeacher(string teacher)
    {
        Group group = _groupRepository.Get(l=>l.Teacher == teacher);
        if (group is null) return null;
        return group;
    }   
}

