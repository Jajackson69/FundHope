using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using FundHopeDAL.Interface;
using FundHopeShared;
using FundHopeShared.Campaign;

namespace FundHopeDAL
{
    public class CampaignRepository : ICampaignRepository
    {
        private readonly string _connectionString;

        public CampaignRepository()
        {
            _connectionString = ConnectionStringProvider.GetConnectionString();
        }

        public void CreateCampaign(BaseCampaign campaign)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                string query = @"INSERT INTO Campaigns 
                                (Title, Description, CategoryId, Picture, ImageDescription, AmountToRaise, 
                                 UserName, AmountRaised, StartDate, DateLimit)
                                 VALUES 
                                (@Title, @Description, @CategoryId, @Picture, @ImageDescription, @AmountToRaise, 
                                 @UserName, @AmountRaised, @StartDate, @DateLimit)";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Title", campaign.Title);
                    cmd.Parameters.AddWithValue("@Description", campaign.Description);
                    cmd.Parameters.AddWithValue("@CategoryId", campaign.Category);
                    cmd.Parameters.AddWithValue("@Picture", campaign.Picture);
                    cmd.Parameters.AddWithValue("@ImageDescription", campaign.ImageDescription);
                    cmd.Parameters.AddWithValue("@AmountToRaise", campaign.AmountToRaise);
                    cmd.Parameters.AddWithValue("@UserName", campaign.UserName);
                    cmd.Parameters.AddWithValue("@AmountRaised", campaign.AmountRaised);
                    cmd.Parameters.AddWithValue("@StartDate", campaign.StartDate ?? DateTime.Now);
                    cmd.Parameters.AddWithValue("@DateLimit", campaign.DateLimit ?? DateTime.Now.AddMonths(1));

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
                            BaseCampaign campaign = new BaseCampaign();
                            campaign.Id = reader["Id"] as int? ?? 0;
                            campaign.Title = reader["Title"] as string;
                            campaign.Picture = reader["Picture"] as string;
                            campaign.Description = reader["Description"] as string;
                            campaign.ImageDescription = reader["ImageDescription"] as string;
                            campaign.AmountToRaise = reader["AmountToRaise"] as decimal? ?? 0m;
                            campaign.AmountRaised = reader["AmountRaised"] as decimal? ?? 0m;
                            campaign.DateLimit = reader["DateLimit"] as DateTime?;
                            campaign.UserName = reader["UserName"] as string;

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
                string query = @"UPDATE Campaigns 
                                 SET Title = @Title, Picture = @Picture, 
                                     Description = @Description, ImageDescription = @ImageDescription, 
                                     AmountToRaise = @AmountToRaise, AmountRaised = @AmountRaised, 
                                     DateLimit = @DateLimit
                                 WHERE Id = @Id";

                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Id", campaign.Id);
                    cmd.Parameters.AddWithValue("@Title", campaign.Title);
                    cmd.Parameters.AddWithValue("@Picture", campaign.Picture);
                    cmd.Parameters.AddWithValue("@Description", campaign.Description);
                    cmd.Parameters.AddWithValue("@ImageDescription", campaign.ImageDescription);
                    cmd.Parameters.AddWithValue("@AmountToRaise", campaign.AmountToRaise);
                    cmd.Parameters.AddWithValue("@AmountRaised", campaign.AmountRaised);
                    cmd.Parameters.AddWithValue("@StartDate", campaign.StartDate ?? DateTime.Now);
                    cmd.Parameters.AddWithValue("@DateLimit", campaign.DateLimit ?? DateTime.Now.AddMonths(1));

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
            string query = @"SELECT c.Id, c.Title, c.AmountToRaise, c.UserName, c.AmountRaised, c.ProgressPercentage, 
                                    cat.CategoryName AS Category, c.Status, c.StartDate, c.DateLimit 
                             FROM Campaigns c 
                             INNER JOIN Categories cat ON c.CategoryId = cat.CategoryId";

            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand(query, conn);
                var adapter = new SqlDataAdapter(cmd);
                var dataTable = new DataTable();

                conn.Open();
                adapter.Fill(dataTable);
                return dataTable;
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
                            var campaign = new BaseCampaign
                            {
                                Id = (int)reader["Id"],
                                Title = (string)reader["Title"],
                                Picture = (string)reader["Picture"],
                                Category = (CampaignCategory)Enum.ToObject(typeof(CampaignCategory), (int)reader["CategoryId"]),
                                Description = (string)reader["Description"],
                                ImageDescription = (string)reader["ImageDescription"],
                                AmountToRaise = (decimal)reader["AmountToRaise"],
                                AmountRaised = (decimal)reader["AmountRaised"],
                                DateLimit = reader["DateLimit"] as DateTime?,
                                UserName = (string)reader["UserName"],
                            };
                            return campaign;
                        }
                    }
                }
            }
            return null;
        }

        public List<BaseCampaign> GetAllCampaignsForDisplay()
        {
            var campaigns = new List<BaseCampaign>();

            string query = @"SELECT c.Id, c.Title, c.AmountToRaise, c.AmountRaised, c.ProgressPercentage, 
                            cat.CategoryName AS Category, c.Status, c.StartDate, c.DateLimit, c.UserName, c.CategoryId
                     FROM Campaigns c 
                     INNER JOIN Categories cat ON c.CategoryId = cat.CategoryId";

            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand(query, conn);
                conn.Open();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var campaign = new BaseCampaign
                        {
                            Id = (int)reader["Id"],
                            Title = reader["Title"] as string,
                            AmountToRaise = (decimal)reader["AmountToRaise"],
                            AmountRaised = (decimal)reader["AmountRaised"],
                            ProgressPercentage = (decimal)reader["ProgressPercentage"],
                            Category = (CampaignCategory)Enum.ToObject(typeof(CampaignCategory), (int)reader["CategoryId"]),
                            Status = reader["Status"] as string,
                            StartDate = reader["StartDate"] as DateTime?,
                            DateLimit = reader["DateLimit"] as DateTime?,
                            UserName = reader["UserName"] as string
                        };

                        campaigns.Add(campaign);
                    }
                }
            }

            return campaigns;
        }

        public List<BaseCampaign> GetPagedCampaigns(int pageNumber, int pageSize)
        {
            var campaigns = new List<BaseCampaign>();
            var offset = (pageNumber - 1) * pageSize;

            string query = "SELECT c.Id, c.Title, c.AmountToRaise, c.Description, c.UserName, c.AmountRaised, c.ProgressPercentage, " +
                           "cat.CategoryId AS CategoryId, c.Status, c.StartDate, c.DateLimit, c.ApprovalStatus, u.Email, c.Picture " +
                           "FROM Campaigns c " +
                           "INNER JOIN Categories cat ON c.CategoryId = cat.CategoryId " +
                           "INNER JOIN Users u ON c.UserName = u.UserName " +
                           "ORDER BY c.StartDate " +
                           "OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Offset", offset);
                cmd.Parameters.AddWithValue("@PageSize", pageSize);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var campaign = new BaseCampaign
                        {
                            Id = (int)reader["Id"],
                            Title = reader["Title"].ToString(),
                            AmountToRaise = (decimal)reader["AmountToRaise"],
                            Description = reader["Description"].ToString(),
                            UserName = reader["UserName"].ToString(),
                            AmountRaised = (decimal)reader["AmountRaised"],
                            ProgressPercentage = (decimal)reader["ProgressPercentage"],
                            Category = (CampaignCategory)(int)reader["CategoryId"], 
                            Status = reader["Status"].ToString(),
                            StartDate = (DateTime)reader["StartDate"],
                            DateLimit = (DateTime)reader["DateLimit"],
                            Picture = reader["Picture"].ToString() 
                        };
                        campaigns.Add(campaign);
                    }
                }
            }

            return campaigns;
        }

        public int GetCampaignsCount()
        {
            int count = 0;

            string query = "SELECT COUNT(*) FROM Campaigns";

            using (var conn = new SqlConnection(_connectionString))
            {
                var cmd = new SqlCommand(query, conn);
                conn.Open();
                count = (int)cmd.ExecuteScalar();
            }

            return count;
        }

    }
}
