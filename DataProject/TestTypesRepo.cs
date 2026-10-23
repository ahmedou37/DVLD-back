using ModelProject;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataProject
{
    public class TestTypesRepo
    {
        private static string connectString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456";

        public static List<testType> FindAllTestTypes()
        {

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM TestTypes";

            SqlCommand sqlCommand = new SqlCommand(query, connection);
            List<testType> testTypes = new List<testType>();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    Debug.WriteLine("called ? :" );

                    testType testType = new testType(
                                            (int)reader["TestTypeID"],
                                            (string)reader["TestTypeTitle"],
                                            (string)reader["TestTypeDescription"],
                                            (decimal)reader["TestTypeFees"]
                                             );
                    Debug.WriteLine("testType " + testType.TestTypeID);
                    testTypes.Add(testType);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            Debug.WriteLine("list : " + testTypes.Count);
            return testTypes;
        }

        public static testType FindByID(int id)
        {

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM TestTypes where TestTypeID=@TestTypeID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);
            sqlCommand.Parameters.AddWithValue("@TestTypeID", id);

            testType testType = new testType();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                     testType = new testType(
                                            (int)reader["TestTypeID"],
                                            (string)reader["TestTypeTitle"],
                                            (string)reader["TestTypeDescription"],
                                            (decimal)reader["TestTypeFees"]
                                            );
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return testType;
        }

        public static bool UpdateTestType(int id, testType testType)
        {
            Debug.WriteLine("apptype ...: " + testType.TestTypeTitle);
            bool IsUpdate = false;
            SqlConnection connection = new SqlConnection(connectString);
            string query = @"UPDATE TestTypes SET TestTypeTitle = @TestTypeTitle,TestTypeDescription = @TestTypeDescription, TestTypeFees = @TestFees WHERE TestTypeID = @TestTypeID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@TestTypeTitle", testType.TestTypeTitle);
            sqlCommand.Parameters.AddWithValue("@TestTypeDescription", testType.TestTypeDescription);
            sqlCommand.Parameters.AddWithValue("@TestFees", testType.TestTypeFees);
            sqlCommand.Parameters.AddWithValue("@TestTypeID", id);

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

        public static decimal GetTestTypeFees(int id)
        {
            decimal fees = 0;
            testType app = new testType();

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT TestTypeFees FROM TestTypes WHERE TestTypeID = @TestTypeID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestTypeID", id);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    fees = reader.GetDecimal(reader.GetOrdinal("TestTypeFees"));
                    // Or: fees = Convert.ToDecimal(reader["AppLicationFees"]);
                    // Or: fees = (decimal)reader["AppLicationFees"];
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return fees;
        }
    }
}
