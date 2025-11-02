using System;

namespace AbstractionTask
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Create User:");

            Console.Write("Fullname: ");
            string fullname = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Password: ");
            string password = Console.ReadLine();

            User user = new User(fullname, email, password);
            Group group = null;

        mainMenu:
            Console.WriteLine("\nMain Menu:");
            Console.WriteLine("1. Show user info");
            Console.WriteLine("2. Create new group");
            Console.Write("Choose: ");
            string mainChoice = Console.ReadLine();

            if (mainChoice == "1")
            {
                user.ShowInfo();
                goto mainMenu;
            }
            else if (mainChoice == "2")
            {
                if (group == null)
                {
                    Console.Write("GroupNo(2 upperLetter and 3 digit): ");
                    string groupNo = Console.ReadLine();

                    Console.Write("StudentLimit (5-18): ");
                    int limit = int.Parse(Console.ReadLine());

                    group = new Group(groupNo, limit);
                }

            groupMenu:
                Console.WriteLine("\nGroup Menu:");
                Console.WriteLine("1. Show all students");
                Console.WriteLine("2. Get student by id");
                Console.WriteLine("3. Add student");
                Console.WriteLine("0. Quit");
                Console.Write("Choose: ");
                string groupChoice = Console.ReadLine();

                if (groupChoice == "1")
                {
                    Student[] all = group.GetAllStudents();
                    if (all.Length == 0)
                        Console.WriteLine("Gruop has not students");
                    else
                        foreach (var s in all)
                            s.ShowInfo();
                    goto groupMenu;
                }
                else if (groupChoice == "2")
                {
                    Console.Write("Student Id: ");
                    int id = int.Parse(Console.ReadLine());

                    Student student = group.GetStudent(id);
                    if (student != null)
                        student.ShowInfo();
                    else
                        Console.WriteLine("There is no student with such ID..");
                    goto groupMenu;
                }
                else if (groupChoice == "3")
                {
                    Console.Write("Student Fullname: ");
                    string sName = Console.ReadLine();
                    Console.Write("Student Point: ");
                    double sPoint = double.Parse(Console.ReadLine());

                    Student newStudent = new Student(sName, sPoint);
                    group.AddStudent(newStudent);
                    goto groupMenu;
                }
                else if (groupChoice == "0")
                {
                    Console.WriteLine("Quit");
                }
                else
                {
                    Console.WriteLine("Wrong choose");
                    goto groupMenu;
                }
            }
            else
            {
                Console.WriteLine("Wrong choose");
                goto mainMenu;
            }
        }
    }
}
