using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using FundHopeDAL.Interface;
using FundHopeShared.BaseUser;
using FundHopeShared.Role;
using System.Data;
using FundHopeShared;

namespace FundHopeDAL
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository()
        {
            _connectionString = ConnectionStringProvider.GetConnectionString();
        }

        public BaseUser GetUser(string username, string password)
        {
            string query = @"SELECT UserID, Username, Password, Email, RoleID, CreatedAt 
                     FROM Users 
                     WHERE Username COLLATE SQL_Latin1_General_CP1_CS_AS = @Username 
                     AND Password COLLATE SQL_Latin1_General_CP1_CS_AS = @Password";

            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Password", password);

                connection.Open();
                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int userId = reader.GetInt32(reader.GetOrdinal("UserID"));
                        string userUsername = reader.GetString(reader.GetOrdinal("Username"));

                        // store UserID and Username in LoggedInUser to use it later
                        LoggedInUser.UserID = userId;
                        LoggedInUser.Username = userUsername;

                        int roleId = reader.GetInt32(reader.GetOrdinal("RoleID"));

                        switch (roleId)
                        {
                            case 1: // Admin
                                return new AdminUser
                                {
                                    Id = userId,
                                    Username = userUsername,
                                    Password = reader.GetString(reader.GetOrdinal("Password")),
                                    Email = reader.GetString(reader.GetOrdinal("Email")),
                                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                                };
                            case 2: // Regular User
                                return new RegularUser
                                {
                                    Id = userId,
                                    Username = userUsername,
                                    Password = reader.GetString(reader.GetOrdinal("Password")),
                                    Email = reader.GetString(reader.GetOrdinal("Email")),
                                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                                };
                            default:
                                throw new ArgumentException($"Invalid RoleID: {roleId}");
                        }
                    }
                }
            }

            return null;
        }


        public bool InsertUser(string username, string password, string email, UserRole role)
        {
            string query = @"INSERT INTO Users (Username, Password, Email, RoleID, CreatedAt) 
                             VALUES (@Username, @Password, @Email, @RoleID, @CreatedAt)";

            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Password", password);
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@RoleID", GetRoleId(role));
                command.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);

                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();

                return rowsAffected > 0;
            }
        }

        private int GetRoleId(UserRole role)
        {
            if (role is AdminRole)
            {
                return 1;
            }
            else if (role is RegularRole)
            {
                return 2;
            }

            throw new ArgumentException($"Unsupported role: {role.Name}");
        }
        public DataTable GetAllRegularUsers()
        {
            string query = @"SELECT UserID, Username, Email, CreatedAt 
                             FROM Users 
                             WHERE RoleID = 2";
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dataTable = new DataTable();

                conn.Open();
                adapter.Fill(dataTable);
                return dataTable;
            }
        }

        public DataTable GetAllDeletedRegularUsers()
        {
            string query = @"SELECT DeletedUserID, UserID, Username, Email, DeletedAt, DeletedBy, ReasonForDeletion FROM DeletedUsers";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable dataTable = new DataTable();
                connection.Open();
                adapter.Fill(dataTable);
                return dataTable;
            }
        }
        public bool UpdateRegularUser(RegularUser user)
        {
            string query = @"UPDATE Users SET Username = @Username, Password = @Password, Email = @Email 
                             WHERE UserID = @UserID AND RoleID = 2";

            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Username", user.Username);
                command.Parameters.AddWithValue("@Password", user.Password);
                command.Parameters.AddWithValue("@Email", user.Email);
                command.Parameters.AddWithValue("@UserID", user.Id);

                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }

        public void DeleteRegularUser(int userId, string deletionReason, int deletedBy)
        {
            string insertQuery = @"
        INSERT INTO DeletedUsers (UserID, Username, Email, DeletedAt, DeletedBy, ReasonForDeletion)
        SELECT UserID, Username, Email, GETDATE() AS DeletedAt, @DeletedBy AS DeletedBy, @DeletionReason AS ReasonForDeletion
        FROM Users
        WHERE UserID = @UserID AND RoleID = 2";

            string deleteQuery = "DELETE FROM Users WHERE UserID = @UserID AND RoleID = 2";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                       
                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn, transaction))
                        {
                            insertCmd.Parameters.AddWithValue("@UserID", userId);
                            insertCmd.Parameters.AddWithValue("@DeletionReason", deletionReason);
                            insertCmd.Parameters.AddWithValue("@DeletedBy", deletedBy);
                            insertCmd.ExecuteNonQuery();
                        }
                        using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn, transaction))
                        {
                            deleteCmd.Parameters.AddWithValue("@UserID", userId);
                            deleteCmd.ExecuteNonQuery();
                        }
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine("An error occurred while transferring user data.");
                        Console.WriteLine("Error Message: " + ex.Message);
                        Console.WriteLine("Stack Trace: " + ex.StackTrace);
                        throw new Exception("An error occurred while moving the user to DeletedUsers.", ex);
                    }
                }
            }
        }

    }
}
