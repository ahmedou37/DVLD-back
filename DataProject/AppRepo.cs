using DataProject;
using ModelProject;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;

namespace DataProject
{
    public class AppRepo
    {
        private static string connectString = ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;


        public static List<Application> FindAllApplications()
        {
            List<Application> applications = new List<Application>();

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM Applications";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    Application app = new Application(
                        (int)reader["ApplicationID"],
                        (int)reader["ApplicantPersonID"],
                        (DateTime)reader["ApplicationDate"],
                        (int)reader["ApplicationTypeID"],
                        (byte)reader["ApplicationStatus"],
                        (DateTime)reader["LastStatusDate"],
                        (decimal)reader["PaidFees"],
                        (int)reader["CreatedByUserID"]
                    );
                    applications.Add(app);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return applications;
        }

        public static Application FindAppByID(int id)
        {
            Application app = new Application();

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM Applications WHERE ApplicationID = @ApplicationID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", id);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    app = new Application(
                        (int)reader["ApplicationID"],
                        (int)reader["ApplicantPersonID"],
                        (DateTime)reader["ApplicationDate"],
                        (int)reader["ApplicationTypeID"],
                        (byte)reader["ApplicationStatus"],
                        (DateTime)reader["LastStatusDate"],
                        (decimal)reader["PaidFees"],
                        (int)reader["CreatedByUserID"]
                    );
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return app;
        }


        //local
        public static List<LocalDLAppDTO> FindAllLocalDLApps()
        {
            List<LocalDLAppDTO> localDLApps = new List<LocalDLAppDTO>();

            SqlConnection connection = new SqlConnection(connectString);
            string query = @"SELECT l.*,FullName=p.FirstName+' '+p.LastName,p.NationalNo,a.ApplicationDate,a.ApplicationStatus
                            FROM LocalDrivingLicenseApplications l
                            inner join People p on l.PersonID=p.PersonID
                            inner join Applications a on a.ApplicationID=l.ApplicationID;";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    LocalDLAppDTO app = new LocalDLAppDTO(
                        (int)reader["LocalDrivingLicenseApplicationID"],
                        (int)reader["LicenseClassID"],
                        (int)reader["ApplicationID"],
                        (int)reader["TestsPassed"],
                        (int)reader["PersonID"],
                        (string)reader["FullName"],
                        (string)reader["NationalNo"],
                        (byte)reader["ApplicationStatus"],
                        (DateTime)reader["ApplicationDate"]
                    );
                    localDLApps.Add(app);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return localDLApps;
        }

        public static LocalDLApp FindLocalDLAppByID(int id)
        {
            LocalDLApp app = new LocalDLApp();

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID = @id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    app = new LocalDLApp(
                        (int)reader["LocalDrivingLicenseApplicationID"],
                        (int)reader["LicenseClassID"],
                        (int)reader["ApplicationID"],
                        (int)reader["TestsPassed"],
                        (int)reader["PersonID"]
                    );
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return app;
        }
      
        public static List<LocalDLApp> FindByLicenseClassID(int licenseClassID)
        {
            List<LocalDLApp> apps = new List<LocalDLApp>();

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM LocalDrivingLicenseApplications WHERE LicenseClassID = @LicenseClassID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseClassID", licenseClassID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    LocalDLApp app = new LocalDLApp(
                        (int)reader["LocalDrivingLicenseApplicationID"],
                        (int)reader["LicenseClassID"],
                        (int)reader["ApplicationID"],
                        (int)reader["TestsPassed"],
                        (int)reader["PersonID"]
                    );
                    apps.Add(app);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return apps;
        }

        public static int AddLocalDLApp(LocalDLApp app, int createdBy)
        {
            int newID = 0;
            SqlConnection connection = new SqlConnection(connectString);
            SqlTransaction transaction = null;

            //if (PersonRepo.DoesPersoneAlreadyHadLDApplicationType(PersoneID,app.LicenseClassID,connection)) { return false; }

            try
            {
                connection.Open();
                transaction = connection.BeginTransaction();
               // decimal fees = AppTypesRepo.GetAppTypeFees(1);

                int appID = AddApplication(app.PersonID,1, createdBy, connection, transaction);

                string query = @"INSERT INTO LocalDrivingLicenseApplications 
                      (LicenseClassID, ApplicationID, TestsPassed , PersonID) VALUES 
                      (@LicenseClassID, @ApplicationID, @TestsPassed, @PersonID);
                      select SCOPE_IDENTITY()";
                SqlCommand command = new SqlCommand(query, connection, transaction);

                command.Parameters.AddWithValue("@LicenseClassID", app.LicenseClassID);
                command.Parameters.AddWithValue("@ApplicationID", appID);
                command.Parameters.AddWithValue("@TestsPassed", 0);
                command.Parameters.AddWithValue("@PersonID", app.PersonID);

                object result = command.ExecuteScalar();

                if (result != null && result != DBNull.Value && appID > 0)
                {
                    newID = Convert.ToInt32(result);
                    transaction.Commit();
                }
                else
                {
                    transaction.Rollback();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
                if (transaction != null)
                {
                    try { transaction.Rollback(); } catch { }
                }
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }

            return newID;
        }

        public static bool UpdateLocalDLApp(LocalDLApp app)
        {
            bool isUpdated = false;

            SqlConnection connection = new SqlConnection(connectString);
            string query = "UPDATE LocalDrivingLicenseApplications SET LicenseClassID = @LicenseClassID, ApplicationID = @ApplicationID WHERE LocalDrivingLicenseApplicationID = @ID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseClassID", app.LicenseClassID);
            command.Parameters.AddWithValue("@ApplicationID", app.ApplicationID);
            command.Parameters.AddWithValue("@ID", app.LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                int effectedRows = command.ExecuteNonQuery();
                if (effectedRows > 0)
                {
                    isUpdated = true;
                }
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return isUpdated;
        }
        
        public static bool DeleteLocalDLApp(int id)
        {
            bool isDeleted = false;

            SqlConnection connection = new SqlConnection(connectString);
            string query = "DELETE FROM LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID = @ID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ID", id);

            try
            {
                connection.Open();
                int effectedRows = command.ExecuteNonQuery();
                if (effectedRows > 0)
                {
                    isDeleted = true;
                }
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return isDeleted;
        }

        public static bool increeseLocalDLAppTestsPassed(int id , SqlConnection connection = null , SqlTransaction transaction = null)
        {
            Debug.WriteLine("the id : " + id);
            bool isUpdated = false;

            //if(connection ==null)
            //{
            //    connection = new SqlConnection(connectString );
            //}
            string query = "UPDATE LocalDrivingLicenseApplications SET TestsPassed = TestsPassed+1 WHERE LocalDrivingLicenseApplicationID = @ID";

            SqlCommand command;
            //if (transaction != null)
            //{
               command= new SqlCommand(query, connection , transaction);

            //}
            //else
            //{
            //    command = new SqlCommand(query, connection);
            //}
            command.Parameters.AddWithValue("@ID", id);

            try
            {
                
                //connection.Open();
                int effectedRows = command.ExecuteNonQuery();
                if (effectedRows > 0)
                {
                    isUpdated = true;
                }
                //connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error Increesing passed test : " + e.Message);
            }
            return isUpdated;
        }
        
        public static bool IsLocalDLAppExiste(int LocalDLAppID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(connectString);
            string query = "Select 1 FROM LocalDrivingLicenseApplications WHERE LocalDrivingLicenseApplicationID = @LocalDLAppID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@LocalDLAppID", LocalDLAppID);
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
                Debug.WriteLine("error :" + e.Message);
            }
            return IsFound;

        }

        public static bool DoesLocalDLAppHasAppointment(int LocalDLAppID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(connectString);
            string query = "Select 1 FROM TestAppointments WHERE LocalDrivingLicenseApplicationID= @LocalDLAppID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@LocalDLAppID", LocalDLAppID);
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
                Debug.WriteLine("error :" + e.Message);
            }
            return IsFound;

        }


        public static int AddApplication(int personeId, int appTypeID, int createdBy, SqlConnection connection, SqlTransaction transaction = null)
        {
            int AppID = 0;

            decimal fees = AppTypesRepo.GetAppTypeFees(appTypeID);
            Debug.WriteLine("here : " + personeId+ "here : " + appTypeID+ "here : " + createdBy);
            string query = @"INSERT INTO Applications 
                  (ApplicantPersonID, ApplicationDate, ApplicationTypeID, 
                   ApplicationStatus, LastStatusDate, PaidFees, CreatedByUserID) 
                  VALUES 
                  (@ApplicantPersoneID, @ApplicantDate, @ApplicationTypeID, 
                   @ApplicationStatus, @LastStatusDate, @PaidFees, @CreatedByUserID);
                   SELECT SCOPE_IDENTITY();";


            SqlCommand command = new SqlCommand(query, connection, transaction);

            command.Parameters.AddWithValue("@ApplicantPersoneID", personeId);
            command.Parameters.AddWithValue("@ApplicantDate", DateTime.Now);
            command.Parameters.AddWithValue("@ApplicationTypeID", appTypeID);
            command.Parameters.AddWithValue("@ApplicationStatus", 1);
            command.Parameters.AddWithValue("@LastStatusDate", DateTime.Now);
            command.Parameters.AddWithValue("@PaidFees", fees);
            command.Parameters.AddWithValue("@CreatedByUserID", createdBy);

            try
            {
                object result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    AppID = Convert.ToInt32(result);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
                throw;
            }

            return AppID;
        }

        public static bool SetAppStatusToCompleted(int appID, SqlConnection connection, SqlTransaction transaction = null)
        {
            bool isUpdated = false;

            string query = @"update Applications set ApplicationStatus=3  , LastStatusDate=@LastStatusDate
                             where ApplicationID=@ApplicationID;";


            SqlCommand command = new SqlCommand(query, connection, transaction);

            command.Parameters.AddWithValue("@LastStatusDate", DateTime.Now);
            command.Parameters.AddWithValue("@ApplicationID", appID);

            try
            {
                int effectedRows = command.ExecuteNonQuery();
                if (effectedRows >0)
                {
                    isUpdated=true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error Updating app status to completed: " + e.Message);
                throw;
            }

            return isUpdated;
        }

        public static bool SetAppStatusToCancelled(int appID)
        {
            bool isUpdated = false;

            SqlConnection connection = new SqlConnection(connectString);

            string query = @"update Applications set ApplicationStatus=@ApplicationStatus, LastStatusDate=@LastStatusDate
                             where ApplicationID=@ApplicationID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationStatus", 2);
            command.Parameters.AddWithValue("@ApplicationID", appID);
            command.Parameters.AddWithValue("@LastStatusDate", DateTime.Now);

            try
            {
                connection.Open();
                int effectedRows = command.ExecuteNonQuery();
                if (effectedRows > 0)
                {
                    isUpdated = true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error Updating app status to cancelled : " + e.Message);
                throw;
            }
            finally
            {
                connection.Close();
            }
            
            return isUpdated;
        }


    }

}