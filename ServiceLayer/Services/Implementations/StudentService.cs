using DomainLayer.Entities;
using RepositoryLayer.Repositories.Implementations;
using ServiceLayer.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceLayer.Services.Implementations
{
   
    public class StudentService : IStudentService
    {

        private StudentRepository _studentRepository;
        private int _count = 1;
        public StudentService()
        {
            _studentRepository = new StudentRepository();
        }
        public Student CreateStudent(Student student)
        {
            student.Id = _count;
            _studentRepository.Create(student);
            _count++;
            return student;
        }

        public Student GetStudentById(int id)
        {
            return _studentRepository.Get(s => s.Id == id);
        }

        public Student UpdateStudent(int id, Student student)
        {
            _studentRepository.Update(student);
            return student;
        }

        public void DeleteStudent(int id)
        {
            Student student = _studentRepository.Get(l => l.Id == id);
            _studentRepository.Delete(student);

        }
        public List<Student>GetAllStudentsByGroupId(int groupId)
        {
            return _studentRepository.GetAll(s => s.Group.Id == groupId);
        }

        public List<Student> GetAllStudentsByAge(int age)
        {
            return _studentRepository.GetAll(s => s.Age == age);
        }
        public List<Student> SearchStudentsByName(string name)
        {
            return _studentRepository.GetAll(s => s.Name.ToLower().Trim() == name.ToLower().Trim());
        }

        public List<Student> SearchStudentsBySurname(string surname)
        {
            return _studentRepository.GetAll(s => s.Surname.ToLower().Trim() == surname.ToLower().Trim());
        }
    }
}
