using DomainLayer.Entities;
using RepositoryLayer.Data;
using RepositoryLayer.Exceptions;
using RepositoryLayer.Repositories.Interfaces;

namespace RepositoryLayer.Repositories.Implementations;

public class GroupRepository:IRepository<CourseGroup>
{
    public void Create(CourseGroup data)
    {
        try
        {
            if (data is null) throw new NotFoundException("Data not found");
            AppDbContext < CourseGroup > .datas.Add(data);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            
        }
    }

    public void Update(CourseGroup data)
    {

        try
        {
          if( data is null)
                throw new NotFoundException("Data not found");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            
        }
    }

    public void Delete(CourseGroup data)
    {
        try
        {
            if (data is null) throw new NotFoundException("Data not found");
        }
        catch (Exception ex)
        {

            Console.WriteLine(ex.Message);
        }

        AppDbContext < CourseGroup > .datas.Remove(data); 
    }

    public CourseGroup Get(Predicate<CourseGroup> predicate)
    {
        return predicate != null ? AppDbContext<CourseGroup>.datas.Find(predicate) : null;
        
    }

    public List<CourseGroup> GetAll(Predicate<CourseGroup> predicate=null)
    {
        return predicate != null ? AppDbContext<CourseGroup>.datas.FindAll(predicate) : AppDbContext<CourseGroup>.datas;
    }

    public List<CourseGroup> GetAllGroupsByTeacher(string teacher)
    {
        return AppDbContext<CourseGroup>.datas.FindAll(l=>l.Teacher == teacher);
    }

    public List<CourseGroup> GetAllGroupsByRoomCount(int roomCount)
    {
        return AppDbContext<CourseGroup>.datas.FindAll(l=>l.RoomCount == roomCount);
    }


    public void Create(Student data)
    {
        try
        {
            if (data is null) throw new NotFoundException("Data not found");
            AppDbContext<Student>.datas.Add(data);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);

        }
    }
}