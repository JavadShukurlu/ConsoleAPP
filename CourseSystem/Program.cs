using System;
using System.Threading.Channels;
using CourseSystem.Controllers;
using CourseSystem.Helpers;
using DomainLayer.Entities;
using ServiceLayer.Services.Implementations;

namespace CourseSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Helper.PrintConsole(ConsoleColor.Blue,"select 1 option: \n");
            GroupController groupController=new ();
            StudentController studentController=new ();
            Helper.PrintConsole(ConsoleColor.Green,"1. Create group,\n2. Get Group,\n3.GetAll Group," +
                "\n4.Delete Group,\n5.Update Group" +
                "\n6. Get All Groups By Teacher\n7. Get All Groups By Room Count\n8. Create Student\n9. Update Student" +
                "\n10. Get Student By Id \n11. Delete Student \n12. Get All Students By Age" +
                "\n13. Get All Students By Group Id\n14. Search Groups By Name\n15. Search Students By Name" +
                "\n16. Search Students By Surname\n");
            while (true)
            {
                SelectOption:string selectOption = Console.ReadLine();
                int selectNumber;
                bool isselectOption=int.TryParse(selectOption, out selectNumber);
                if (isselectOption)
                {
                    switch (selectNumber)
                    {
                        case 1:
                            groupController.CreateGroup();
                            goto SelectOption;
                        case 2:
                            groupController.GetGroupById();
                            goto SelectOption;
                        case 3:
                            groupController.GetAllGroups();
                            goto SelectOption;
                        case 4:
                            groupController.DeleteGroup();
                            goto SelectOption;
                        case 5:
                            groupController.UpdateGroup();
                            goto SelectOption;
                        case 6:
                            groupController.GetAllGroupsByTeacher();
                            goto SelectOption;
                        case 7:
                            groupController.GetAllGroupsByRoom();
                            goto SelectOption;
                        case 8:
                            studentController.CreateStudent();
                            goto SelectOption;
                        case 9:
                            studentController.UpdateStudent();
                            goto SelectOption;
                        case 10:
                            studentController.GetStudentById();
                            goto SelectOption;
                        case 11:
                            studentController.DeleteStudent();
                            goto SelectOption;
                        case 12:
                            studentController.GetAllStudentsByAge();
                            goto SelectOption;
                        case 13:
                            studentController.GetAllStudentsByGroupId();
                            goto SelectOption;
                        case 14:
                            groupController.SearchGroupsByName();
                            goto SelectOption;
                        case 15:
                            studentController.SearchStudentsByName();
                            goto SelectOption;
                        case 16:
                            studentController.SearchStudentsBySurname();
                            goto SelectOption;

                    }
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Please enter a option type: ");
                    goto SelectOption;
                }
            }
        }
    }
};

