using ModelProject;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Diagnostics;

namespace DataProject
{
    public class PersonRepo
    {

        private static string connectString =ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;

        public static List<Person> FindAllPeople()
        {

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM People";
            
            SqlCommand sqlCommand = new SqlCommand(query, connection);
            List<Person> Persons = new List<Person>();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    Person Person = new Person( 
                                            (int)reader["PersonID"],
                                            (string)reader["NationalNo"],
                                            (string)reader["FirstName"],
                                            (string)reader["LastName"],
                                            (DateTime)reader["DateOfBirth"],
                                            (byte)reader["Gendor"],
                                            (int)reader["NationalityCountryID"]
                                        );
                    Persons.Add(Person);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return Persons;
        }

        public static Person FindByID(int id)
        {

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM People WHERE PersonID = @id";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@id", id);
            Person Person = new Person();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    Person= new Person(
                                        (int)reader["PersonID"],
                                        (string)reader["NationalNo"],
                                        (string)reader["FirstName"],
                                        (string)reader["LastName"],
                                        (DateTime)reader["DateOfBirth"],
                                        (byte)reader["Gendor"],
                                        (int)reader["NationalityCountryID"]
                                    );
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return Person;
        }

        public static int AddPerson(Person person)
        {
            int id=0;
            SqlConnection connection = new SqlConnection(connectString);
            string query = @"INSERT INTO People (NationalNo, FirstName, LastName, DateOfBirth, Gendor, NationalityCountryID) 
                             VALUES (@NationalNo, @FirstName, @LastName, @DateOfBirth, @Gendor, @NationalityCountryID);
                             select SCOPE_IDENTITY()";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@NationalNo", person.NationalNo);
            sqlCommand.Parameters.AddWithValue("@FirstName", person.FirstName);
            sqlCommand.Parameters.AddWithValue("@LastName", person.LastName);
            sqlCommand.Parameters.AddWithValue("@DateOfBirth", person.DateOfBirth);
            sqlCommand.Parameters.AddWithValue("@Gendor", person.Gendor);
            sqlCommand.Parameters.AddWithValue("@NationalityCountryID", person.NationalityCountryID);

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

        public static bool UpdatePerson(int id ,Person person)
        {
            bool IsUpdate = false;
            SqlConnection connection = new SqlConnection(connectString);
            string query = "UPDATE People SET NationalNo = @NationalNo, FirstName = @FirstName, LastName = @LastName, DateOfBirth = @DateOfBirth, Gendor = @Gendor, NationalityCountryID = @NationalityCountryID WHERE PersonID = @PersonID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@NationalNo", person.NationalNo);
            sqlCommand.Parameters.AddWithValue("@FirstName", person.FirstName);
            sqlCommand.Parameters.AddWithValue("@LastName", person.LastName);
            sqlCommand.Parameters.AddWithValue("@DateOfBirth", person.DateOfBirth);
            sqlCommand.Parameters.AddWithValue("@Gendor", person.Gendor);
            sqlCommand.Parameters.AddWithValue("@NationalityCountryID", person.NationalityCountryID);
            sqlCommand.Parameters.AddWithValue("@PersonID", id);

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

        public static bool DeletePerson(int PersonID)
        {
            bool IsUpdate = false;

            SqlConnection connection = new SqlConnection(connectString);
            string query = "DELETE FROM People WHERE PersonID = @PersonID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@PersonID", PersonID);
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

        public static bool IsPersonExiste(int PersonID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(connectString);
            string query = "Select 1 FROM People WHERE PersonID = @PersonID";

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


        //for AppRepo
        public static bool DoesPersoneAlreadyHadLDAppTypeNotCancelled(int PersoneID, int licenseClassID, SqlConnection connection = null)
        {
            bool isFound = false;
            bool ownsConnection = false;

            if (connection == null)
            {
                ownsConnection = true;
                connection = new SqlConnection(connectString);
            }

            string query = @"SELECT 1 FROM Applications app FULL JOIN LocalDrivingLicenseApplications dl 
                           ON app.ApplicationID = dl.ApplicationID WHERE app.ApplicantPersonID = @ApplicantPersoneID
                           AND dl.LicenseClassID = @LicenseClassID and app.ApplicationStatus!=2;";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicantPersoneID", PersoneID);
            command.Parameters.AddWithValue("@LicenseClassID", licenseClassID);

            try
            {
                if(ownsConnection)
                    connection.Open();

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                }
                reader.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            finally
            {
                if (ownsConnection)
                    connection.Close();
            }
            return isFound;
        }

        public static bool DoesPersonHasActiveLicenseType(int PersonID, int licenseClassID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(connectString);
            string query = @"Select top 1 1 FROM Licenses l inner join Drivers d on d.DriverID=l.DriverID where d.PersonID=@PersonID 
                and l.LicenseClass=@licenseClass and l.IsActive=1;";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@PersonID", PersonID);
            sqlCommand.Parameters.AddWithValue("@licenseClass", licenseClassID);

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


        public static int FindPersonIDByLocalDLApp(int id)
        {
            int PersonID = 0;

            SqlConnection connection = new SqlConnection(connectString);
            string query = @"select ApplicantPersonID from Applications inner LocalDrivingLicenseApplications
                                on Applications.ApplicationID = LocalDrivingLicenseApplications.ApplicationID
                                where LocalDrivingLicenseApplicationID=@id;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    PersonID = (int)reader[0];
                    reader.Close();
                    connection.Close();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return PersonID;
        }


        public static bool IsNationalNoExist(string NationalNo)
        {
            bool isFound = false;
 
             SqlConnection   connection = new SqlConnection(connectString);

            string query = @"SELECT 1 FROM People WHERE  NationalNo = @NationalNo;";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isFound = true;
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return isFound;
        }


        public static Person FindByDetainLicenseID(int detainID)
        {
            SqlConnection connection = new SqlConnection(connectString);

            string query = @"select p.* from DetainedLicenses dl inner join Licenses l 
                                on dl.LicenseID=l.LicenseID inner join Drivers d on d.DriverID=l.DriverID 
                                inner join People p on d.PersonID=p.PersonID
                                where dl.DetainID=@detainID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@detainID", detainID);
            Person Person = new Person();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    Person = new Person(
                                        (int)reader["PersonID"],
                                        (string)reader["NationalNo"],
                                        (string)reader["FirstName"],
                                        (string)reader["LastName"],
                                        (DateTime)reader["DateOfBirth"],
                                        (byte)reader["Gendor"],
                                        (int)reader["NationalityCountryID"]
                                    );
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return Person;
        }
    }
}
