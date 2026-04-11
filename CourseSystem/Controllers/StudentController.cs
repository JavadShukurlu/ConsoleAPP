using CourseSystem.Helpers;
using DomainLayer.Entities;
using ServiceLayer.Services;
using ServiceLayer.Services.Implementations;
using System;
using System.Collections.Generic;
using System.Text;

namespace CourseSystem.Controllers
{
    public class StudentController
    {
        StudentService _studentService = new();

        public void CreateStudent()
        {
            Helper.PrintConsole(ConsoleColor.Blue, "Add Student Name: ");
            string studentName = Console.ReadLine().Trim();
            Helper.PrintConsole(ConsoleColor.Blue, "Add Student Surname:");
            string studentSurname = Console.ReadLine().Trim();
        SelectCase: Helper.PrintConsole(ConsoleColor.Blue, "Add Student Age: ");
            string studentAge = Console.ReadLine();
            int age;
            bool isStudentAge = int.TryParse(studentAge, out age);
            if (isStudentAge)
            {
                Student student = new Student { Name = studentName, Surname = studentSurname, Age = age };
                var result = _studentService.CreateStudent(student);

                Helper.PrintConsole(ConsoleColor.Green, $"Student Id: {result.Id}, Name: {result.Name}, Surname: {result.Surname}, Age: {result.Age}\n");
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Please enter a valid number! \n ");
                goto SelectCase;
            }
        }

        public void UpdateStudent()
        {
        studentId: Helper.PrintConsole(ConsoleColor.Blue, "Add Student Id: ");
            string studentId = Console.ReadLine();
            int id;
            bool isstudentId = int.TryParse(studentId, out id);
            if (isstudentId)
            {
                Student student = _studentService.GetStudentById(id);
                if (student != null)
                {
                    Helper.PrintConsole(ConsoleColor.Blue, "Add new Student Name: ");
                    string studentName = Console.ReadLine();
                    Helper.PrintConsole(ConsoleColor.Blue, "Add new Student Surname: ");
                    string studentSurname = Console.ReadLine();
                SelectCase: Helper.PrintConsole(ConsoleColor.Blue, "Add new Student Age: ");
                    string studentAge = Console.ReadLine();
                    int age;
                    bool isStudentAge = int.TryParse(studentAge, out age);
                    if (isStudentAge)
                    {
                        student.Name = studentName;
                        student.Surname = studentSurname;
                        student.Age = age;
                        var result = _studentService.UpdateStudent(id, student);
                        Helper.PrintConsole(ConsoleColor.Green, $"Student Name: {student.Name}, Surname: {student.Surname}, Age: {student.Age}\n");
                    }
                    else
                    {
                        Helper.PrintConsole(ConsoleColor.Red, "Please enter a valid number! \n ");
                        goto SelectCase;
                    }
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Student not found \n");
                    goto studentId;
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct id types: \n ");
                goto studentId;
            }
        }

        public void GetStudentById()
        {
        studentId: Helper.PrintConsole(ConsoleColor.Blue, "Add Student Id: ");
            string studentId = Console.ReadLine();
            int id;
            bool isstudentId = int.TryParse(studentId, out id);
            if (isstudentId)
            {
                Student student = _studentService.GetStudentById(id);
                if (student != null)
                {
                    Helper.PrintConsole(ConsoleColor.Green, $"Student Id: {student.Id}, Name: {student.Name}, Surname: {student.Surname}, Age: {student.Age}\n");
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Student not found \n");
                    goto studentId;
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct id types: \n ");
                goto studentId;
            }
        }

        public void DeleteStudent()
        {
        studentId: Helper.PrintConsole(ConsoleColor.Blue, "Add Student Id: ");
            string studentId = Console.ReadLine();
            int id;
            bool isstudentId = int.TryParse(studentId, out id);
            if (isstudentId)
            {
                Student student = _studentService.GetStudentById(id);
                if (student != null)
                {
                    _studentService.DeleteStudent(id);
                    Helper.PrintConsole(ConsoleColor.Green, "Student deleted successfully \n");
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Student not found \n");
                    goto studentId;
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct id types: \n ");
                goto studentId;
            }
        }
    }
}