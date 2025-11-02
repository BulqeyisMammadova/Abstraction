
using AbstractionTask.Interface;

namespace AbstractionTask
{
    public class Student : IPerson
    {
        private static int _idCounter = 1;
        public int Id { get; }
        public string Fullname { get; set; }
        public double Point { get; set; }

        public Student(string fullname, double point)
        {
            Id = _idCounter++;
            Fullname = fullname;
            Point = point;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Id: {Id}\nFullname: {Fullname} \nPoint: {Point}");
            
        }
    }
}
