using CourseSystem.Helpers;
using DomainLayer.Entities;
using ServiceLayer.Services.Implementations;

namespace CourseSystem.Controllers;

public class GroupController
{
    GroupService _groupService=new(); 

    public void CreateGroup()
    {
        Helper.PrintConsole(ConsoleColor.Blue, "Add Group Name: ");
        string groupName = Console.ReadLine().Trim();
        Helper.PrintConsole(ConsoleColor.Blue, "Add Group's Teacher:");
        string teacherName = Console.ReadLine().Trim();    
        SelectCase:Helper.PrintConsole(ConsoleColor.Blue,"Add Group Roomcount: ");
        string groupRoomCount = Console.ReadLine();
        int roomCount;
        bool isRoomCount=int.TryParse(groupRoomCount, out roomCount);
        if (isRoomCount)
        {
            CourseGroup group = new CourseGroup { Name = groupName, Teacher=teacherName, RoomCount = roomCount };
            var result =_groupService.CreateGroup(group);
                                
            Helper.PrintConsole(ConsoleColor.Green, $"Group Id: {group.Id}, Name: {group.Name},Teacher:{teacherName}, RoomCount: {group.RoomCount}\n");
        }
        else
        {
            Helper.PrintConsole(ConsoleColor.Red, "Please enter a valid number! \n ");
            goto SelectCase;
        }
    }

    public void GetGroupById()
    {
        groupId:Helper.PrintConsole(ConsoleColor.Blue, "Add Group Id: ");
        string groupId = Console.ReadLine();
        int id;
        bool isgroupId=int.TryParse(groupId, out id);
        if (isgroupId)
        {
            CourseGroup group = _groupService.GetGroupById(id);
            if (group != null)
            {
                Helper.PrintConsole(ConsoleColor.Green, $"Group Id: {group.Id}, Name: {group.Name}, Teacher: {group.Teacher}, RoomCount: {group.RoomCount}\n");
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Group not found");
                goto groupId;
            }
        }
        else
        {
            Helper.PrintConsole(ConsoleColor.Red, "Add correct id types: ");
            goto groupId;
        }
        
    }

    public void GetAllGroups()
    {
        List<CourseGroup> groups = _groupService.GetAllGroups();
        if (groups.Count != 0)
        {
            foreach (var group in groups)
            {
                Helper.PrintConsole(ConsoleColor.Green, $"Group Id: {group.Id}, Name: {group.Name}, Teacher: {group.Teacher}, RoomCount: {group.RoomCount}\n");
            }
        }
        else
        {
            Helper.PrintConsole(ConsoleColor.Red, "Please add group");
        }
    }


    public void UpdateGroup()
    {
        groupId:Helper.PrintConsole(ConsoleColor.Blue, "Add Group Id: ");
        string groupId = Console.ReadLine();
        int id;
        bool isgroupId=int.TryParse(groupId, out id);
        if (isgroupId)
        {
            CourseGroup group = _groupService.GetGroupById(id);
            if (group != null)
            {
                Helper.PrintConsole(ConsoleColor.White, "Add new Group Name: ");
                string groupName = Console.ReadLine();
                SelectCase:Helper.PrintConsole(ConsoleColor.White,"Add new Group Roomcount: ");
                string groupRoomCount = Console.ReadLine();
                int roomCount;
                bool isRoomCount=int.TryParse(groupRoomCount, out roomCount);
                if (isRoomCount)
                {
                    group.Name = groupName;
                    group.RoomCount = roomCount;
                    var result = _groupService.UpdateGroup(id, group);
                    Helper.PrintConsole(ConsoleColor.Green, $"Group Id: {group.Id}, Name: {group.Name}, RoomCount: {group.RoomCount}\n");
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Please enter a valid number! \n ");
                    goto SelectCase;
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Group not found \n");
                goto groupId;
            }
        }
        else
        {
            Helper.PrintConsole(ConsoleColor.Red, "Add correct id types: \n ");
            goto groupId;
        }

    }

    public void GetAllGroupsByTeacher()
    {
          groupTeacher: Helper.PrintConsole(ConsoleColor.Blue, "Add Group Teacher: ");
          string teacher=Console.ReadLine().Trim();

        CourseGroup group=  _groupService.GetAllGroupsByTeacher(teacher);
        if (group != null)
        {
            Helper.PrintConsole(ConsoleColor.Green, $"Group Id: {group.Id}, Name: {group.Name}, Teacher:{group.Teacher}, RoomCount: {group.RoomCount}\n");
        }
        else
        {
            Helper.PrintConsole(ConsoleColor.Red, "Group not found \n");
            goto groupTeacher;
        }

    }

    public void DeleteGroup()
    {
        groupId:Helper.PrintConsole(ConsoleColor.Blue, "Add Group Id: ");
        string groupId = Console.ReadLine();
        int id;
        bool isgroupId=int.TryParse(groupId, out id);
        if (isgroupId)
        {
            _groupService.DeleteGroup(id);
            Helper.PrintConsole(ConsoleColor.Green, "Group deleted successfully \n");
        }
        else
        {
            Helper.PrintConsole(ConsoleColor.Red, "Add correct id types: \n ");
            goto groupId;
        }
    }

    public void GetAllGroupsByRoom()
    {
        groupRoom: Helper.PrintConsole(ConsoleColor.Blue, "Add Group Room: ");
        string room=Console.ReadLine().Trim();
        int roomCount;
        bool isRoomCount=int.TryParse(room, out roomCount);
        CourseGroup group=  _groupService.GetAllGroupsByRoomCount(roomCount);
        if (group != null)
        {
            Helper.PrintConsole(ConsoleColor.Green, $"Group Id: {group.Id}, Name: {group.Name}, Teacher:{group.Teacher}, RoomCount: {group.RoomCount}\n");
        }
        else
        {
            Helper.PrintConsole(ConsoleColor.Red, "Group not found \n");
            goto groupRoom;
        }
    }

    public void CreateStudent()
    {
        Helper.PrintConsole(ConsoleColor.Blue, "Add Student Name: ");
        string studentName = Console.ReadLine().Trim();
        Helper.PrintConsole(ConsoleColor.Blue, "Add Student Surname: ");
        string studentSurname = Console.ReadLine().Trim();
        Helper.PrintConsole(ConsoleColor.Blue, "Add Student Age: ");
        string studentAge = Console.ReadLine();
        int age;
        bool isStudentAge=int.TryParse(studentAge, out age);
        if (isStudentAge)
        {
            Student student = new Student { Name = studentName, Surname = studentSurname, Age = age };
            var result = _groupService.CreateStudent(student);
            Helper.PrintConsole(ConsoleColor.Green, $"Student Name: {student.Name}, Surname: {student.Surname}, Age: {student.Age}\n");
        }
        else
        {
            Helper.PrintConsole(ConsoleColor.Red, "Please enter a valid number! \n ");
            CreateStudent();
        }
    }


}