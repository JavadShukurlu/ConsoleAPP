using DomainLayer.Entities;
namespace ServiceLayer.Services;

public interface IGroupService
{
    CourseGroup CreateGroup(CourseGroup group);
    CourseGroup UpdateGroup(int id, CourseGroup group);
    void DeleteGroup(int id);
    CourseGroup GetGroupById(int id);
    List<CourseGroup> GetAllGroups();
    CourseGroup GetAllGroupsByTeacher(string teacher);
    CourseGroup GetAllGroupsByRoomCount(int roomCount);
    Student CreateStudent(Student student);

}   