using DomainLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceLayer.Services.Interfaces
{
    internal interface IStudentService
    {
        Student CreateStudent(Student student);
        Student UpdateStudent(int id, Student student);
        Student GetStudentById(int id);
    }
}
