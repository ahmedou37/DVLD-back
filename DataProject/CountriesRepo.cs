using ModelProject;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataProject
{
    public class CountriesRepo
    {
        private static string connectString = ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;


        public static List<Country> getAllCountries()
        {

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM Countries";

            SqlCommand sqlCommand = new SqlCommand(query, connection);
            List<Country> Countries = new List<Country>();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    Country country = new Country(
                                            (int)reader["CountryID"],
                                            (string)reader["CountryName"]
                                        );
                    Countries.Add(country);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return Countries;
        }

        public static Country getPersonCountry(int PersonID)
        {

            SqlConnection connection = new SqlConnection(connectString);
            string query = @"select c.CountryID , c.CountryName from Countries c join People p on c.CountryID=p.NationalityCountryID where p.PersonID=@PersonID;";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@PersonID", PersonID);
            Country Country = new Country();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    Country = new Country(
                                        (int)reader["CountryID"],
                                        (string)reader["CountryName"]
                                    );
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return Country;
        }


    }
}
