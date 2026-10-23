using BisnessLayerProject;
using ModelProject;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;


namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine(UserService.login("Omar1", "12"));
            //UserService.Logout();
            //Console.WriteLine(UserService.CurrentUser.UserName);
            List<User> users = UserService.FindAllUsers();

            foreach (User user in users)
            {
                //Console.WriteLine(user.UserName);
                Console.WriteLine("user.PersonID" + user.UserName);

            }

        }

    }
}

    
