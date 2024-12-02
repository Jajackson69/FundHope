using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using FundHopeDAL.Interface;
using FundHopeShared;
using FundHopeShared.Campaign;
//SOLID Principles need to be applied.
//S stands for Single Responsability (should only have one job to do) a cook should only cook, not cook and clean
//O stands for Open Closed Responsability (should be open for extension) but closed for modification for exemple using abstract class BaseUser, and having sub classes such as admin and user
//L stands for  Liskov Substitute (derived classes should work with their base) for exemple a bird can fly, so an eagle can too, but a penguin can't. This breaks Liskov substitute
//I stands for Interface Segregation (interfaces should be used only on classes that need to) instead of using IEmployee with methods for every employee,divide them for each task and use ICooker and ICleaner
//D stands for Dependency Inversion (high level modules should not depend on low level ones) for exemple using abstract classes or interfaces to allow more flexibility. IPaymentService for paypalservice and stripeservice

namespace FundHopeDAL
{
    public class CampaignRepository : ICampaignRepository
    {
        private string _connectionString = "Server=mssqlstud.fhict.local;Database=dbi526275_fhpj;User ID=dbi526275_fhpj;Password=69100GANG";

        public void CreateCampaign(BaseCampaign campaign)
        {
           
            using (var conn = new SqlConnection(_connectionString))
            {
                string query = "INSERT INTO Campaigns (Title, CategoryId, Picture, Description, ImageDescription, AmountToRaise, AmountRaised, StartDate, DateLimit, UserName, Status) " +
                               "VALUES (@Title, @CategoryId, @Picture, @Description, @ImageDescription, @AmountToRaise, @AmountRaised, @StartDate, @DateLimit, @UserName, @Status)";

                using (var cmd = new SqlCommand(query, conn))
                {
                    
                    var startDate = campaign.StartDate ?? DateTime.Today;

                    cmd.Parameters.AddWithValue("@Title", campaign.Title);
                    cmd.Parameters.AddWithValue("@CategoryId", campaign.Category);
                    cmd.Parameters.AddWithValue("@Picture", campaign.Picture);
                    cmd.Parameters.AddWithValue("@Description", campaign.Description);
                    cmd.Parameters.AddWithValue("@ImageDescription", campaign.ImageDescription);
                    cmd.Parameters.AddWithValue("@AmountToRaise", campaign.AmountToRaise);
                    cmd.Parameters.AddWithValue("@AmountRaised", campaign.AmountRaised);
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@DateLimit", campaign.DateLimit);
                    cmd.Parameters.AddWithValue("@UserName", campaign.UserName);
                    // Set @Status to "active"
                    cmd.Parameters.AddWithValue("@Status", "active");

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        

        public List<BaseCampaign> GetUserCampaigns(string username)
        {
            var campaigns = new List<BaseCampaign>();

            using (var conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Campaigns WHERE UserName = @UserName";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@UserName", username);
                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            BaseCampaign campaign = null;
                            
                            campaign.Id = (int)reader["Id"];
                            campaign.Title = (string)reader["Title"];
                            campaign.Category.CategoryId = (int)reader["Category"];
                            campaign.Picture = reader["Picture"] as string;
                            campaign.Description = (string)reader["Description"];
                            campaign.ImageDescription = reader["ImageDescription"] as string;
                            campaign.AmountToRaise = (decimal)reader["AmountToRaise"];
                            campaign.AmountRaised = (decimal)reader["AmountRaised"];
                            campaign.StartDate = reader["StartDate"] as DateTime?;
                            campaign.DateLimit = reader["DateLimit"] as DateTime?;
                            campaign.UserName = (string)reader["UserName"];
                            campaign.Status = (string)reader["status"];

                            campaigns.Add(campaign);
                        }
                    }
                }
            }
            return campaigns;
        }

        public List<Category> GetCategories()
        {
            var categories = new List<Category>();

            using (var conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT CategoryId, CategoryName FROM Categories";

                using (var cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Category category = new Category();
                            category.CategoryId = (int)reader["CategoryId"];
                            category.CategoryName = (string)reader["CategoryName"];

                            categories.Add(category);
                        }
                    }
                }
            }

            return categories;
        }

        public void UpdateCampaign(BaseCampaign campaign)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string query = "UPDATE Campaigns SET Title = @Title, Category = @Category, Picture = @Picture, Description = @Description, ImageDescription = @ImageDescription, AmountToRaise = @AmountToRaise, AmountRaised = @AmountRaised, DateLimit = @DateLimit, Status = @Status WHERE Id = @Id";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", campaign.Id);
                    cmd.Parameters.AddWithValue("@Title", campaign.Title);
                    cmd.Parameters.AddWithValue("@Category", campaign.Category);
                    cmd.Parameters.AddWithValue("@Picture", campaign.Picture);
                    cmd.Parameters.AddWithValue("@Description", campaign.Description);
                    cmd.Parameters.AddWithValue("@ImageDescription", campaign.ImageDescription);
                    cmd.Parameters.AddWithValue("@AmountToRaise", campaign.AmountToRaise);
                    cmd.Parameters.AddWithValue("@AmountRaised", campaign.AmountRaised);
                    cmd.Parameters.AddWithValue("@StartDate", campaign.StartDate);
                    cmd.Parameters.AddWithValue("@DateLimit", campaign.DateLimit);
                    cmd.Parameters.AddWithValue("@Status", campaign.Status);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteCampaign(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string query = "DELETE FROM Campaigns WHERE Id = @Id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public DataTable GetAllCampaigns()
        {
            string query = "SELECT c.Id, c.Title, c.AmountToRaise, c.UserName, c.AmountRaised, c.ProgressPercentage, cat.CategoryName AS Category, c.Status, c.StartDate, c.DateLimit FROM Campaigns c " +
                            "INNER JOIN Categories cat ON c.CategoryId = cat.CategoryId";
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

        public BaseCampaign GetCampaignById(int id)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string query = "SELECT * FROM Campaigns WHERE Id = @Id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            BaseCampaign campaign = null;
                            campaign.Id = (int)reader["Id"];
                            campaign.Title = (string)reader["Title"];
                            campaign.Category.CategoryId = (int)reader["Category"];
                            campaign.Picture = (string)reader["Picture"];
                            campaign.Description = (string)reader["Description"];
                            campaign.ImageDescription = (string)reader["ImageDescription"];
                            campaign.AmountToRaise = (decimal)reader["AmountToRaise"];
                            campaign.AmountRaised = (decimal)reader["AmountRaised"];
                            campaign.StartDate = reader["StartDate"] as DateTime?;
                            campaign.DateLimit = reader["DateLimit"] as DateTime?;
                            campaign.UserName = (string)reader["UserName"];
                            campaign.Status = (string)reader["Status"];

                            return campaign;
                        }
                    }
                }
            }
            return null;
        }
    }
}
