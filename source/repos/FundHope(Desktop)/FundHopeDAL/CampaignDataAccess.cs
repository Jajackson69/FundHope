using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using FundHopeDAL.Interface;
using FundHopeShared;

namespace FundHopeDAL
{
    public class CampaignDataAccess : ICampaignDataAccess
    {
        private readonly string _connectionString;

        public CampaignDataAccess(string connectionString)
        {
            _connectionString = connectionString;
        }

        public void CreateCampaign(BaseCampaign campaign)
        {
            if (campaign == null) throw new ArgumentNullException(nameof(campaign));

            using (var conn = new SqlConnection(_connectionString))
            {
                string query = "INSERT INTO Campaigns (Title, Category, Picture, Description, ImageDescription, AmountToRaise, AmountRaised, DateLimit, UserName) " +
                               "VALUES (@Title, @Category, @Picture, @Description, @ImageDescription, @AmountToRaise, @AmountRaised, @DateLimit, @UserName)";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", campaign.Title);
                    cmd.Parameters.AddWithValue("@Category", campaign.Category.Name);
                    cmd.Parameters.AddWithValue("@Picture", campaign.Picture);
                    cmd.Parameters.AddWithValue("@Description", campaign.Description);
                    cmd.Parameters.AddWithValue("@ImageDescription", campaign.ImageDescription);
                    cmd.Parameters.AddWithValue("@AmountToRaise", campaign.AmountToRaise);
                    cmd.Parameters.AddWithValue("@AmountRaised", campaign.AmountRaised);
                    cmd.Parameters.AddWithValue("@DateLimit", campaign.DateLimit);
                    cmd.Parameters.AddWithValue("@UserName", campaign.UserName);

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

                            switch (reader["Category"].ToString())
                            {
                                case "Animals":
                                    campaign = new AnimalCampaign();
                                    break;
                                case "Health":
                                    campaign = new HealthCampaign();
                                    break;
                                case "Family":
                                    campaign = new FamilyCampaign();
                                    break;
                                case "City":
                                    campaign = new CityCampaign();
                                    break;
                                default:
                                    throw new InvalidOperationException("Unknown category.");
                            }

                            // Common properties
                            campaign.Id = (int)reader["Id"];
                            campaign.Title = (string)reader["Title"];
                            campaign.Picture = reader["Picture"] as string;
                            campaign.Description = (string)reader["Description"];
                            campaign.ImageDescription = reader["ImageDescription"] as string;
                            campaign.AmountToRaise = (decimal)reader["AmountToRaise"];
                            campaign.AmountRaised = (decimal)reader["AmountRaised"];
                            campaign.DateLimit = reader["DateLimit"] as DateTime?;
                            campaign.UserName = (string)reader["UserName"];

                            campaigns.Add(campaign);
                        }
                    }
                }
            }
            return campaigns;
        }

        public void UpdateCampaign(BaseCampaign campaign)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string query = "UPDATE Campaigns SET Title = @Title, Category = @Category, Picture = @Picture, Description = @Description, ImageDescription = @ImageDescription, AmountToRaise = @AmountToRaise, AmountRaised = @AmountRaised, DateLimit = @DateLimit WHERE Id = @Id";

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
                    cmd.Parameters.AddWithValue("@DateLimit", campaign.DateLimit);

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

                            switch (reader["Category"].ToString())
                            {
                                case "Animals":
                                    campaign = new AnimalCampaign();
                                    break;
                                case "Health":
                                    campaign = new HealthCampaign();
                                    break;
                                case "Family":
                                    campaign = new FamilyCampaign();
                                    break;
                                case "City":
                                    campaign = new CityCampaign();
                                    break;
                            }

                            
                            campaign.Id = (int)reader["Id"];
                            campaign.Title = (string)reader["Title"];
                            campaign.Picture = (string)reader["Picture"];
                            campaign.Description = (string)reader["Description"];
                            campaign.ImageDescription = (string)reader["ImageDescription"];
                            campaign.AmountToRaise = (decimal)reader["AmountToRaise"];
                            campaign.AmountRaised = (decimal)reader["AmountRaised"];
                            campaign.DateLimit = reader["DateLimit"] as DateTime?;
                            campaign.UserName = (string)reader["UserName"];

                            return campaign;
                        }
                    }
                }
            }
            return null;
        }
    }
}
