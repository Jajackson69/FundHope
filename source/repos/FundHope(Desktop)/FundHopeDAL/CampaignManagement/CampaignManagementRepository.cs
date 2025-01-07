using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using FundHopeShared;
using FundHopeShared.Campaign;

namespace FundHopeDAL.CampaignManagement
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
                try
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dataTable = new DataTable();

                    conn.Open();
                    adapter.Fill(dataTable);
                    return dataTable;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred while fetching all campaigns.");
                    Console.WriteLine("Error Message: " + ex.Message);
                    Console.WriteLine("Stack Trace: " + ex.StackTrace);
                    throw new Exception("An error occurred while fetching all campaigns.", ex);
                }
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
                try
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dataTable = new DataTable();

                    conn.Open();
                    adapter.Fill(dataTable);
                    return dataTable;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred while fetching all deleted campaigns.");
                    Console.WriteLine("Error Message: " + ex.Message);
                    Console.WriteLine("Stack Trace: " + ex.StackTrace);
                    throw new Exception("An error occurred while fetching all deleted campaigns.", ex);
                }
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
                try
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
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred while deleting the specific campaign.");
                    Console.WriteLine("Error Message: " + ex.Message);
                    Console.WriteLine("Stack Trace: " + ex.StackTrace);
                    throw new Exception("An error occurred while deleting the specific campaign.", ex);
                }
            }
        }

        public void ApproveCampaign(int campaignId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                try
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
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred while approving the campaign.");
                    Console.WriteLine("Error Message: " + ex.Message);
                    Console.WriteLine("Stack Trace: " + ex.StackTrace);
                    throw new Exception("An error occurred while approving the campaign.", ex);
                }
            }
        }

        public void SetActiveStatus(int campaignId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                try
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
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred while setting the campaign to active.");
                    Console.WriteLine("Error Message: " + ex.Message);
                    Console.WriteLine("Stack Trace: " + ex.StackTrace);
                    throw new Exception("An error occurred while setting the campaign to active.", ex);
                }
            }
        }

        public void SetInactiveStatus(int campaignId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                try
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
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred while setting the campaign to inactive.");
                    Console.WriteLine("Error Message: " + ex.Message);
                    Console.WriteLine("Stack Trace: " + ex.StackTrace);
                    throw new Exception("An error occurred while setting the campaign to inactive.", ex);
                }
            }
        }

        public void DisapproveCampaign(int campaignId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                try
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
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred while disapproving the campaign.");
                    Console.WriteLine("Error Message: " + ex.Message);
                    Console.WriteLine("Stack Trace: " + ex.StackTrace);
                    throw new Exception("An error occurred while disapproving the campaign.", ex);
                }
            }
        }

        public void SetDeletedCampaignActiveStatus(int campaignId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                try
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
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred while setting the deleted campaign to active.");
                    Console.WriteLine("Error Message: " + ex.Message);
                    Console.WriteLine("Stack Trace: " + ex.StackTrace);
                    throw new Exception("An error occurred while setting the deleted campaign to active.", ex);
                }
            }
        }

        public void SetDeletedCampaignInactiveStatus(int campaignId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                try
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
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred while setting the deleted campaign to inactive.");
                    Console.WriteLine("Error Message: " + ex.Message);
                    Console.WriteLine("Stack Trace: " + ex.StackTrace);
                    throw new Exception("An error occurred while setting the deleted campaign to inactive.", ex);
                }
            }
        }

        public void DisapproveDeletedCampaign(int campaignId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                try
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
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred while disapproving the deleted campaign.");
                    Console.WriteLine("Error Message: " + ex.Message);
                    Console.WriteLine("Stack Trace: " + ex.StackTrace);
                    throw new Exception("An error occurred while disapproving the deleted campaign.", ex);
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
                try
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
                catch (Exception ex)
                {
                    Console.WriteLine("An error occurred while filtering campaigns.");
                    Console.WriteLine("Error Message: " + ex.Message);
                    Console.WriteLine("Stack Trace: " + ex.StackTrace);
                    throw new Exception("An error occurred while filtering campaigns.", ex);
                }
            }
        }
        public DataTable GetPaymentsByCampaignAndDateRange(int campaignId, DateTime startDate, DateTime endDate)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string query = @"
            SELECT 
                con.ContributionId,
                con.Amount,
                con.ContributionDate,
                c.Title,
                c.AmountToRaise,
                c.AmountRaised
            FROM Contributions con
            JOIN Campaigns c ON c.Id = con.CampaignId
            WHERE c.Id = @CampaignId
              AND con.ContributionDate BETWEEN @StartDate AND @EndDate";

                try
                {
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@CampaignId", campaignId);
                        command.Parameters.AddWithValue("@StartDate", startDate);
                        command.Parameters.AddWithValue("@EndDate", endDate);

                        connection.Open();
                        using (var adapter = new SqlDataAdapter(command))
                        {
                            DataTable result = new DataTable();
                            adapter.Fill(result);
                            return result;
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("An error occurred while executing the SQL query.");
                    Console.WriteLine("Error Message: " + ex.Message);
                    Console.WriteLine("Stack Trace: " + ex.StackTrace);
                    throw new Exception("An error occurred while fetching payments for the specified campaign and date range.", ex);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An unexpected error occurred.");
                    Console.WriteLine("Error Message: " + ex.Message);
                    Console.WriteLine("Stack Trace: " + ex.StackTrace);
                    throw new Exception("An unexpected error occurred while fetching payments.", ex);
                }
            }
        }

    }
}


