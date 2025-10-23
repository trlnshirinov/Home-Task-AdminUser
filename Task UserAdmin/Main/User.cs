using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Task_UserAdmin.Main
{
    public class User
    {
        public string username;
        public string password;
        public string email;

        

        public string Username
        {
            get { return username; }
            set
            {
                while (true)
                { 
                    if (!string.IsNullOrEmpty(value) && value.Length > 6)
                    {
                        username = value;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Username must be min 6 characters:");
                        value = Console.ReadLine();
                    }
                }
            }

        }

        public string Password
        {
            get { return password; }
            set
            {
                while (true)
                {
                    bool hasUpper = false;
                    bool hasDigit = false;

                    if (string.IsNullOrEmpty(value) || value.Length < 8)
                    {
                        Console.WriteLine("Password must be min 8 characters, please check again ");
                        value = Console.ReadLine();
                        continue;
                    }






                    foreach (char ch in value)
                    {
                        if (char.IsUpper(ch))
                        {
                            hasUpper = true;
                        }
                        if (char.IsDigit(ch))
                        {
                            hasDigit = true;
                        }
                    }

                    if (hasUpper && hasDigit)
                    {
                        password = value;
                        break;
                    }

                    else
                    {
                        Console.WriteLine("Password must contains min a number and an upper case,please check again ");
                        value = Console.ReadLine();
                    }
                }
            }
        }

        public string Email
        {
            get { return email; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                {
                    if (value.Contains('@') && value.Contains('.') && Char.IsLetterOrDigit(value[0]) && Char.IsLetterOrDigit(value[value.Length - 1]))
                    {
                        email = value;
                    }
                    else
                    {
                        Console.WriteLine("Email format is wrong, not added");
                        email = null;
                    }
                }
                else
                {
                    email = null;
                }
            }
        }
        public User(string username, string password, string email)
        {
            Username = username;
            Password = password;
            Email = email;
        }
    }
}
