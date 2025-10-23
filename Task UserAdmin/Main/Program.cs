using Task_UserAdmin.Main;

public class Program
{
    static void Main(string[] args)
    {
        Console.Write("Username daxil edin: ");
        string username = Console.ReadLine();

        Console.Write("Password daxil edin: ");
        string password = Console.ReadLine();

        Console.Write("Is Super Admin (true/false): ");
        bool isSuperAdmin;
        while (!bool.TryParse(Console.ReadLine(), out isSuperAdmin))
        {
            Console.Write("Yanlış format! true/false daxil edin: ");
        }

        Console.Write("Section daxil edin: ");
        string section = Console.ReadLine();

        Console.Write("Email daxil edin (istəyə bağlı, boş buraxa bilərsiniz): ");
        string email = Console.ReadLine();


        Admin admin = new Admin(username, password, isSuperAdmin, section, email);

        admin.ShowInfo();

        Console.WriteLine("\nProqram bitdi.");
    }
}
    
