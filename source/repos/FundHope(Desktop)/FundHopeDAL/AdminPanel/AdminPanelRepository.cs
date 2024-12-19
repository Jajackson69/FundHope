using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;

namespace FundHopeDAL.AdminPanel
{
    public class AdminPanelRepository : IAdminPanelRepository
    {
        private readonly string _connectionString;

        public AdminPanelRepository()
        {
            _connectionString = ConnectionStringProvider.GetConnectionString();
        }

        public int GetTotalCampaigns()
        {
            string query = @"
        SELECT COUNT(*) FROM Campaigns
        UNION ALL
        SELECT COUNT(*) FROM DeletedCampaigns";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        int totalCampaigns = 0;
                        if (reader.Read())
                        {
                            totalCampaigns += (int)reader[0]; // Count of active campaigns
                        }
                        if (reader.Read())
                        {
                            totalCampaigns += (int)reader[0]; // Count of deleted campaigns
                        }
                        return totalCampaigns;
                    }
                }
            }
        }


        public int GetTotalUsers()
        {
            string query = @"
        SELECT COUNT(*) FROM Users WHERE RoleId != 1
        UNION ALL
        SELECT COUNT(*) FROM DeletedUsers";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        int totalUsers = 0;
                        if (reader.Read())
                        {
                            totalUsers += (int)reader[0]; // Count of active users
                        }
                        if (reader.Read())
                        {
                            totalUsers += (int)reader[0]; // Count of deleted users
                        }
                        return totalUsers;
                    }
                }
            }
        }



        public int GetTotalActiveCampaigns()
        {
            string query = "SELECT COUNT(*) FROM Campaigns WHERE Status = 'Active'";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    return (int)command.ExecuteScalar();
                }
            }
        }

        public int GetTotalActiveUsers()
        {
            string query = "SELECT COUNT(*) FROM Users WHERE RoleId != 1";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    return (int)command.ExecuteScalar();
                }
            }
        }

        public int GetTotalAmountRaised()
        {
            string query = "SELECT SUM(AmountRaised) FROM Campaigns";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    object result = command.ExecuteScalar();
                    return result == DBNull.Value ? 0 : Convert.ToInt32(result);
                }
            }
        }
        public int GetTotalDonors()
        {
            string query = "SELECT COUNT(DISTINCT UserId) FROM Contributions";

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    object result = command.ExecuteScalar();
                    return result == DBNull.Value ? 0 : Convert.ToInt32(result);
                }
            }
        }


    }
}
