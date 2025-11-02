using System;

namespace AbstractionTask
{
    class Group
    {
        private Student[] students;
        private int currentCount = 0;
        public string GroupNo { get; set; }
        public int StudentLimit { get; set; }

        public Group(string groupNo, int studentLimit)
        {
            while (!CheckGroupNo(groupNo))
            {
                Console.Write("GroupNo is incorrect! Please try again ");
                groupNo = Console.ReadLine();
            }
            GroupNo = groupNo;

            while (studentLimit < 5 || studentLimit > 18)
            {
                Console.Write("StudentLimit is incorrect! Enter between 5-18: ");
                studentLimit = int.Parse(Console.ReadLine());
            }
            StudentLimit = studentLimit;

            students = new Student[StudentLimit];
        }

        public bool CheckGroupNo(string groupNo)
        {
            return groupNo.Length == 5 &&
                   groupNo.Substring(0, 2).Any(char.IsUpper) &&
                  groupNo.Substring(2, 3).Any(char.IsDigit);
        }

        public void AddStudent(Student student)
        {
            if (currentCount < StudentLimit)
            {
                students[currentCount] = student;
                currentCount++;
                Console.WriteLine("Add student");
            }
            else
                Console.WriteLine("The group is full");
        }

        public Student GetStudent(int id)
        {
            for (int i = 0; i < currentCount; i++)
                if (students[i].Id == id) return students[i];
            return null;
        }

        public Student[] GetAllStudents()
        {
            Student[] result = new Student[currentCount];
            for (int i = 0; i < currentCount; i++)
                result[i] = students[i];
            return result;
        }
    }
}
