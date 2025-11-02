using AbstractionTask.Interface;
using AbstractionTask.Models;

namespace AbstractionTask
{
   public class User : Account, IPerson
    {
        private static int _idCounter = 1;
        public int Id { get; }
        public string Fullname { get; set; }
        public string Email { get; set; }
        private string _password;

        public string Password
        {
            get => _password;
            set
            {
                if (PasswordChecker(value))
                    _password = value;
                else
                    Console.WriteLine("The password is incorrect. It must be 8 symbols, 1 uppercase letter, and 1 lowercase letter..");
            }
        }

        public User(string fullname, string email, string password)
        {
            Id = _idCounter++;
            Fullname = fullname;
            Email = email;
            Password = password;

            while (_password == null)
            {
                Console.Write("Please, try again password: ");
                Password = Console.ReadLine();
            }
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Id:{Id}\nFullname:{Fullname}\nEmail:{Email}");
            
        }
    }
}
