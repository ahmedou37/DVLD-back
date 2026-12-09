using ModelProject;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Configuration;

namespace DataProject
{
    public class UserRepo
    {

        private static string connectString = ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;

        public static List<UserDTO> FindAllUsers()
        {

            SqlConnection connection = new SqlConnection(connectString);
            string query = @"SELECT UserID,u.PersonID,UserName,IsActive,Role,FullName=p.FirstName+' '+p.LastName FROM Users u
                        inner join People p on u.PersonID=p.PersonID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);
            List<UserDTO> users = new List<UserDTO>();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    UserDTO user = new UserDTO((int)reader["UserID"], (string)reader["UserName"],(bool)reader["IsActive"] , (int)reader["PersonID"], (short)reader["Role"], (string)reader["FullName"]);
                    users.Add(user);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return users;
        }

        public static User FindByID(int id)
        {

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM Users WHERE userID = @id";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@id", id);
            User user = new User();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    user = new User((int)reader["userID"], (string)reader["UserName"], (string)reader["Password"], (bool)reader["IsActive"], (int)reader["PersonID"], (short)reader["Role"]);
                    reader.Close();
                }
                connection.Close();
            } catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return user;
        }

        public static UserDTO FindUserDTOByID(int id)
        {

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM Users WHERE userID = @id";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@id", id);
            UserDTO user = new UserDTO();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    user = new UserDTO((int)reader["userID"], (string)reader["UserName"], (bool)reader["IsActive"], (int)reader["PersonID"], (short)reader["Role"]);
                    reader.Close();
                }
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return user;
        }

        public static User FindByUserName(string UserName)
        {

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM Users WHERE UserName = @UserName";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@UserName", UserName);
            User user = new User();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    user = new User((int)reader["userID"], (string)reader["UserName"], (string)reader["Password"], (bool)reader["IsActive"], (int)reader["PersonID"], (short)reader["Role"]);
                    reader.Close();
                }
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return user;
        }

        public static int AddUser(User user)
        {
            int id = 0;
            SqlConnection connection = new SqlConnection(connectString);
            string query = "INSERT INTO Users (UserName ,Password ,IsActive ,PersonID ) values (@UserName,@Password ,@IsActive ,@PersoneID); select SCOPE_IDENTITY();";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@UserName", user.UserName);
            sqlCommand.Parameters.AddWithValue("@Password", user.Password);
            sqlCommand.Parameters.AddWithValue("@IsActive", user.isActive);
            sqlCommand.Parameters.AddWithValue("@PersoneID", user.PersonID);
            //sqlCommand.Parameters.AddWithValue("@Role", user.Role);

            try
            {
                connection.Open();
                Object reader = sqlCommand.ExecuteScalar();
                id = Convert.ToInt32(reader);
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return id;
        }

        public static bool UpdateUser(int id, string UserName, bool IsActive)
        {
            bool IsUpdate = false;
            SqlConnection connection = new SqlConnection(connectString);
            string query = "UPDATE Users  SET UserName=@UserName ,IsActive=@IsActive WHERE UserID = @id";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@UserName", UserName);
            sqlCommand.Parameters.AddWithValue("@IsActive", IsActive);
            sqlCommand.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();
                int effectedRows = sqlCommand.ExecuteNonQuery();
                if (effectedRows > 0)
                {
                    IsUpdate = true;
                }
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return IsUpdate;
        }

        public static bool UpdateUserPassword(int id, string Password)
        {
            bool IsUpdate = false;
            SqlConnection connection = new SqlConnection(connectString);
            string query = "UPDATE Users SET Password=@Password WHERE userID = @id";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@Password", Password);
            sqlCommand.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();
                int effectedRows = sqlCommand.ExecuteNonQuery();
                if (effectedRows > 0)
                {
                    IsUpdate = true;
                }
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return IsUpdate;
        }

        public static bool DeleteUser(int userID)
        {
            bool IsUpdate = false;

            SqlConnection connection = new SqlConnection(connectString);
            string query = "DELETE FROM Users WHERE userID = @userID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@userID", userID);
            try
            {
                connection.Open();
                int effectedRows = sqlCommand.ExecuteNonQuery();
                if (effectedRows > 0)
                {
                    IsUpdate = true;
                }
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return IsUpdate;

        }
    
        public static bool IsUserExiste(int id)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT 1 FROM Users WHERE UserID = @id";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@id", id);
            try
            {
                User user = new User();
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    reader.Close();
                }
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return IsFound;
        }

        public static bool IsUserNameExiste(string Username)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT 1 FROM Users WHERE UserName= @Username";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@Username", Username);
            try
            {
                User user = new User();
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    reader.Close();
                }
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return IsFound;
        }

    } 
}