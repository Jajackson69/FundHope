using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using FundHopeDAL.Interface;
using FundHopeShared;
using FundHopeShared.Campaign;

namespace FundHopeDAL
{
    public class CampaignManagementRepository : ICampaignManagementRepository
    {
        private readonly string _connectionString;

        public CampaignManagementRepository()
        {
            _connectionString = ConnectionStringProvider.GetConnectionString();
        }
        public DataTable GetAllCampaigns()
        {
            string query = "SELECT c.Id, c.Title, c.AmountToRaise, c.Description, c.UserName, c.AmountRaised, c.ProgressPercentage, cat.CategoryName AS Category, c.Status, c.StartDate, c.DateLimit, c.ApprovalStatus, u.Email " +
               "FROM Campaigns c " +
               "INNER JOIN Categories cat ON c.CategoryId = cat.CategoryId " +
               "INNER JOIN Users u ON c.UserName = u.UserName";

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

        public DataTable GetAllDeletedCampaigns()
        {
            string query = "SELECT dc.DeletedCampaignId, dc.CampaignId, dc.Title, dc.AmountToRaise, dc.Description, dc.UserName, dc.AmountRaised, dc.ProgressPercentage, cat.CategoryName AS Category, dc.Status, dc.ApprovalStatus, dc.StartDate, dc.DateLimit, dc.DeletedReason, dc.DeletedDate, u.Email " +
                "FROM DeletedCampaigns dc" +
                " INNER JOIN Categories cat ON dc.CategoryId = cat.CategoryId" +
                " INNER JOIN Users u ON dc.UserName = u.UserName";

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

        public void DeleteSpecificCampaign(int CampaignId, string DeletedReason)
        {
            string insertQuery = @"
        INSERT INTO DeletedCampaigns (CampaignId, Title, Picture, Description, ImageDescription, AmountToRaise, UserName, AmountRaised, ProgressPercentage, CategoryId, Status, StartDate, DateLimit, DeletedReason, DeletedDate, ApprovalStatus)
        SELECT Id, Title, Picture, Description, ImageDescription, AmountToRaise, UserName, AmountRaised, ProgressPercentage, CategoryId, Status, StartDate, DateLimit, @DeletedReason, GETDATE(), ApprovalStatus
        FROM Campaigns
        WHERE Id = @CampaignId";
            string deletedQuery = "DELETE FROM Campaigns WHERE Id = @CampaignId";

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // Insert campaign data into DeletedCampaign
                        using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn, transaction))
                        {
                            insertCmd.Parameters.AddWithValue("@CampaignId", CampaignId);
                            insertCmd.Parameters.AddWithValue("@DeletedReason", DeletedReason);
                            insertCmd.ExecuteNonQuery();
                        }

                        // Delete the campaign from the Campaigns table
                        using (SqlCommand deleteCmd = new SqlCommand(deletedQuery, conn, transaction))
                        {
                            deleteCmd.Parameters.AddWithValue("@CampaignId", CampaignId);
                            deleteCmd.ExecuteNonQuery();
                        }

                        
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                       
                        transaction.Rollback();
                        Console.WriteLine("An error occurred while transferring campaign data.");
                        Console.WriteLine("Error Message: " + ex.Message);
                        Console.WriteLine("Stack Trace: " + ex.StackTrace);
                        throw new Exception("An error occurred while moving the campaign to DeletedCampaign.", ex);
                    }
                }
            }
        }


        public List<CampaignContribution> GetContributions()
        {
            List<CampaignContribution> contributions = new List<CampaignContribution>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT Id AS CampaignId, AmountRaised, AmountToRaise FROM Campaigns";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                contributions.Add(new CampaignContribution
                                {
                                    CampaignId = reader.GetInt32(0),
                                    AmountRaised = reader.GetDecimal(1),
                                    AmountToRaise = reader.GetDecimal(2)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return contributions;
        }


        public void ApproveCampaign(int campaignId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string query = "UPDATE Campaigns SET ApprovalStatus = @ApprovalStatus WHERE Id = @Id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ApprovalStatus", "Approved");
                    cmd.Parameters.AddWithValue("@Id", campaignId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void SetActiveStatus(int campaignId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string query = "UPDATE Campaigns SET Status = @Status WHERE Id = @Id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", "Active");
                    cmd.Parameters.AddWithValue("@Id", campaignId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void SetInactiveStatus(int campaignId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string query = "UPDATE Campaigns SET Status = @Status WHERE Id = @Id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", "Inactive");
                    cmd.Parameters.AddWithValue("@Id", campaignId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void DisapproveCampaign(int campaignId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string query = "UPDATE Campaigns SET ApprovalStatus = @ApprovalStatus WHERE Id = @Id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ApprovalStatus", "Disapproved");
                    cmd.Parameters.AddWithValue("@Id", campaignId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void SetDeletedCampaignActiveStatus(int campaignId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string query = "UPDATE DeletedCampaigns SET Status = @Status WHERE Id = @CampaignId";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", "Active");
                    cmd.Parameters.AddWithValue("@CampaignId", campaignId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void SetDeletedCampaignInactiveStatus(int campaignId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string query = "UPDATE DeletedCampaigns SET Status = @Status WHERE Id = @CampaignId";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", "Inactive");
                    cmd.Parameters.AddWithValue("@CampaignId", campaignId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public void DisapproveDeletedCampaign(int campaignId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string query = "UPDATE DeletedCampaigns SET ApprovalStatus = @ApprovalStatus WHERE Id = @CampaignId";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ApprovalStatus", "Disapproved");
                    cmd.Parameters.AddWithValue("@CampaignId", campaignId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public DataTable GetFilteredCampaigns(string category = null, string status = null, decimal? minAmount = null, decimal? maxAmount = null, decimal? minRaisedAmount = null, decimal? maxRaisedAmount = null)
        {
            var query = new StringBuilder("SELECT c.Id, c.Title, c.AmountToRaise, c.Description, c.UserName, c.AmountRaised, c.ProgressPercentage, cat.CategoryName AS Category, c.Status, c.StartDate, c.DateLimit, c.ApprovalStatus, u.Email " +
                                         "FROM Campaigns c INNER JOIN Categories cat ON c.CategoryId = cat.CategoryId INNER JOIN Users u ON c.UserName = u.UserName WHERE 1=1");

            if (!string.IsNullOrEmpty(category))
                query.Append(" AND cat.CategoryName = @Category");

            if (!string.IsNullOrEmpty(status))
                query.Append(" AND c.Status = @Status");

            if (minAmount.HasValue)
                query.Append(" AND c.AmountToRaise >= @MinAmount");

            if (maxAmount.HasValue)
                query.Append(" AND c.AmountToRaise <= @MaxAmount");

            if (minRaisedAmount.HasValue)
                query.Append(" AND c.AmountRaised >= @MinRaisedAmount");

            if (maxRaisedAmount.HasValue)
                query.Append(" AND c.AmountRaised <= @MaxRaisedAmount");

            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand(query.ToString(), conn);

                if (!string.IsNullOrEmpty(category))
                    cmd.Parameters.AddWithValue("@Category", category);

                if (!string.IsNullOrEmpty(status))
                    cmd.Parameters.AddWithValue("@Status", status);

                if (minAmount.HasValue)
                    cmd.Parameters.AddWithValue("@MinAmount", minAmount.Value);

                if (maxAmount.HasValue)
                    cmd.Parameters.AddWithValue("@MaxAmount", maxAmount.Value);

                if (minRaisedAmount.HasValue)
                    cmd.Parameters.AddWithValue("@MinRaisedAmount", minRaisedAmount.Value);

                if (maxRaisedAmount.HasValue)
                    cmd.Parameters.AddWithValue("@MaxRaisedAmount", maxRaisedAmount.Value);

                var adapter = new SqlDataAdapter(cmd);
                var dataTable = new DataTable();
                conn.Open();
                adapter.Fill(dataTable);
                return dataTable;
            }
        }
    }
}