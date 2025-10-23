using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_UserAdmin.Main
{
    internal class Admin : User
    {
        public bool IsSuperAdmin { get; set; }
        public string Section { get; set; }


        public Admin(string username, string password, bool isSuperAdmin, string section, string email): base(username, password, email)
        {
            while (string.IsNullOrWhiteSpace(section))
            {
                Console.WriteLine("This section must not be empty, please check again");
                section = Console.ReadLine();
            }
            
            IsSuperAdmin = isSuperAdmin;
            Section = section;

        }

        public void ShowInfo()
        {
            Console.WriteLine($"\n-----Admin Information----");
            Console.WriteLine($"Username: {username}");
            Console.WriteLine($"password: {password}");
            Console.WriteLine($"IsSuperAdmin: {IsSuperAdmin}");
            Console.WriteLine($"Section {Section}");
            Console.WriteLine($"Email: {email}");
        }
    }
}
