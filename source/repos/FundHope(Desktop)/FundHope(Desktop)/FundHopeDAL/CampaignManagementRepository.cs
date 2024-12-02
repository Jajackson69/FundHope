using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using FundHopeDAL.Interface;
using FundHopeShared;
using FundHopeShared.Campaign;

namespace FundHopeDAL
{
    public class CampaignManagementRepository : ICampaignManagementRepository
    {
        private string _connectionString = "Server=mssqlstud.fhict.local;Database=dbi526275_fhpj;User ID=dbi526275_fhpj;Password=69100GANG";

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
    }
}