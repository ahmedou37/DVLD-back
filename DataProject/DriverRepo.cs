using ModelProject;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataProject
{
    public class DriverRepo
    {
        private static string connectString = ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;


        public static List<DriverDTO> FindAllDrivers()
        {
            SqlConnection connection = new SqlConnection(connectString);
            string query = @"SELECT d.*,FullName=p.FirstName+' '+p.LastName,p.NationalNo
                            FROM Drivers d inner join People p on d.PersonID=p.PersonID;";

            SqlCommand sqlCommand = new SqlCommand(query, connection);
            List<DriverDTO> Drivers = new List<DriverDTO>();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    DriverDTO Driver = new DriverDTO(
                                            (int)reader["DriverID"],
                                            (int)reader["PersonID"],
                                            (int)reader["CreatedByUserID"],
                                            (DateTime)reader["CreatedDate"],
                                            (int)reader["ActiveLicenses"],
                                            (string)reader["FullName"],
                                            (string)reader["NationalNo"]
                                        );
                    Drivers.Add(Driver);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return Drivers;
        }

        public static DriverModel FindDriverByID(int id)
        {
            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM Drivers WHERE DriverID = @id";

            SqlCommand sqlCommand = new SqlCommand(query, connection);
            sqlCommand.Parameters.AddWithValue("@id", id);

            DriverModel Driver = new DriverModel();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    Driver = new DriverModel(
                                        (int)reader["DriverID"],
                                        (int)reader["PersonID"],
                                        (int)reader["CreatedByUserID"],
                                        (DateTime)reader["CreatedDate"],
                                        (int)reader["ActiveLicenses"]
                                    );
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return Driver;
        }

        public static int AddDriver(int PersonID, int createdBy, SqlConnection connection = null, SqlTransaction transaction = null)
        {
            int driverID = 0;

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

                string query = @"INSERT INTO Drivers (PersonID, CreatedByUserID, CreatedDate , ActiveLicenses) 
                         VALUES (@PersonID, @CreatedByUserID, @CreatedDate , 0);
                         SELECT SCOPE_IDENTITY();";

                SqlCommand command;
                if (transaction != null)
                    command = new SqlCommand(query, connection, transaction);
                else
                    command = new SqlCommand(query, connection);

                int getDriverIDIfExisted = getDriverIDByPersonID(PersonID, connection, transaction);
                if (getDriverIDIfExisted > 0)
                    return getDriverIDIfExisted;


                command.Parameters.Add("@PersonID", SqlDbType.Int).Value = PersonID;
                command.Parameters.Add("@CreatedByUserID", SqlDbType.Int).Value = createdBy;
                command.Parameters.Add("@CreatedDate", SqlDbType.DateTime).Value = DateTime.Now;

                object result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    driverID = Convert.ToInt32(result);
                }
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

            return driverID;
        }

        public static int getDriverIdOrAddDriver(int PersonID, int createdBy, SqlConnection connection = null, SqlTransaction transaction = null)
        {
            int existedDriverID = getDriverIDByPersonID(PersonID);
            if (existedDriverID>0) { return existedDriverID; };

            return AddDriver(PersonID, createdBy, connection, transaction);
        }

        public static int getDriverIDByPersonID(int PersonID, SqlConnection connection = null, SqlTransaction transaction = null)
        {
            int driverID = 0;
            bool ownConnection = false;
            if (connection == null)
            {
                connection = new SqlConnection(connectString);
                ownConnection = true;
            }
            string query = "select DriverID from Drivers where PersonID=@PersonID";

            SqlCommand command;
            if (transaction != null)
            {
                command = new SqlCommand(query, connection, transaction);

            }
            else
            {
                command = new SqlCommand(query, connection);
            }

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                if (ownConnection)
                    connection.Open();


                using (SqlDataReader result = command.ExecuteReader())
                {
                    if (result.Read())
                    {
                        driverID = Convert.ToInt32(result[0]);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            finally
            {
                if (ownConnection && connection.State == ConnectionState.Open)
                    connection.Close();
            }

            return driverID;
        }

        public static bool isPersonAlreadyDriver(int PersonID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(connectString);
            string query = @"Select 1 from Drivers where PersonID=@PersonID ";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                }
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return IsFound;

        }


        public static bool DoesDriverHasInternationalLicense(int DriverID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(connectString);
            string query = @"Select 1 FROM InternationalLicense WHERE DriverID = @DriverID ";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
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
