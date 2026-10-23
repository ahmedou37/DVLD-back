using ModelProject;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;


namespace DataProject
{
    public class TestAppointmentRepo
    {
        private static string connectString = "Server=.;Database=DVLD;User Id=sa;Password=sa123456";

        public static List<TestAppointment> FindAllTestAppointments()
        {
            List<TestAppointment> testAppointments = new List<TestAppointment>();

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM TestAppointments";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    int retakeTest = 0;
                    if (reader["RetakeTestApplicationID"] != DBNull.Value)
                    {
                        retakeTest = (int)reader["RetakeTestApplicationID"];
                    }
                    TestAppointment appointment = new TestAppointment(
                        (int)reader["TestAppointmentID"],
                        (int)reader["TestTypeID"],
                        (int)reader["LocalDrivingLicenseApplicationID"],
                        (DateTime)reader["AppointmentDate"],
                        (decimal)reader["PaidFees"],
                        (int)reader["CreatedByUserId"],
                        (bool)reader["IsLocked"],
                        retakeTest
                    );
                    testAppointments.Add(appointment);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return testAppointments;
        }

        public static TestAppointment FindByID(int id)
        {
            TestAppointment appointment = new TestAppointment();

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM TestAppointments WHERE TestAppointmentID = @id";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    int retakeTest = 0;
                    if (reader["RetakeTestApplicationID"] != DBNull.Value)
                    {
                        retakeTest = (int)reader["RetakeTestApplicationID"];
                    }
                    appointment = new TestAppointment(
                        (int)reader["TestAppointmentID"],
                        (int)reader["TestTypeID"],
                        (int)reader["LocalDrivingLicenseApplicationID"],
                        (DateTime)reader["AppointmentDate"],
                        (decimal)reader["PaidFees"],
                        (int)reader["CreatedByUserId"],
                        (bool)reader["IsLocked"],
                        retakeTest
                    );
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return appointment;
        }

        public static int AddTestAppointment(TestAppointment appointment)
        {
            Debug.WriteLine("called add appointment");
            int newID = 0;

            SqlConnection connection = new SqlConnection(connectString);
            string query;
            if (appointment.RetakeTestApplicationID == 0)
            {
                query = @"INSERT INTO TestAppointments 
                    (TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserId, IsLocked) 
                    VALUES (@TestTypeID, @LocalDrivingLicenseApplicationID, @AppointmentDate, @PaidFees, @CreatedByUserId, @IsLocked);
                    select SCOPE_IDENTITY()";


            }
            else
            {
                query = @"INSERT INTO TestAppointments 
                        (TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserId, IsLocked, RetakeTestApplicationID) 
                        VALUES (@TestTypeID, @LocalDrivingLicenseApplicationID, @AppointmentDate, @PaidFees, @CreatedByUserId, @IsLocked, @RetakeTestApplicationID);
                        select SCOPE_IDENTITY()";

            }
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestTypeID", appointment.TestTypeID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", appointment.LocalDrivingLicenseApplicationID);
            command.Parameters.AddWithValue("@AppointmentDate", appointment.AppointmentDate);
            command.Parameters.AddWithValue("@PaidFees", appointment.PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserId", appointment.CreatedByUserId);
            command.Parameters.AddWithValue("@IsLocked", appointment.IsLocked);
            command.Parameters.AddWithValue("@RetakeTestApplicationID", appointment.RetakeTestApplicationID);

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    newID = Convert.ToInt32(result);
                }
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error adding test appointment: " + e.Message);
            }
            return newID;
        }

        public static bool UpdateTestAppointment(int id , DateTime appointmentDate)
        {
            bool isUpdated = false;

            SqlConnection connection = new SqlConnection(connectString);

            string query;
            //if (appointment.RetakeTestApplicationID == 0)
            //{
              query = @"UPDATE TestAppointments SET AppointmentDate = @AppointmentDate WHERE TestAppointmentID = @ID";

            //} else
            //{
            //    query = @"UPDATE TestAppointments 
            //                    SET TestTypeID = @TestTypeID, 
            //                        LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID, 
            //                        AppointmentDate = @AppointmentDate, 
            //                        PaidFees = @PaidFees, 
            //                        CreatedByUserId = @CreatedByUserId, 
            //                        IsLocked = @IsLocked, 
            //                        RetakeTestApplicationID = @RetakeTestApplicationID 
            //                    WHERE TestAppointmentID = @ID";

            //}
            SqlCommand command = new SqlCommand(query, connection);
        //    command.Parameters.AddWithValue("@TestTypeID", appointment.TestTypeID);
        //    command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", appointment.LocalDrivingLicenseApplicationID);
              command.Parameters.AddWithValue("@AppointmentDate", appointmentDate);
        //    command.Parameters.AddWithValue("@PaidFees", appointment.PaidFees);
        //    command.Parameters.AddWithValue("@CreatedByUserId", appointment.CreatedByUserId);
        //    command.Parameters.AddWithValue("@IsLocked", appointment.IsLocked);
        //    command.Parameters.AddWithValue("@RetakeTestApplicationID", appointment.RetakeTestApplicationID);
              command.Parameters.AddWithValue("@ID",id);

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

        public static bool LockTestAppointment(int appointmentID , SqlConnection connection=null , SqlTransaction transaction =null)
        {
            bool isUpdated = false;

            if (connection == null)
            {
                connection = new SqlConnection(connectString);
            }

            string query = @"UPDATE TestAppointments SET IsLocked = 1 WHERE TestAppointmentID = @ID";

            SqlCommand command;
            if (transaction != null) {
                command = new SqlCommand(query, connection,transaction);
            }
            else
            {
                command = new SqlCommand(query, connection);
            }
            command.Parameters.AddWithValue("@ID", appointmentID);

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
                Console.WriteLine("Error: " + e.Message);
            }
            return isUpdated;
        }

        public static bool DeleteTestAppointment(int id)
        {
            bool isDeleted = false;

            SqlConnection connection = new SqlConnection(connectString);
            string query = "DELETE FROM TestAppointments WHERE TestAppointmentID = @ID";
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

        public static List<TestAppointment> FindByLocalDrivingLicenseAppID(int localDrivingLicenseAppID)
        {
            List<TestAppointment> appointments = new List<TestAppointment>();

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM TestAppointments WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseAppID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    int retakeTest = 0;
                    if (reader["RetakeTestApplicationID"] != DBNull.Value)
                    {
                        retakeTest = (int)reader["RetakeTestApplicationID"];
                    }
                    TestAppointment appointment = new TestAppointment(
                        (int)reader["TestAppointmentID"],
                        (int)reader["TestTypeID"],
                        (int)reader["LocalDrivingLicenseApplicationID"],
                        (DateTime)reader["AppointmentDate"],
                        (decimal)reader["PaidFees"],
                        (int)reader["CreatedByUserId"],
                        (bool)reader["IsLocked"],
                        retakeTest
                    );
                    appointments.Add(appointment);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return appointments;
        }


        public static List<TestAppointment> FindByLocalDLAppAndTestType(int localDrivingLicenseAppID, int testTypeID)
        {
            List<TestAppointment> appointments = new List<TestAppointment>();

            SqlConnection connection = new SqlConnection(connectString);
            string query = "SELECT * FROM TestAppointments WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID and TestTypeID=@TestTypeID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseAppID);
            command.Parameters.AddWithValue("@TestTypeID", testTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    int retakeTest = 0;
                    if (reader["RetakeTestApplicationID"] != DBNull.Value)
                    {
                        retakeTest = (int)reader["RetakeTestApplicationID"];
                    }
                    TestAppointment appointment = new TestAppointment(
                        (int)reader["TestAppointmentID"],
                        (int)reader["TestTypeID"],
                        (int)reader["LocalDrivingLicenseApplicationID"],
                        (DateTime)reader["AppointmentDate"],
                        (decimal)reader["PaidFees"],
                        (int)reader["CreatedByUserId"],
                        (bool)reader["IsLocked"],
                        retakeTest
                    );
                    appointments.Add(appointment);
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return appointments;
        }

        public static TestAppointment GetLastAppointmentByLocalLAppAndTest(int localDrivingLicenseAppID , int testTypeID )
        {
            TestAppointment appointment = new TestAppointment();

            SqlConnection connection = new SqlConnection(connectString);
            string query = @"select top 1 * from TestAppointments where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID
                                and TestTypeID=@TestTypeID order by TestAppointmentID desc ";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseAppID);
            command.Parameters.AddWithValue("@TestTypeID", testTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    int retakeTest = 0;
                    if (reader["RetakeTestApplicationID"] != DBNull.Value)
                    {
                        retakeTest = (int)reader["RetakeTestApplicationID"];
                    }
                    appointment = new TestAppointment(
                        (int)reader["TestAppointmentID"],
                        (int)reader["TestTypeID"],
                        (int)reader["LocalDrivingLicenseApplicationID"],
                        (DateTime)reader["AppointmentDate"],
                        (decimal)reader["PaidFees"],
                        (int)reader["CreatedByUserId"],
                        (bool)reader["IsLocked"],
                        retakeTest
                    );
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return appointment;
        }

        public static bool DoesLocalAppHasNonLockedAppointmentsOfTestType(int localDrivingLicenseAppID, int testTypeID)
        {
            bool isTrue = false;

            SqlConnection connection = new SqlConnection(connectString);
            string query = @"select 1 from TestAppointments where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID
                                and TestTypeID=@TestTypeID and IsLocked=0";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseAppID);
            command.Parameters.AddWithValue("@TestTypeID", testTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isTrue = true;
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return isTrue;
        }

        public static bool DoesLocalAppHasPassedTestOfTestType(int localDrivingLicenseAppID, int testTypeID)
        {
            bool isTrue = false;

            SqlConnection connection = new SqlConnection(connectString);
            string query = @"SELECT 1 FROM Tests where TestAppointmentID in ( 
                                select TestAppointmentID from TestAppointments where LocalDrivingLicenseApplicationID=@LocalDrivingLicenseApplicationID
                                and TestTypeID=@TestTypeID
                                )and TestResult=1";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", localDrivingLicenseAppID);
            command.Parameters.AddWithValue("@TestTypeID", testTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    isTrue = true;
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return isTrue;
        }


        public static int TakeTest(TestAppointment appointment , int createdBy , bool isPassed , string Notes = null)
        {
            int id = 0;
            Debug.WriteLine("here 1"+appointment.LocalDrivingLicenseApplicationID + "here 1" + appointment.CreatedByUserId+ "here 1" + appointment.TestTypeID+ "here 1" + isPassed);
            bool isAdded = false, isTestIncreesed = true, isAppointmentLocked = false;
            SqlConnection connection = new SqlConnection(connectString);
            SqlTransaction transaction = null;

            //the appointment should be unlocked
            try
            {
                connection.Open();
                transaction = connection.BeginTransaction();

                string query = @"INSERT INTO Tests (TestAppointmentID, TestResult, Notes, CreatedByUserID) 
                                 VALUES (@TestAppointmentID, @TestsResult, @Notes, @CreatedBy);
                                 SELECT SCOPE_IDENTITY();";

                SqlCommand command = new SqlCommand(query, connection, transaction);
                
                command.Parameters.AddWithValue("@TestAppointmentID", appointment.TestAppointmentID);
                command.Parameters.AddWithValue("@TestsResult", isPassed);
                command.Parameters.AddWithValue("@CreatedBy", createdBy);
                command.Parameters.AddWithValue("@Notes",
                    string.IsNullOrEmpty(Notes) ? (object)DBNull.Value : Notes);
                Object reader = command.ExecuteScalar();

                if (isPassed == true)
                {
                    Debug.WriteLine("yes the test passed");
                    isTestIncreesed = AppRepo.increeseLocalDLAppTestsPassed(appointment.LocalDrivingLicenseApplicationID, connection, transaction);
                }

                isAppointmentLocked = LockTestAppointment(appointment.TestAppointmentID , connection ,transaction);

                if (reader !=null && reader != DBNull.Value && isTestIncreesed && isAppointmentLocked)
                {
                    transaction.Commit();
                    id = Convert.ToInt32(reader);
                }
                else
                { 
                    transaction.Rollback();
                    Console.WriteLine("Error in the transaction chain: " );
                    return 0;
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

            return id;
        }

        public static int RetakeTest(TestAppointment appointment, int PersoneID, int createdBy)
        {

            bool isAdded = false;
            SqlConnection connection = new SqlConnection(connectString);
            SqlTransaction transaction = null;

          //  if (PersonRepo.DoesPersoneAlreadyHadLDAppType(PersoneID, app.LicenseClassID, connection)) { return false; }


            try
            {
                connection.Open();
                transaction = connection.BeginTransaction();


                appointment.RetakeTestApplicationID = AppRepo.AddApplication(PersoneID,7, createdBy, connection, transaction);

                string query =@"INSERT INTO TestAppointments 
                                (TestTypeID, LocalDrivingLicenseApplicationID, AppointmentDate, PaidFees, CreatedByUserId, IsLocked, RetakeTestApplicationID) 
                                VALUES (@TestTypeID, @LocalDrivingLicenseApplicationID, @AppointmentDate, @PaidFees, @CreatedByUserId, @IsLocked, @RetakeTestApplicationID)";

           
                SqlCommand command = new SqlCommand(query, connection);
                command.Transaction = transaction;
                command.Parameters.AddWithValue("@TestTypeID", appointment.TestTypeID);
                command.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", appointment.LocalDrivingLicenseApplicationID);
                command.Parameters.AddWithValue("@AppointmentDate", appointment.AppointmentDate);
                command.Parameters.AddWithValue("@PaidFees", appointment.PaidFees);
                command.Parameters.AddWithValue("@CreatedByUserId", appointment.CreatedByUserId);
                command.Parameters.AddWithValue("@IsLocked", 0);
                command.Parameters.AddWithValue("@RetakeTestApplicationID", appointment.RetakeTestApplicationID);


                int effectedRows = command.ExecuteNonQuery();

                if (effectedRows > 0 && appointment.RetakeTestApplicationID > 0 )
                {
                    transaction.Commit();
                    isAdded = true;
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

            return appointment.RetakeTestApplicationID;
        }

        public static bool IsTestAppointmentValid(int testTypeID, int LocalDrivingLicenseApplicationID  , SqlConnection connection = null)
        {
            int testsPassed = -1;

            if (connection == null)
            {
                connection = new SqlConnection(connectString);
            }

            //string appointmentQuery = "select TestTypeID from TestAppointments where TestAppointmentID = @TestAppointmentID;";
            string LocalDLQuery = "select TestsPassed from LocalDrivingLicenseApplications where LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID;";

            SqlCommand LocalDLCommand = new SqlCommand(LocalDLQuery, connection);
            LocalDLCommand.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);

            try
            {
                connection.Open();
                SqlDataReader reader2 = LocalDLCommand.ExecuteReader();
                if (reader2.Read())
                {
                    testsPassed = Convert.ToInt32(reader2[0]);
                }
                reader2.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            Debug.WriteLine("testpasseds : " + testsPassed);
            return (testTypeID - 1 ) == testsPassed;

        }


        public static bool IsTestAppointmentExiste(int TestAppointmentID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(connectString);
            string query = "Select 1 FROM TestAppointments WHERE TestAppointmentID = @TestAppointmentID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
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

        public static bool DoesAppointmentHasPassedTests(int TestAppointmentID)
        {
            bool IsFound = false;

            SqlConnection connection = new SqlConnection(connectString);
            string query = "Select TestResult FROM Tests WHERE TestAppointmentID = @TestAppointmentID";

            SqlCommand sqlCommand = new SqlCommand(query, connection);

            sqlCommand.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                connection.Open();
                SqlDataReader reader = sqlCommand.ExecuteReader();
                while (reader.Read())
                {
                    if (Convert.ToByte(reader[0]) == 1)
                    {
                        IsFound = true;
                        break;
                    }
                }
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return IsFound;
        }


        public static short CountLockedAppointments( int LocalDrivingLicenseApplicationID, int testTypeID, SqlConnection connection = null)
        {
            short count  = 0;

            if (connection == null)
            {
                connection = new SqlConnection(connectString);
            }

            //string appointmentQuery = "select TestTypeID from TestAppointments where TestAppointmentID = @TestAppointmentID;";
            string LocalDLQuery = @"select count(*) FROM TestAppointments WHERE LocalDrivingLicenseApplicationID = @LocalDrivingLicenseApplicationID
                                  and IsLocked=1 and TestTypeID=@TestTypeID";

            SqlCommand LocalDLCommand = new SqlCommand(LocalDLQuery, connection);
            LocalDLCommand.Parameters.AddWithValue("@LocalDrivingLicenseApplicationID", LocalDrivingLicenseApplicationID);
            LocalDLCommand.Parameters.AddWithValue("@TestTypeID", testTypeID);

            try
            {
                connection.Open();
                SqlDataReader reader2 = LocalDLCommand.ExecuteReader();
                if (reader2.Read())
                {
                    count = Convert.ToInt16(reader2[0]);
                }
                reader2.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("Error: " + e.Message);
            }
            return count;

        }


    }
}