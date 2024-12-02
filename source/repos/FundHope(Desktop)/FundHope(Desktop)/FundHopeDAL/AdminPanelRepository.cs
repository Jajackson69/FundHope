using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;

namespace FundHopeDAL
{
    public class AdminPanelRepository : IAdminPanelRepository
    {
        private readonly string _connectionString;
        public AdminPanelRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public int GetTotalCampaigns()
        {
            string query = "SELECT COUNT(*) FROM Campaigns";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    return (int)command.ExecuteScalar();
                }
            }
        }

        public int GetTotalUsers()
        {
            string query = "SELECT COUNT(*) FROM Users";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    return (int)command.ExecuteScalar();
                }
            }
        }
    }
}
