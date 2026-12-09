using ModelProject;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataProject
{
    public class AppTypesRepo
    {
        private static string connectString = ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;

        public static List<AppType> FindAllApplicationTypes()
        {

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM ApplicationTypes";

            SqlCommand sqlCommand = new SqlCommand(query, connection);
            List<AppType> AppTypes = new List<AppType>();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    AppType AppType = new AppType(
                                            (int)reader["ApplicationTypeID"],
                                            (string)reader["ApplicationTypeTitle"],
                                            (decimal)reader["ApplicationFees"]
                                             );
                    AppTypes.Add(AppType);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return AppTypes;
        }

        public static AppType FindByID(int id)
        {

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM ApplicationTypes where ApplicationTypeID=@id";

            SqlCommand sqlCommand = new SqlCommand(query, connection);
            sqlCommand.Parameters.AddWithValue("@id", id);

            AppType AppType = new AppType();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    AppType = new AppType(
                                            (int)reader["ApplicationTypeID"],
                                            (string)reader["ApplicationTypeTitle"],
                                            (decimal)reader["ApplicationFees"]
                                             );
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return AppType;
        }

        public static bool UpdateAppType(int id, AppType appType)
        {
            Debug.WriteLine("apptype ...: " + appType.ApplicationTypeTitle);
            bool IsUpdate = false;
            SqlConnection connection = new SqlConnection(connectString);
            string query = "UPDATE ApplicationTypes SET AppLicationTypeTitle = @AppLicationTypeTitle, ApplicationFees = @ApplicationFees WHERE AppLicationTypeID = @AppLicationTypeID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@AppLicationTypeTitle", appType.ApplicationTypeTitle);
            sqlCommand.Parameters.AddWithValue("@ApplicationFees", appType.ApplicationFees);
            sqlCommand.Parameters.AddWithValue("@AppLicationTypeID", id);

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

        public static string GetAppTypeTitle(int id)
        {
            string AppTypeTitle = "";
            AppType app = new AppType();

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT ApplicationTypeTitle FROM ApplicationTypes WHERE ApplicationTypeID = @AppLicationTypeID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@AppLicationTypeID", id);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    AppTypeTitle = reader["ApplicationTypeTitle"].ToString();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return AppTypeTitle;
        }

        public static decimal GetAppTypeFees(int id, SqlConnection connection = null, SqlTransaction transaction = null)
        {
            decimal fees = 0;
            bool ownsConnection = false;

            if (connection == null)
            {
                connection = new SqlConnection(connectString);
                ownsConnection = true;
            }

            try
            {
                if (ownsConnection)
                    connection.Open();

                string query = "SELECT AppLicationFees FROM ApplicationTypes WHERE AppLicationTypeID = @AppLicationTypeID";

                SqlCommand command;
                if (transaction != null)
                    command = new SqlCommand(query, connection, transaction);
                else
                    command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@AppLicationTypeID", id);

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    fees = (decimal)reader["AppLicationFees"];
                }
                reader.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            finally
            {
                if (ownsConnection && connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }

            return fees;
        }
    }
}
