using DomainLayer.Entities;
using RepositoryLayer.Data;
using RepositoryLayer.Exceptions;
using RepositoryLayer.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RepositoryLayer.Repositories.Implementations
{
    public class StudentRepository : IRepository<Student>
    {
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

        public void Delete(Student data)
        {
            try
            {
                if (data is null) throw new NotFoundException("Data not found");
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }

            AppDbContext<Student>.datas.Remove(data);
        }

        public Student Get(Predicate<Student> predicate)
        {
            return predicate != null ? AppDbContext<Student>.datas.Find(predicate) : null;
        }

        public List<Student> GetAll(Predicate<Student> predicate)
        {
            return predicate != null ? AppDbContext<Student>.datas.FindAll(predicate) : AppDbContext<Student>.datas;
        }

        public void Update(Student data)
        {
            try
            {
                if (data is null)
                    throw new NotFoundException("Data not found");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

            }
        }

        public void GetAllStudentsByGroupId(int groupId)
        {
            List<Student> students = AppDbContext<Student>.datas.FindAll(s => s.Group.Id == groupId);
            if (students is null) throw new NotFoundException("Data not found");
        }


    }
}
