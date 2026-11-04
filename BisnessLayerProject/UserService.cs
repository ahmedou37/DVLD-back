using System;
using System.Collections.Generic;
using ModelProject;
using DataProject;
using System.Diagnostics;


namespace BisnessLayerProject
{

    public class UserService
    {

        public static User CurrentUser = new User(1,"MY","1111",true,1);

        public static List<User> FindAllUsers()
        {
            return UserRepo.FindAllUsers();
        }
        public static User FindByID(int id)
        {
            return UserRepo.FindByID(id);
        }
        public static User FindByUserName(string UserName)
        {
            return UserRepo.FindByUserName(UserName);
        }
        public static int AddUser(User user)
        {
            if (user.Password == null || user.Password == "" || user.UserName == null || user.UserName == "")
            {
                Debug.WriteLine("Username and Password Required");
                return 0;
            }
            return UserRepo.AddUser(user);
        }
        public static bool UpdateUser(int id, string UserName, bool IsActive)
        {
            return UserRepo.UpdateUser(id, UserName, IsActive);
        }
        public static bool DeleteUser(int id)
        {
            if (id == 0) { return false; }
            return UserRepo.DeleteUser(id);
        }

        public static bool checkPassword(int id, string Password, ref User user)
        {
            if (Password == null || Password == "")
            {
                Debug.WriteLine("Password Required");
                return false;
            }
            user = UserRepo.FindByID(id);
            if (user.UserId == 0) { return false; }

            return user.Password == Password;
        }

        public static bool ChangePassword(int id,  string Password)
        {
            if (Password == null || Password == "")
            {
                Debug.WriteLine("Password Required");
                return false;
            }
            if (!IsUserExiste(id)) {
                Debug.WriteLine("User not found");
                return false;
            }
            //User user = new User();
            //if (!checkPassword(id, CurrentPassword, ref user)) { return false; }

            return UserRepo.UpdateUserPassword(id, Password);
        }

        public static bool IsUserExiste(int id)
        {
            return UserRepo.IsUserExiste(id);
        }
        public static bool IsUserNameExiste(string username)
        {
            return UserRepo.IsUserNameExiste(username);
        }

        public static bool login(LoginDto login)
        {
            User user = FindByUserName(login.UserName);
            if (user.UserId == 0) { return false; }
            if (user.Password == login.Password&& user.isActive == true)
            {
                CurrentUser = user;
                return true;
            }
            return false; ;
        }

        public static bool checkPassword(int id , string password)
        {
            User user = FindByID(id);
            if (user.UserId == 0) { return false; }
            if (user.Password == password)
            {
                return true;
            }
            return false; ;
        }

        public static void Logout()
        {
            CurrentUser = new User();
        }
    }
}