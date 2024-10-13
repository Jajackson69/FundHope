using System;
using System.Data;
using System.Data.SqlClient;

namespace FundHopeDAL
{
    public class UserDataAccess
    {
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi526275_fhpj;User ID=dbi526275_fhpj;Password=69100GANG;TrustServerCertificate=True;";

        public DataTable GetUser(string username, string password)
        {
            string query = "SELECT * FROM Users WHERE Username = @Username AND Password = @Password";
            DataTable userTable = new DataTable(); //try to get user and password from user database

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Password", password);

                try
                {
                    connection.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(command);
                    adapter.Fill(userTable);
                }
                catch (Exception ex)
                {
                    throw new Exception("Error retrieving user: " + ex.Message);
                }
            }
            return userTable; //send to BLL
        }
    }
}
