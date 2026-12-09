using ModelProject;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.Remoting.Messaging;

namespace DataProject
{
    public class LicenseRepo
    {
        private static string connectString = ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;


        public static int AddLocalLicense(LocalDLApp app , int createdBy, string Notes = null)
        {

            int licenseID = 0;
            SqlConnection connection = new SqlConnection(connectString);
            SqlTransaction transaction = null;

            //if(app.testPassed!=3 ){return false;}
            //if (doesPerson..

            try
            {

                connection.Open();
                transaction = connection.BeginTransaction();

                licenseClass licenseClass = getLicenseClasseByID(app.LicenseClassID);

                int driverID = DriverRepo.getDriverIdOrAddDriver(app.PersonID, createdBy,connection , transaction);
                Debug.WriteLine("is Driver added  id: " + driverID);

                bool isDriverActiveLicenseIncreased = IncreaseDriverActiveLicenses(driverID,connection,transaction);
                Debug.WriteLine("is Driver active license increased: " + isDriverActiveLicenseIncreased);

                bool isStatusUpdated = AppRepo.SetAppStatusToCompleted(app.ApplicationID,connection,transaction);
                Debug.WriteLine("is Status update : " + isStatusUpdated);


                string query = @"INSERT INTO Licenses ( ApplicationID ,DriverID, LicenseClass, IssueDate,ExpirationDate,
                                    Notes,PaidFees,IsActive,IssueReason,CreatedByUserID , IsDetained) VALUES( @ApplicationID ,@driverID, @LicenseClassID, @IssueDate,@ExpirationDate,
                                    @Notes,@PaidFees,@IsActive,@IssueReason,@CreatedByUser,0); select SCOPE_IDENTITY()";

                SqlCommand command = new SqlCommand(query, connection, transaction);


                command.Parameters.AddWithValue("@LicenseClassID", app.LicenseClassID);
                command.Parameters.AddWithValue("@ApplicationID", app.ApplicationID);
                command.Parameters.AddWithValue("@driverID", driverID);
                command.Parameters.AddWithValue("@IssueDate", DateTime.Now);
                command.Parameters.AddWithValue("@ExpirationDate", DateTime.Now.AddYears(licenseClass.DefaultValidityLenght));
                command.Parameters.AddWithValue("@Notes", (object) Notes ?? DBNull.Value);
                command.Parameters.AddWithValue("@PaidFees", licenseClass.ClassFees);
                command.Parameters.AddWithValue("@IsActive", 1);
                command.Parameters.AddWithValue("@IssueReason", 1);
                command.Parameters.AddWithValue("@CreatedByUser", createdBy);

                Object reader = command.ExecuteScalar();


                if (reader !=null && isStatusUpdated && isDriverActiveLicenseIncreased && driverID >0)
                {
                    transaction.Commit();
                    licenseID = Convert.ToInt32(reader);
                }
                else
                {
                    transaction.Rollback();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Error creating license : " + e.Message);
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

            return licenseID;
        }

        public static LicenseModel FindLicenseByID(int LicenseID)
        {

            SqlConnection connection = new SqlConnection(connectString);
            string query = "select * from Licenses where LicenseID = @LicenseID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@LicenseID", LicenseID);
            LicenseModel License = new LicenseModel();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    License = new LicenseModel(
                        (int)reader["LicenseID"],
                        (int)reader["ApplicationID"],
                        (int)reader["DriverID"],
                        (int)reader["LicenseClass"],
                        (DateTime)reader["IssueDate"],
                        (DateTime)reader["ExpirationDate"],
                        reader["Notes"] == DBNull.Value ? null : (string)reader["Notes"],
                        (decimal)reader["PaidFees"],
                        (bool)reader["IsActive"],
                        (byte)reader["IssueReason"],
                        (int)reader["CreatedByUserID"],
                        (bool)reader["IsDetained"]
                     );
                    reader.Close();
                }

            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            finally
            {
                connection.Close();
            }
            return License;
        }
        public static LicenseModel FindLicenseByAppID(int AppID)
        {

            SqlConnection connection = new SqlConnection(connectString);
            string query = "select top 1 * from Licenses where ApplicationID = @AppID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@AppID", AppID);
            LicenseModel License = new LicenseModel();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    License = new LicenseModel(
                        (int)reader["LicenseID"],
                        (int)reader["ApplicationID"],
                        (int)reader["DriverID"],
                        (int)reader["LicenseClass"],
                        (DateTime)reader["IssueDate"],
                        (DateTime)reader["ExpirationDate"],
                        reader["Notes"] == DBNull.Value ? null : (string)reader["Notes"],
                        (decimal)reader["PaidFees"],
                        (bool)reader["IsActive"],
                        (byte)reader["IssueReason"],
                        (int)reader["CreatedByUserID"],
                        (bool)reader["IsDetained"]
                     );
                    reader.Close();
                }
                
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            finally
            {
                connection.Close();
            }
            return License;
        }
        public static LicenseModel FindLicenseByLocalDLAppID(int AppID)
        {

            SqlConnection connection = new SqlConnection(connectString);
            string query = @"select * from Licenses l inner join LocalDrivingLicenseApplications app on 
                             l.ApplicationID=app.ApplicationID where app.LocalDrivingLicenseApplicationID= @AppID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@AppID", AppID);
            LicenseModel License = new LicenseModel();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    License = new LicenseModel(
                        (int)reader["LicenseID"],
                        (int)reader["ApplicationID"],
                        (int)reader["DriverID"],
                        (int)reader["LicenseClass"],
                        (DateTime)reader["IssueDate"],
                        (DateTime)reader["ExpirationDate"],
                        reader["Notes"] == DBNull.Value ? null : (string)reader["Notes"],
                        (decimal)reader["PaidFees"],
                        (bool)reader["IsActive"],
                        (byte)reader["IssueReason"],
                        (int)reader["CreatedByUserID"],
                        (bool)reader["IsDetained"]
                     );
                    reader.Close();
                }

            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            finally
            {
                connection.Close();
            }
            return License;
        }

        public static List<LicenseModel> FindLicensesByPersonID(int PersonID)
        {

            SqlConnection connection = new SqlConnection(connectString);
            string query = @"select l.LicenseID, l.ApplicationID, l.DriverID, l.LicenseClass,
                               l.IssueDate, l.ExpirationDate, l.Notes, l.PaidFees,
                               l.IsActive, l.IssueReason, l.CreatedByUserID , l.IsDetained 
                               from Licenses l inner join Drivers d on l.DriverID=d.DriverID 
                               where d.PersonID=@PersonID;"
;

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@PersonID", PersonID);
           List<LicenseModel> Licenses = new List<LicenseModel>();

            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    LicenseModel License = new LicenseModel(
                        (int)reader["LicenseID"],
                        (int)reader["ApplicationID"],
                        (int)reader["DriverID"],
                        (int)reader["LicenseClass"],
                        (DateTime)reader["IssueDate"],
                        (DateTime)reader["ExpirationDate"],
                        reader["Notes"] == DBNull.Value ? null : (string)reader["Notes"],
                        (decimal)reader["PaidFees"],
                        (bool)reader["IsActive"],
                        (byte)reader["IssueReason"],
                        (int)reader["CreatedByUserID"],
                        (bool)reader["IsDetained"]
                     );
                    Licenses.Add(License);
                }
                    reader.Close();

            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            finally
            {
                connection.Close();
            }
            return Licenses;
        }





        //internationals
        public static List<InternationalLicenseModel> FindAllInternationalLicenses()
        {
            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM InternationalLicenses";

            SqlCommand sqlCommand = new SqlCommand(query, connection);
            List<InternationalLicenseModel> InternationalLicenses = new List<InternationalLicenseModel>();

            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    InternationalLicenseModel InternationalLicense = new InternationalLicenseModel(
                        (int)reader["InternationalLicenseID"],
                        (int)reader["ApplicationID"],
                        (int)reader["DriverID"],
                        (int)reader["IssuedUsingLocalLicenseID"],
                        (DateTime)reader["IssueDate"],
                        (DateTime)reader["ExpirationDate"],
                        (bool)reader["IsActive"],
                        (int)reader["CreatedByUserID"]
                    );
                    InternationalLicenses.Add(InternationalLicense);
                }
                reader.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            finally
            {
                connection.Close();
            }
            return InternationalLicenses;
        }

        public static List<int> AddInternationalLicense(LicenseModel license ,int personID, int createdBy)
        {
            Debug.WriteLine("called add int li");

            int intLicenseID =0 , appID = 0;
            SqlConnection connection = new SqlConnection(connectString);
            SqlTransaction transaction = null;

            //.1.license is active and not expired , 2. license of class 3 , 3.the person doesn't has one 

            try
            {
                connection.Open();
                transaction = connection.BeginTransaction();

                appID = AppRepo.AddApplication(personID, 6, createdBy, connection, transaction);
                Debug.WriteLine("appID "+appID);

                string query = @"INSERT INTO InternationalLicenses 
                              ( ApplicationID, DriverID , IssuedUsingLocalLicenseID,IssueDate,ExpirationDate,
                                IsActive,CreatedByUserID) VALUES ( @ApplicationID, @DriverID ,
                                @IssuedUsingLocalLicenseID,@IssueDate,@ExpirationDate,@IsActive,@CreatedByUserID);
                                 select SCOPE_IDENTITY()";
                SqlCommand command = new SqlCommand(query, connection, transaction);

                command.Parameters.AddWithValue("@ApplicationID", appID);
                command.Parameters.AddWithValue("@DriverID", license.DriverID);
                command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", license.LicenseID);
                command.Parameters.AddWithValue("@IssueDate", DateTime.Now);
                command.Parameters.AddWithValue("@ExpirationDate", DateTime.Now.AddYears(1));
                command.Parameters.AddWithValue("@IsActive", 1);
                command.Parameters.AddWithValue("@CreatedByUserID", createdBy);

                Object reader = command.ExecuteScalar();
                Debug.WriteLine("reader is null ? : " + reader == null);


                if (reader != null && appID > 0)
                {
                    transaction.Commit();
                    intLicenseID = Convert.ToInt32(reader);
                }
                else
                {
                    Debug.WriteLine("nooooo");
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

            return new List<int> { appID , intLicenseID };
        }

        public static InternationalLicenseModel FindInternationalLicenseByID(int IntAppID)
        {
            SqlConnection connection = new SqlConnection(connectString);
            string query = "select top 1 * from InternationalLicenses where InternationalLicenseID = @IntAppID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);
            sqlCommand.Parameters.AddWithValue("@IntAppID", IntAppID);

            InternationalLicenseModel InternationalLicense = new InternationalLicenseModel();

            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    InternationalLicense = new InternationalLicenseModel(
                        (int)reader["InternationalLicenseID"],
                        (int)reader["ApplicationID"],
                        (int)reader["DriverID"],
                        (int)reader["IssuedUsingLocalLicenseID"],
                        (DateTime)reader["IssueDate"],
                        (DateTime)reader["ExpirationDate"],
                        (bool)reader["IsActive"],
                        (int)reader["CreatedByUserID"]
                    );
                    reader.Close();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            finally
            {
                connection.Close();
            }
            return InternationalLicense;
        }

        public static InternationalLicenseModel FindInternationalLicenseByAppID(int AppID)
        {
            SqlConnection connection = new SqlConnection(connectString);
            string query = "select top 1 * from InternationalLicenses where ApplicationID = @AppID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);
            sqlCommand.Parameters.AddWithValue("@AppID", AppID);

            InternationalLicenseModel InternationalLicense = new InternationalLicenseModel();

            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    InternationalLicense = new InternationalLicenseModel(
                        (int)reader["InternationalLicenseID"],
                        (int)reader["ApplicationID"],
                        (int)reader["DriverID"],
                        (int)reader["IssuedUsingLocalLicenseID"],
                        (DateTime)reader["IssueDate"],
                        (DateTime)reader["ExpirationDate"],
                        (bool)reader["IsActive"],
                        (int)reader["CreatedByUserID"]
                    );
                    reader.Close();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            finally
            {
                connection.Close();
            }
            return InternationalLicense;
        }

        public static List<InternationalLicenseModel> FindInternationalLicensesByPersonID(int PersonID)
        {
            SqlConnection connection = new SqlConnection(connectString);
            string query = @"select il.InternationalLicenseID, il.ApplicationID, il.DriverID,
                                il.IssuedUsingLocalLicenseID, il.IssueDate, il.ExpirationDate,
                                il.IsActive, il.CreatedByUserID from InternationalLicenses il 
                                inner join Drivers d on il.DriverID = d.DriverID 
                                where d.PersonID = @PersonID;";


            SqlCommand sqlCommand = new SqlCommand(query, connection);
            sqlCommand.Parameters.AddWithValue("@PersonID", PersonID);

            List<InternationalLicenseModel> InternationalLicenses = new List<InternationalLicenseModel>();

            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    InternationalLicenseModel internationalLicense = new InternationalLicenseModel(
                        (int)reader["InternationalLicenseID"],
                        (int)reader["ApplicationID"],
                        (int)reader["DriverID"],
                        (int)reader["IssuedUsingLocalLicenseID"],
                        (DateTime)reader["IssueDate"],
                        (DateTime)reader["ExpirationDate"],
                        (bool)reader["IsActive"],
                        (int)reader["CreatedByUserID"]
                    );
                    InternationalLicenses.Add(internationalLicense);
                }
                reader.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            finally
            {
                connection.Close();
            }
            return InternationalLicenses;
        }

        public static bool doesPersonHasActiveIntLicense(int PersonID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(connectString);
            string query = @"select 1 from InternationalLicenses IL join Applications app on app.ApplicationID = IL.ApplicationID 
                            where app.ApplicantPersonID=@PersonID";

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

        public static bool IsLicenseExpired(int licenseID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(connectString);
            string query = @"select 1 from Licenses where LicenseID=@LicenseID and ExpirationDate<GETDATE()";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@LicenseID", licenseID);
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


        //renew
        public static List<int> RenewLicense(LicenseModel license, int createdBy, string Notes = null)
        {
            int newLicenseID = 0, appID = 0;
            SqlConnection connection = new SqlConnection(connectString);
            SqlTransaction transaction = null;

            //is the license expired and existed

            try
            {

                connection.Open();
                transaction = connection.BeginTransaction();
                int personID = getPersonIDByLicenseID(license.LicenseID);

                appID = AppRepo.AddApplication(personID, 2, createdBy, connection, transaction);

                licenseClass licenseClass = getLicenseClasseByID(license.LicenseClass);

                string query = @"INSERT INTO Licenses ( ApplicationID ,DriverID, LicenseClass, IssueDate,ExpirationDate,
                                    Notes,PaidFees,IsActive,IssueReason,CreatedByUserID ,IsDetained) VALUES( @ApplicationID ,@driverID, @LicenseClassID, @IssueDate,@ExpirationDate,
                                    @Notes,@PaidFees,@IsActive,@IssueReason,@CreatedByUser ,0); select SCOPE_IDENTITY()";
                SqlCommand command = new SqlCommand(query, connection, transaction);


                command.Parameters.AddWithValue("@LicenseClassID",licenseClass.LicenseClassID);
                command.Parameters.AddWithValue("@driverID", license.DriverID);
                command.Parameters.AddWithValue("@ApplicationID", appID);
                command.Parameters.AddWithValue("@IssueDate", DateTime.Now);
                command.Parameters.AddWithValue("@ExpirationDate", DateTime.Now.AddYears(licenseClass.DefaultValidityLenght));
                command.Parameters.AddWithValue("@Notes", (object)Notes??DBNull.Value);
                command.Parameters.AddWithValue("@PaidFees", licenseClass.ClassFees);
                command.Parameters.AddWithValue("@IsActive", 1);
                command.Parameters.AddWithValue("@IssueReason", 2);
                command.Parameters.AddWithValue("@CreatedByUser", createdBy);


                bool isLicenseLocked = DesactivateLicense(license.LicenseID,connection,transaction);

                Object reader = command.ExecuteScalar();


                if (reader != null && appID>0 && isLicenseLocked)
                {
                    transaction.Commit();
                    newLicenseID = Convert.ToInt32(reader);
                }
                else
                {
                    transaction.Rollback();
                }
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.ToString()); 
                return new List<int> { 0, 0 };
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }

            return new List<int>() { appID , newLicenseID};
        }

        //replacement for damage
        public static List<int> ReplacementForDamageLicense(LicenseModel license, int createdBy)
        {
            int newLicenseID = 0, appID = 0;
            SqlConnection connection = new SqlConnection(connectString);
            SqlTransaction transaction = null;

            try
            {
                connection.Open();
                transaction = connection.BeginTransaction();

                int personID = getPersonIDByLicenseID(license.LicenseID);

                appID = AppRepo.AddApplication(personID, 4, createdBy, connection, transaction);
                licenseClass licenseClass = getLicenseClasseByID(license.LicenseClass);

                string query = @"INSERT INTO Licenses ( ApplicationID ,DriverID, LicenseClass, IssueDate,ExpirationDate,
                         Notes,PaidFees,IsActive,IssueReason,CreatedByUserID,IsDetained) VALUES( @ApplicationID ,@driverID, @LicenseClassID, @IssueDate,@ExpirationDate,
                         @Notes,@PaidFees,@IsActive,@IssueReason,@CreatedByUser,0); select SCOPE_IDENTITY()";
                SqlCommand command = new SqlCommand(query, connection, transaction);

                command.Parameters.AddWithValue("@LicenseClassID", licenseClass.LicenseClassID); 
                command.Parameters.AddWithValue("@driverID", license.DriverID);        
                command.Parameters.AddWithValue("@ApplicationID", appID);
                command.Parameters.AddWithValue("@IssueDate", DateTime.Now);
                command.Parameters.AddWithValue("@ExpirationDate", DateTime.Now.AddYears(licenseClass.DefaultValidityLenght));
                command.Parameters.AddWithValue("@Notes", (object)license.Notes ?? DBNull.Value);
                command.Parameters.AddWithValue("@PaidFees", licenseClass.ClassFees);
                command.Parameters.AddWithValue("@IsActive", 1);
                command.Parameters.AddWithValue("@IssueReason", 3);
                command.Parameters.AddWithValue("@CreatedByUser", createdBy);

                bool isLocked = DesactivateLicense(license.LicenseID, connection, transaction);

                Object reader = command.ExecuteScalar();

                if (reader != null && appID > 0 && isLocked)
                {
                    transaction.Commit();
                    newLicenseID = Convert.ToInt32(reader);
                }
                else
                {
                    transaction.Rollback();
                }
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.ToString());       
                if (transaction != null)
                {
                    try { transaction.Rollback(); } catch { }
                }
                return new List<int> { 0, 0 };   
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }

            return new List<int>() { appID, newLicenseID };
        }

        //replacement for lost 
        public static List<int> ReplacementForLostLicense(LicenseModel license, int createdBy)
        {
            int newLicenseID = 0, appID = 0;
            SqlConnection connection = new SqlConnection(connectString);
            SqlTransaction transaction = null;

            try
            {
                connection.Open();
                transaction = connection.BeginTransaction();

                int personID = getPersonIDByLicenseID(license.LicenseID);

                appID = AppRepo.AddApplication(personID, 3, createdBy, connection, transaction);

                licenseClass licenseClass = getLicenseClasseByID(license.LicenseClass);

                string query = @"INSERT INTO Licenses ( ApplicationID ,DriverID, LicenseClass, IssueDate,ExpirationDate,
                         Notes,PaidFees,IsActive,IssueReason,CreatedByUserID ,IsDetained) VALUES( @ApplicationID ,@driverID, @LicenseClassID, @IssueDate,@ExpirationDate,
                         @Notes,@PaidFees,@IsActive,@IssueReason,@CreatedByUser ,0); select SCOPE_IDENTITY()";
                SqlCommand command = new SqlCommand(query, connection, transaction);

                command.Parameters.AddWithValue("@LicenseClassID", licenseClass.LicenseClassID); 
                command.Parameters.AddWithValue("@driverID", license.DriverID);      
                command.Parameters.AddWithValue("@ApplicationID", appID);
                command.Parameters.AddWithValue("@IssueDate", DateTime.Now);
                command.Parameters.AddWithValue("@ExpirationDate", DateTime.Now.AddYears(licenseClass.DefaultValidityLenght));
                command.Parameters.AddWithValue("@Notes", (object)license.Notes ?? DBNull.Value);
                command.Parameters.AddWithValue("@PaidFees", licenseClass.ClassFees);
                command.Parameters.AddWithValue("@IsActive", 1);
                command.Parameters.AddWithValue("@IssueReason", 4);
                command.Parameters.AddWithValue("@CreatedByUser", createdBy);

                bool isLocked = DesactivateLicense(license.LicenseID, connection, transaction);


                Object reader = command.ExecuteScalar();

                if (reader != null && appID > 0 && isLocked)
                {
                    transaction.Commit();
                    newLicenseID = Convert.ToInt32(reader);
                }
                else
                {
                    transaction.Rollback();
                }
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.ToString());
                if (transaction != null)
                {
                    try { transaction.Rollback(); } catch { }
                }
                return new List<int> { 0, 0 };
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }

            return new List<int>() { appID, newLicenseID };
        }


        public static bool setIsDetainedLicense(int licenseID,bool isDetained, SqlConnection connection = null, SqlTransaction transaction = null)
        {
            bool isUpdated = false;
            bool ownsConnection = false;

            if (connection == null)
            {
                connection = new SqlConnection(connectString);
                ownsConnection = true;
            }

            string query = "Update Licenses set IsDetained = @isDetained WHERE LicenseID = @LicenseID ";

            SqlCommand command;
            if (transaction != null)
            {
                command = new SqlCommand(query, connection, transaction);

            }
            else
            {
                command = new SqlCommand(query, connection);
            }

            //   command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", licenseID);
            command.Parameters.AddWithValue("@isDetained", isDetained);

            try
            {
                if (ownsConnection)
                    connection.Open();

                int effectedRows = command.ExecuteNonQuery();
                if (effectedRows > 0)
                {
                    isUpdated = true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            finally
            {
                if (ownsConnection)
                    connection.Close();
            }
            return isUpdated;

        }

        //detain 
        public static int DetainLicense(int licenseID, int createdBy, decimal FineFeet)
        {

            int detainID = 0;
            bool isDetainedUpdated = false;
            SqlConnection connection = new SqlConnection(connectString);
            SqlTransaction transaction = null;

            try
            {
                connection.Open();
                transaction = connection.BeginTransaction();

                string query = @"INSERT INTO DetainedLicenses (LicenseID,DetainDate,FineFees,CreatedByUserID
                                ,IsReleased) VALUES 
                                (@LicenseID,@DetainDate,@FineFees,@CreatedByUserID,@IsReleased);
                                 select SCOPE_IDENTITY()";

                SqlCommand command = new SqlCommand(query, connection,transaction);

                command.Parameters.AddWithValue("@LicenseID", licenseID);
                command.Parameters.AddWithValue("@DetainDate", DateTime.Now);
                command.Parameters.AddWithValue("@FineFees", FineFeet);
                command.Parameters.AddWithValue("@CreatedByUserID",createdBy);
                command.Parameters.AddWithValue("@IsReleased", false);

                isDetainedUpdated = setIsDetainedLicense(licenseID, true , connection,transaction);

                Object reader = command.ExecuteScalar();

                if (reader != null && isDetainedUpdated)
                {
                    transaction.Commit();
                    detainID = Convert.ToInt32(reader);
                }
                else
                {
                    transaction.Rollback();
                }
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.ToString());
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

            return detainID;
        }


        //release
        public static int ReleaseLicense(int detainID,int licenseID , int createdBy)
        {
            Debug.WriteLine("called release ");
            int releasedAppID = 0;
            SqlConnection connection = new SqlConnection(connectString);
            SqlTransaction transaction = null;
        
            try
            {
                connection.Open();
                transaction = connection.BeginTransaction();

                int personID = getPersonIDByLicenseID(licenseID);
                int appID = AppRepo.AddApplication(personID, 5, createdBy, connection, transaction);

                bool isDetainedUpdated = setIsDetainedLicense(licenseID, false, connection, transaction);

                string query = @"UPDATE DetainedLicenses
                                    SET IsReleased          = @IsReleased,
                                        ReleaseDate         = @ReleaseDate,
                                        ReleasedByUserID    = @ReleasedByUserID,
                                        ReleaseApplicationID = @ReleaseApplicationID
                                    WHERE DetainID = @DetainID;";

                SqlCommand command = new SqlCommand(query, connection,transaction);

                command.Parameters.AddWithValue("@IsReleased", 1);
                command.Parameters.AddWithValue("@ReleaseDate", DateTime.Now);
                command.Parameters.AddWithValue("@ReleasedByUserID", createdBy);
                command.Parameters.AddWithValue("@ReleaseApplicationID", appID);
                command.Parameters.AddWithValue("@DetainID", detainID);

                int effectedRows = command.ExecuteNonQuery();

                if (effectedRows > 0 && appID > 0 && isDetainedUpdated)
                {
                    transaction.Commit();
                    releasedAppID = appID;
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

            return releasedAppID;
        }


        public static bool IsLicenseDetained(int LicenseID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(connectString);
            string query = "Select 1 FROM DetainedLicenses WHERE LicenseID = @LicenseID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@LicenseID", LicenseID);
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

        public static int GetDetainedLicenseID(int LicenseID)
        {
            int DetainID = 0;

            SqlConnection connection = new SqlConnection(connectString);
            string query = "Select DetainID FROM DetainedLicenses WHERE LicenseID = @LicenseID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@LicenseID", LicenseID);
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read() && reader !=null && reader[0] != DBNull.Value)
                {
                    DetainID = (int)reader[0] ;
                }
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return DetainID;

        }
        public static int GetLicenseIDByDetainedID(int DetainID)
        {
            int licenseID = 0;

            SqlConnection connection = new SqlConnection(connectString);
            string query = "select l.LicenseID from Licenses l join DetainedLicenses dl on l.LicenseID=dl.LicenseID where dl.DetainID=@DetainID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@DetainID", DetainID);
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read() && reader != null && reader[0] != DBNull.Value)
                {
                    licenseID = (int)reader[0];
                }
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return licenseID;

        }


        //license classes
        public static List<licenseClass> getAllLicenseClasses()
        {
            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM LicenseClasses";

            SqlCommand sqlCommand = new SqlCommand(query, connection);
            List<licenseClass> licenseClasses = new List<licenseClass>();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    licenseClass licenseClass = new licenseClass(
                                            (int)reader["LicenseClassID"],
                                            (string)reader["ClassName"],
                                            (string)reader["ClassDescription"],
                                            Convert.ToInt32(reader["MinimumAllowedAge"]),
                                            Convert.ToInt32(reader["DefaultValidityLength"]),
                                            (decimal)reader["ClassFees"]
                                        );
                    licenseClasses.Add(licenseClass);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return licenseClasses;
        }

        public static licenseClass getLicenseClasseByID(int licenseClassID)
        {
            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM LicenseClasses where LicenseClassID = @licenseClassID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);
            sqlCommand.Parameters.AddWithValue("@licenseClassID", licenseClassID);

            licenseClass licenseClass = new licenseClass();
            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                if (reader.Read())
                {
                    licenseClass = new licenseClass(
                                            (int)reader["LicenseClassID"],
                                            (string)reader["ClassName"],
                                            (string)reader["ClassDescription"],
                                            Convert.ToInt32(reader["MinimumAllowedAge"]),     
                                            Convert.ToInt32(reader["DefaultValidityLength"]),
                                            (decimal)reader["ClassFees"]
                                        );
                    reader.Close();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            finally
            {
                connection.Close();
            }
            return licenseClass;
        }


        public static bool DesactivateLicense(int licenseID , SqlConnection connection=null , SqlTransaction transaction=null)
        {
            bool IsFound = false;
            bool ownsConnection = false;

            if (connection == null)
            {
                connection = new SqlConnection(connectString);
                ownsConnection = true;
            }

            string query = "Update Licenses set IsActive=0 WHERE LicenseID = @LicenseID ";

            SqlCommand command;
            if (transaction != null)
            {
                command = new SqlCommand(query, connection, transaction);

            }
            else
            {
                command = new SqlCommand(query, connection);
            }

         //   command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", licenseID);

            try
            {
                if(ownsConnection)
                    connection.Open();

                int effectedRows = command.ExecuteNonQuery();
                if (effectedRows > 0)
                {
                    IsFound = true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            finally
            {
                if(ownsConnection)
                    connection.Close();
            }
            return IsFound;

        }

        public static bool IsLicenseExiste(int LicenseID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(connectString);
            string query = "Select 1 FROM Licenses WHERE LicenseID = @LicenseID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@LicenseID", LicenseID);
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

        public static int getPersonIDByLicenseID(int LicenseID, SqlConnection connection = null)
        {
            int personID = 0;
            bool ownConnection = false;
            if (connection == null)
            {
                connection = new SqlConnection(connectString);
                ownConnection = true;
            }
            string query = "select ApplicantPersonID from Applications a join Licenses l on l.ApplicationID=a.ApplicationID where LicenseID=@LicenseID";

            SqlCommand command;

            command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                if (ownConnection)
                    connection.Open();


                using (SqlDataReader result = command.ExecuteReader())
                {
                    if (result.Read())
                    {
                        personID = Convert.ToInt32(result[0]);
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

            return personID;
        }



        public static decimal GetLicenseClassFees(int id, SqlConnection connection = null, SqlTransaction transaction = null)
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

                string query = "select ClassFees from LicenseClasses where LicenseClassID= @LicenseClassID";

                SqlCommand command;
                if (transaction != null)
                    command = new SqlCommand(query, connection, transaction);
                else
                    command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@LicenseClassID", id);

                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    fees = (decimal)reader["ClassFees"];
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


        //getdetained licenses 
        public static List<DetainedLicenseDTO> FindAllDetainedLicenses()
        {
            SqlConnection connection = new SqlConnection(connectString);
            string query = @"SELECT dl.*,FullName=p.FirstName+' '+p.LastName,p.NationalNo,p.PersonID
                            FROM DetainedLicenses dl inner join Licenses l 
                            on dl.LicenseID=l.LicenseID inner join Drivers d on d.DriverID=l.DriverID 
                            inner join People p on d.PersonID=p.PersonID;";

            SqlCommand sqlCommand = new SqlCommand(query, connection);
            List<DetainedLicenseDTO> DetainedLicenses = new List<DetainedLicenseDTO>();

            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();

                while (reader.Read())
                {
                    DetainedLicenseDTO DetainedLicense = new DetainedLicenseDTO(
                        (int)reader["DetainID"],
                        (int)reader["LicenseID"],
                        (DateTime)reader["DetainDate"],
                        (decimal)reader["FineFees"],
                        (int)reader["CreatedByUserID"],
                        (bool)reader["IsReleased"],
                        reader["ReleaseDate"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["ReleaseDate"],
                        reader["ReleasedByUserID"] == DBNull.Value ? (int?)null : (int)reader["ReleasedByUserID"],
                        reader["ReleaseApplicationID"] == DBNull.Value ? (int?)null : (int)reader["ReleaseApplicationID"],
                        (string)reader["FullName"],
                        (string)reader["NationalNo"]
                    );

                    DetainedLicenses.Add(DetainedLicense);
                }

                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }

            return DetainedLicenses;
        }

        public static DetainedLicenseModel FindDetainedLicenseByID(int DetainID)
        {
            SqlConnection connection = new SqlConnection(connectString);
            string query = "select * from DetainedLicenses where DetainID = @DetainID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);
            sqlCommand.Parameters.AddWithValue("@DetainID", DetainID);

            DetainedLicenseModel DetainedLicense = new DetainedLicenseModel();

            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();

                if (reader.Read())
                {
                    DetainedLicense = new DetainedLicenseModel(
                        (int)reader["DetainID"],
                        (int)reader["LicenseID"],
                        (DateTime)reader["DetainDate"],
                        (decimal)reader["FineFees"],
                        (int)reader["CreatedByUserID"],
                        (bool)reader["IsReleased"],
                        reader["ReleaseDate"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["ReleaseDate"],
                        reader["ReleasedByUserID"] == DBNull.Value ? (int?)null : (int)reader["ReleasedByUserID"],
                        reader["ReleaseApplicationID"] == DBNull.Value ? (int?)null : (int)reader["ReleaseApplicationID"]
                    );
                    reader.Close();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            finally
            {
                connection.Close();
            }

            return DetainedLicense;
        }

        public static DetainedLicenseModel FindDetainedLicenseByLicenseID(int LicenseID)
        {
            SqlConnection connection = new SqlConnection(connectString);
            string query = "select * from DetainedLicenses where LicenseID = @LicenseID and isReleased=0";

            SqlCommand sqlCommand = new SqlCommand(query, connection);
            sqlCommand.Parameters.AddWithValue("@LicenseID", LicenseID);

            DetainedLicenseModel DetainedLicense = new DetainedLicenseModel();

            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();

                if (reader.Read())
                {
                    DetainedLicense = new DetainedLicenseModel(
                        (int)reader["DetainID"],
                        (int)reader["LicenseID"],
                        (DateTime)reader["DetainDate"],
                        (decimal)reader["FineFees"],
                        (int)reader["CreatedByUserID"],
                        (bool)reader["IsReleased"],
                        reader["ReleaseDate"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["ReleaseDate"],
                        reader["ReleasedByUserID"] == DBNull.Value ? (int?)null : (int)reader["ReleasedByUserID"],
                        reader["ReleaseApplicationID"] == DBNull.Value ? (int?)null : (int)reader["ReleaseApplicationID"]
                    );
                    reader.Close();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            finally
            {
                connection.Close();
            }

            return DetainedLicense;
        }

    public static bool IncreaseDriverActiveLicenses(int driverID , SqlConnection connection , SqlTransaction transaction)
        {
            bool ISIncreased = false;

            string query = @"update Drivers set ActiveLicenses=ActiveLicenses+1 where DriverID=@DriverID";

            SqlCommand sqlCommand = new SqlCommand(query, connection,transaction);

            sqlCommand.Parameters.AddWithValue("@DriverID", driverID);
            try
            {
                int effectedRows = sqlCommand.ExecuteNonQuery();
                if (effectedRows > 0)
                {
                    ISIncreased = true;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return ISIncreased;
        }
    }
    }

