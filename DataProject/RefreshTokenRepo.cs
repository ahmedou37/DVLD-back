using ModelProject.DTOs;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;

namespace DataProject
{
    public class RefreshTokenRepo
    {
        private static string connectString = ConfigurationManager.ConnectionStrings["DBConnection"].ConnectionString;


        public static int AddRefreshToken(RefreshToken token, SqlConnection connection = null, SqlTransaction transaction = null)
        {
            int id = 0;
            bool ownConnection = false;
            if (connection == null )
            {
                ownConnection = true;
                connection = new SqlConnection(connectString);
            }
          
            string query = @"INSERT INTO RefreshTokens (UserID, TokenHash, CreatedAt, ExpireAt)
                             VALUES (@UserID, @TokenHash, @CreatedAt, @ExpireAt);
                             SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection ,transaction);
            command.Parameters.AddWithValue("@UserID", token.UserID);
            command.Parameters.AddWithValue("@TokenHash", token.TokenHash);
            command.Parameters.AddWithValue("@CreatedAt", token.CreatedAt);
            command.Parameters.AddWithValue("@ExpireAt", token.ExpireAt);

            try
            {
                if(ownConnection) connection.Open();
                id = Convert.ToInt32(command.ExecuteScalar());
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            finally
            {
                if (ownConnection) connection.Close();

            }
            return id;
        }

      
        public static RefreshToken GetByTokenHash(string tokenHash)
        {
            RefreshToken token = null;
            SqlConnection connection = new SqlConnection(connectString);
            string query = @"SELECT RefreshTokenID, UserID, TokenHash, CreatedAt, ExpireAt, RevokeAt
                             FROM RefreshTokens WHERE TokenHash = @TokenHash";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TokenHash", tokenHash);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    token = new RefreshToken(
                        (int)reader["RefreshTokenID"],
                        (int)reader["UserID"],
                        (string)reader["TokenHash"],
                        (DateTime)reader["CreatedAt"],
                        (DateTime)reader["ExpireAt"],
                        reader["RevokeAt"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["RevokeAt"]
                    );
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return token;
        }

        public static List<RefreshToken> GetByUserID(int userID)
        {
            List<RefreshToken> tokens = new List<RefreshToken>();
            SqlConnection connection = new SqlConnection(connectString);
            string query = @"SELECT RefreshTokenID, UserID, TokenHash, CreatedAt, ExpireAt, RevokeAt
                             FROM RefreshTokens WHERE UserID = @UserID ORDER BY CreatedAt DESC";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@UserID", userID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    tokens.Add(new RefreshToken(
                        (int)reader["RefreshTokenID"],
                        (int)reader["UserID"],
                        (string)reader["TokenHash"],
                        (DateTime)reader["CreatedAt"],
                        (DateTime)reader["ExpireAt"],
                        reader["RevokeAt"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["RevokeAt"]
                    ));
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return tokens;
        }

        public static bool RevokeToken(string tokenHash ,SqlConnection connection=null ,SqlTransaction transaction=null)
        {
            bool isRevoked = false, ownConnection=false;
            if (connection == null)
            {
                ownConnection = true;
                connection = new SqlConnection(connectString);
            }
           
            string query = @"UPDATE RefreshTokens SET RevokeAt = @RevokeAt
                             WHERE TokenHash = @TokenHash AND RevokeAt IS NULL";

            SqlCommand command = new SqlCommand(query, connection,transaction);
            command.Parameters.AddWithValue("@RevokeAt", DateTime.UtcNow);
            command.Parameters.AddWithValue("@TokenHash", tokenHash);

            try
            {
                if(ownConnection) connection.Open();
                isRevoked = command.ExecuteNonQuery() > 0;
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            finally
            {
                if(ownConnection) connection.Close();

            }
            return isRevoked;
        }

   
        public static bool RevokeAllForUser(int userID)
        {
            bool isRevoked = false;
            SqlConnection connection = new SqlConnection(connectString);
            string query = @"UPDATE RefreshTokens SET RevokeAt = @RevokeAt
                             WHERE UserID = @UserID AND RevokeAt IS NULL";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@RevokeAt", DateTime.UtcNow);
            command.Parameters.AddWithValue("@UserID", userID);

            try
            {
                connection.Open();
                isRevoked = command.ExecuteNonQuery() > 0;
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return isRevoked;
        }

        public static bool DeleteToken(string tokenHash)
        {
            bool isDeleted = false;
            SqlConnection connection = new SqlConnection(connectString);
            string query = "DELETE FROM RefreshTokens WHERE TokenHash = @TokenHash";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TokenHash", tokenHash);

            try
            {
                connection.Open();
                isDeleted = command.ExecuteNonQuery() > 0;
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return isDeleted;
        }

     
        public static int DeleteExpiredTokens(int retentionDays = 30)
        {
            int deleted = 0;
            SqlConnection connection = new SqlConnection(connectString);
            string query = @"DELETE FROM RefreshTokens
                             WHERE ExpireAt < DATEADD(DAY, -@RetentionDays, SYSUTCDATETIME())";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@RetentionDays", retentionDays);

            try
            {
                connection.Open();
                deleted = command.ExecuteNonQuery();
                connection.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine("error :" + e.Message);
            }
            return deleted;
        }

        public static bool RotateToken(string oldHash, RefreshToken newToken)
        {
            int addedID = 0;
            bool isRevoked = false, ok = false ;
            SqlConnection connection = new SqlConnection(connectString);
            connection.Open();
            SqlTransaction tx = connection.BeginTransaction();

            try
            {
                isRevoked = RevokeToken(oldHash,connection,tx);
                addedID = AddRefreshToken(newToken,connection,tx);

                if (isRevoked && addedID > 0)
                {
                    tx.Commit();
                    ok = true;
                }
                else tx.Rollback();
            }
            catch (Exception e)
            {
                try { tx.Rollback(); } catch { }
                Console.WriteLine("error :" + e.Message);
            }
            finally
            {
                connection.Close();
            }
            return ok;
        }
    }
}