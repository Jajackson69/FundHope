using System;
using System.Data.SqlClient;
using FundHopeDAL.Interface;
using FundHopeShared;
using FundHopeShared.User;

namespace FundHopeDAL
{
    public class UserDataAccess : IUserDataAccess
    {
        private readonly string _connectionString;

        public UserDataAccess(string connectionString)
        {
            _connectionString = connectionString;
        }

        public BaseUser GetUser(string username, string password)
        {
            string query = "SELECT UserID, Username, Password, Role FROM Users WHERE Username COLLATE SQL_Latin1_General_CP1_CS_AS = @Username " +
                           "AND Password COLLATE SQL_Latin1_General_CP1_CS_AS = @Password";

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
                        byte roleValue = reader.GetByte(reader.GetOrdinal("Role"));
                        UserRole role = (UserRole)roleValue;

                        if (role == UserRole.Admin)
                        {
                            return new AdminUser
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("UserID")),
                                Username = reader.GetString(reader.GetOrdinal("Username")),
                                Password = reader.GetString(reader.GetOrdinal("Password"))
                            };
                        }
                        else if (role == UserRole.RegularUser)
                        {
                            return new RegularUser
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("UserID")),
                                Username = reader.GetString(reader.GetOrdinal("Username")),
                                Password = reader.GetString(reader.GetOrdinal("Password"))
                            };
                        }
                    }
                }
            }
            return null;
        }

        public bool InsertUser(string username, string password, string email, UserRole role)
        {
            string query = "INSERT INTO Users (Username, Password, Email, Role, CreatedAt) " +
                           "VALUES (@Username, @Password, @Email, @Role, @CreatedAt)";

            using (var connection = new SqlConnection(_connectionString))
            {
                var command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Password", password);
                command.Parameters.AddWithValue("@Email", email);
                command.Parameters.AddWithValue("@Role", (byte)role);
                command.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);

                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();

                return rowsAffected > 0;
            }
        }
    }
}
