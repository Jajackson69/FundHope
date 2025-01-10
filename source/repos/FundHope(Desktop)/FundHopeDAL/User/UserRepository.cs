using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using FundHopeShared.BaseUser;
using FundHopeShared.Role;
using System.Data;
using FundHopeShared;

namespace FundHopeDAL.User
{
    public class UserRepository : IUserRepository
    {
        private readonly string _connectionString;

        public UserRepository()
        {
            _connectionString = ConnectionStringProvider.GetConnectionString();
        }

        public BaseUser GetUser(string username, string enteredPassword)
        {
            string query = @"SELECT UserID, Username, Password, Email, RoleID, CreatedAt 
                     FROM Users 
                     WHERE Username COLLATE SQL_Latin1_General_CP1_CS_AS = @Username";

            using (var connection = new SqlConnection(_connectionString))
            {
                try
                {
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Username", username);

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string storedHashedPassword = reader.GetString(reader.GetOrdinal("Password"));

                            // verifies password against hashed stored
                            if (!BCrypt.Net.BCrypt.Verify(enteredPassword, storedHashedPassword))
                            {
                                return null; // Password is incorrect
                            }

                            // if correct map the user
                            int userId = reader.GetInt32(reader.GetOrdinal("UserID"));
                            string userUsername = reader.GetString(reader.GetOrdinal("Username"));

                            // store UserID and Username in loggedInUser to use later
                            LoggedInUser.UserID = userId;
                            LoggedInUser.Username = userUsername;

                            int roleId = reader.GetInt32(reader.GetOrdinal("RoleID"));

                            switch (roleId)
                            {
                                case 1: // admin
                                    return new AdminUser
                                    {
                                        Id = userId,
                                        Username = userUsername,
                                        Password = storedHashedPassword,
                                        Email = reader.GetString(reader.GetOrdinal("Email")),
                                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                                    };
                                case 2: // regular User
                                    return new RegularUser
                                    {
                                        Id = userId,
                                        Username = userUsername,
                                        Password = storedHashedPassword,
                                        Email = reader.GetString(reader.GetOrdinal("Email")),
                                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                                    };
                                default:
                                    throw new ArgumentException($"Invalid RoleID: {roleId}");
                            }
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("SQL Error: " + ex.Message);
                    throw new Exception("An error occurred while fetching the user.", ex);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    throw new Exception("An unexpected error occurred while fetching the user.", ex);
                }
            }

            return null; // user not found
        }
        public bool InsertUser(string username, string password, string email, UserRole role)
        {
            string query = @"INSERT INTO Users (Username, Password, Email, RoleID, CreatedAt) 
                     VALUES (@Username, @Password, @Email, @RoleID, @CreatedAt)";

            using (var connection = new SqlConnection(_connectionString))
            {
                try
                {
                    var command = new SqlCommand(query, connection);

                    // hash the password
                    string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);

                    command.Parameters.AddWithValue("@Username", username);
                    command.Parameters.AddWithValue("@Password", hashedPassword); // hashed password
                    command.Parameters.AddWithValue("@Email", email);
                    command.Parameters.AddWithValue("@RoleID", GetRoleId(role));
                    command.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();

                    return rowsAffected > 0;
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("SQL Error: " + ex.Message);
                    throw new Exception("An error occurred while inserting the user.", ex);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    throw new Exception("An unexpected error occurred while inserting the user.", ex);
                }
            }
        }
        private int GetRoleId(UserRole role)
        {
            try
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
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Argument Exception: {ex.Message}");
                throw; // rethrow exception
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                throw new Exception("An unexpected error occurred while determining the role ID.", ex);
            }
        }
        public DataTable GetAllRegularUsers()
        {
            string query = @"SELECT UserID, Username, Email, CreatedAt 
                     FROM Users 
                     WHERE RoleID = 2";
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dataTable = new DataTable();

                    conn.Open();
                    adapter.Fill(dataTable);
                    return dataTable;
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("SQL Error: " + ex.Message);
                    throw new Exception("An error occurred while fetching regular users.", ex);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    throw new Exception("An unexpected error occurred while fetching regular users.", ex);
                }
            }
        }
        public DataTable GetAllDeletedRegularUsers()
        {
            string query = @"SELECT DeletedUserID, UserID, Username, Email, DeletedAt, DeletedBy, ReasonForDeletion 
                     FROM DeletedUsers";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                try
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    DataTable dataTable = new DataTable();
                    connection.Open();
                    adapter.Fill(dataTable);
                    return dataTable;
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("SQL Error: " + ex.Message);
                    throw new Exception("An error occurred while fetching deleted regular users.", ex);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    throw new Exception("An unexpected error occurred while fetching deleted regular users.", ex);
                }
            }
        }
        public bool UpdateRegularUser(RegularUser user)
        {
            string query = @"UPDATE Users SET Username = @Username, Email = @Email 
                     WHERE UserID = @UserID AND RoleID = 2";

            using (var connection = new SqlConnection(_connectionString))
            {
                try
                {
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Username", user.Username);
                    command.Parameters.AddWithValue("@Email", user.Email);
                    command.Parameters.AddWithValue("@UserID", user.Id);

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("SQL Error: " + ex.Message);
                    throw new Exception("An error occurred while updating the user.", ex);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    throw new Exception("An unexpected error occurred while updating the user.", ex);
                }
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
        public string GetUsernameById(int userId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT Username FROM Users WHERE UserID = @UserID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(new SqlParameter("@UserID", userId));
                        return (string)command.ExecuteScalar();
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error: {ex.Message}");
                return null; 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return null;
            }
        }
        public BaseUser GetUserById(int userId)
        {
            string query = @"SELECT UserID, Username, Password, Email, RoleID, CreatedAt 
                     FROM Users 
                     WHERE UserID = @UserID";

            using (var connection = new SqlConnection(_connectionString))
            {
                try
                {
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@UserID", userId);

                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string storedHashedPassword = reader.GetString(reader.GetOrdinal("Password"));

                            int roleId = reader.GetInt32(reader.GetOrdinal("RoleID"));

                            switch (roleId)
                            {
                                case 1: // admin
                                    return new AdminUser
                                    {
                                        Id = userId,
                                        Username = reader.GetString(reader.GetOrdinal("Username")),
                                        Password = storedHashedPassword,
                                        Email = reader.GetString(reader.GetOrdinal("Email")),
                                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                                    };
                                case 2: // regular User
                                    return new RegularUser
                                    {
                                        Id = userId,
                                        Username = reader.GetString(reader.GetOrdinal("Username")),
                                        Password = storedHashedPassword,
                                        Email = reader.GetString(reader.GetOrdinal("Email")),
                                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                                    };
                                default:
                                    throw new ArgumentException($"Invalid RoleID: {roleId}");
                            }
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("SQL Error: " + ex.Message);
                    throw new Exception("An error occurred while fetching the user.", ex);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    throw new Exception("An unexpected error occurred while fetching the user.", ex);
                }
            }

            return null; // user not found
        }

    }
}
