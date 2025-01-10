using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using FundHopeDAL.Interface;
using FundHopeShared;
using FundHopeShared.Campaign;
using Stripe.Terminal;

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
            try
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
            catch (SqlException ex)
            {
                Console.WriteLine($"Error in CreateCampaign: {ex.Message}");
                throw new Exception("An error occurred while creating the campaign.", ex);
            }
        }

        public List<BaseCampaign> GetUserCampaigns(string username)
        {
            try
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
                                campaign.Category = (CampaignCategory)(int)reader["CategoryId"];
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
            catch (SqlException ex)
            {
                Console.WriteLine($"Error in GetUserCampaigns: {ex.Message}");
                throw new Exception("An error occurred while retrieving user campaigns.", ex);
            }
        }

        public void UpdateCampaign(BaseCampaign campaign)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    string query = @"UPDATE Campaigns 
                     SET Title = @Title, Picture = @Picture, 
                         Description = @Description, ImageDescription = @ImageDescription, 
                         AmountToRaise = @AmountToRaise, AmountRaised = @AmountRaised, 
                         DateLimit = @DateLimit, CategoryId = @CategoryId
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
                        cmd.Parameters.AddWithValue("@CategoryId", campaign.Category);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Error in UpdateCampaign: {ex.Message}");
                throw new Exception("An error occurred while updating the campaign.", ex);
            }
        }


        public void DeleteCampaign(int id)
        {
            try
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
            catch (SqlException ex)
            {
                Console.WriteLine($"Error in DeleteCampaign: {ex.Message}");
                throw new Exception("An error occurred while deleting the campaign.", ex);
            }
        }

        public BaseCampaign GetCampaignById(int id)
        {
            try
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
                                    ProgressPercentage = (decimal)reader["ProgressPercentage"],
                                    DateLimit = reader["DateLimit"] as DateTime?,
                                    UserName = (string)reader["UserName"],
                                };
                                return campaign;
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error occurred while fetching the campaign by Id: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return null; 
        }

        public List<BaseCampaign> GetAllCampaignsForDisplay()
        {
            var campaigns = new List<BaseCampaign>();

            string query = @"SELECT c.Id, c.Title, c.AmountToRaise, c.AmountRaised, c.ProgressPercentage, 
            cat.CategoryName AS Category, c.Status, c.StartDate, c.DateLimit, c.UserName, c.CategoryId
     FROM Campaigns c 
     INNER JOIN Categories cat ON c.CategoryId = cat.CategoryId
     WHERE c.ApprovalStatus = 'Approved' AND c.Status = 'Active'";


            try
            {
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
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error occurred while fetching campaigns for display: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return campaigns;
        }
        public List<BaseCampaign> GetPagedCampaigns(int pageNumber, int pageSize)
        {
            var campaigns = new List<BaseCampaign>();
            var offset = (pageNumber - 1) * pageSize;

            string query = @"SELECT c.Id, c.Title, c.AmountToRaise, c.Description, c.UserName, c.AmountRaised, c.ProgressPercentage, 
                   cat.CategoryId AS CategoryId, c.Status, c.StartDate, c.DateLimit, c.ApprovalStatus, u.Email, c.Picture 
                   FROM Campaigns c 
                   INNER JOIN Categories cat ON c.CategoryId = cat.CategoryId 
                   INNER JOIN Users u ON c.UserName = u.UserName 
                   WHERE c.ApprovalStatus = 'Approved' AND c.Status = 'Active'
                   ORDER BY c.StartDate 
                   OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY";

            try
            {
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
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error occurred while fetching paged campaigns: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return campaigns;
        }


        public int GetCampaignsCount()
        {
            int count = 0;
            string query = "SELECT COUNT(*) FROM Campaigns";

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    var cmd = new SqlCommand(query, conn);
                    conn.Open();
                    count = (int)cmd.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error occurred while fetching campaigns count: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return count;
        }

        public void AddLike(int userId, int campaignId, int categoryId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // check if user exists
                    if (!EntityExists(connection, "Users", "UserID", userId))
                    {
                        throw new Exception("User not found.");
                    }

                    // check if category exists
                    if (!EntityExists(connection, "Categories", "CategoryId", categoryId))
                    {
                        throw new Exception("Category not found.");
                    }

                    // check if campaign exists
                    if (!EntityExists(connection, "Campaigns", "Id", campaignId))
                    {
                        throw new Exception("Campaign not found.");
                    }

                    // insert like into Likes table
                    string insertQuery = @"
            INSERT INTO Likes (UserID, CampaignID, CategoryID, LikedAt)
            VALUES (@UserID, @CampaignID, @CategoryID, GETDATE());";

                    using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@UserID", userId);
                        insertCommand.Parameters.AddWithValue("@CampaignID", campaignId);
                        insertCommand.Parameters.AddWithValue("@CategoryID", categoryId);

                        insertCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error occurred while adding like: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        public void RemoveLike(int userId, int campaignId, int categoryId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // Check if the like exists before attempting to remove it
                    string checkQuery = @"
    SELECT COUNT(1)
    FROM Likes
    WHERE UserID = @UserID AND CampaignID = @CampaignID AND CategoryID = @CategoryID;";

                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@UserID", userId);
                        checkCommand.Parameters.AddWithValue("@CampaignID", campaignId);
                        checkCommand.Parameters.AddWithValue("@CategoryID", categoryId);

                        int likeCount = (int)checkCommand.ExecuteScalar();
                        if (likeCount == 0)
                        {
                            throw new Exception("Like not found.");
                        }
                    }

                    // Delete the like from the Likes table
                    string deleteQuery = @"
    DELETE FROM Likes
    WHERE UserID = @UserID AND CampaignID = @CampaignID AND CategoryID = @CategoryID;";

                    using (SqlCommand deleteCommand = new SqlCommand(deleteQuery, connection))
                    {
                        deleteCommand.Parameters.AddWithValue("@UserID", userId);
                        deleteCommand.Parameters.AddWithValue("@CampaignID", campaignId);
                        deleteCommand.Parameters.AddWithValue("@CategoryID", categoryId);

                        deleteCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error occurred while removing like: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }



        // helper method to check if entity exists
        private bool EntityExists(SqlConnection connection, string tableName, string columnName, int id)
        {
            string query = $"SELECT COUNT(1) FROM {tableName} WHERE {columnName} = @Id";

            try
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    return (int)command.ExecuteScalar() > 0;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error occurred while checking entity existence: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return false;
            }
        }

        public bool HasUserLiked(int userId, int campaignId, int categoryId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // check if like already exists
                    string query = @"
                SELECT COUNT(1)
                FROM Likes 
                WHERE UserID = @UserID AND CampaignID = @CampaignID AND CategoryID = @CategoryID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userId);
                        command.Parameters.AddWithValue("@CampaignID", campaignId);
                        command.Parameters.AddWithValue("@CategoryID", categoryId);

                        // return true if like exists
                        return (int)command.ExecuteScalar() > 0;
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error occurred while checking if user liked campaign: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return false;
            }
        }

        public List<int> GetLikedCampaignsForUser(int userId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    string query = @"
                SELECT CampaignID
                FROM Likes
                WHERE UserID = @UserID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            List<int> likedCampaigns = new List<int>();
                            while (reader.Read())
                            {
                                likedCampaigns.Add(reader.GetInt32(0)); // Assuming CampaignID is the first column
                            }
                            return likedCampaigns;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error occurred while retrieving liked campaigns: {ex.Message}");
                return new List<int>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return new List<int>();
            }
        }

        // get user's score for specific category
        public int GetUserCategoryScore(int userId, int category)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    string query = @"
                SELECT ISNULL(Score, 0)
                FROM UserCategoryScores
                WHERE UserId = @UserId AND Category = @Category;";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@UserId", userId);
                    command.Parameters.AddWithValue("@Category", category);

                    connection.Open();
                    object result = command.ExecuteScalar();

                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error occurred while retrieving user category score: {ex.Message}");
                return 0; 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return 0; 
            }
        }

        // update user's score for category
        public void UpdateUserCategoryScore(int userId, int categoryId, int score)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    // check if record exists
                    string checkQuery = @"
            SELECT COUNT(*) FROM UserCategoryScore 
            WHERE UserID = @UserID AND CategoryID = @CategoryID";

                    SqlCommand checkCommand = new SqlCommand(checkQuery, connection);
                    checkCommand.Parameters.AddWithValue("@UserID", userId);
                    checkCommand.Parameters.AddWithValue("@CategoryID", categoryId);

                    int count = (int)checkCommand.ExecuteScalar();

                    if (count > 0)  // update if record exists
                    {
                        string updateQuery = @"
                UPDATE UserCategoryScore 
                SET Score = @Score 
                WHERE UserID = @UserID AND CategoryID = @CategoryID";

                        SqlCommand updateCommand = new SqlCommand(updateQuery, connection);
                        updateCommand.Parameters.AddWithValue("@UserID", userId);
                        updateCommand.Parameters.AddWithValue("@CategoryID", categoryId);
                        updateCommand.Parameters.AddWithValue("@Score", score);

                        updateCommand.ExecuteNonQuery();
                    }
                    else  // insert if no record exists
                    {
                        string insertQuery = @"
                INSERT INTO UserCategoryScore (UserID, CategoryID, Score)
                VALUES (@UserID, @CategoryID, @Score)";

                        SqlCommand insertCommand = new SqlCommand(insertQuery, connection);
                        insertCommand.Parameters.AddWithValue("@UserID", userId);
                        insertCommand.Parameters.AddWithValue("@CategoryID", categoryId);
                        insertCommand.Parameters.AddWithValue("@Score", score);

                        insertCommand.ExecuteNonQuery();
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error occurred while updating category score: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
        }

        public List<BaseCampaign> GetTopLikedCampaigns(int pageNumber, int pageSize)
        {
            var campaigns = new List<BaseCampaign>();
            var offset = (pageNumber - 1) * pageSize;

            string query = @"
    SELECT C.Id, C.Title, C.CategoryId, C.Picture, C.Description, 
           C.AmountToRaise, C.AmountRaised, COUNT(L.CampaignID) AS LikeCount
    FROM Campaigns C
    LEFT JOIN Likes L ON C.Id = L.CampaignID
    WHERE c.ApprovalStatus = 'Approved' AND c.Status = 'Active'
    GROUP BY C.Id, C.Title, C.CategoryId, C.Picture, C.Description, 
             C.AmountToRaise, C.AmountRaised
    ORDER BY LikeCount DESC
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

            try
            {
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
                                Id = Convert.ToInt32(reader["Id"]),
                                Title = reader["Title"].ToString(),
                                Category = (CampaignCategory)(int)reader["CategoryId"],
                                Picture = reader["Picture"].ToString(),
                                Description = reader["Description"].ToString(),
                                AmountToRaise = Convert.ToDecimal(reader["AmountToRaise"]),
                                AmountRaised = Convert.ToDecimal(reader["AmountRaised"]),
                                TotalLikes = Convert.ToInt32(reader["LikeCount"])
                            };
                            campaigns.Add(campaign);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error occurred while retrieving top liked campaigns: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return campaigns;
        }


        public List<BaseCampaign> GetTrendingCampaigns(int hours, int pageNumber, int pageSize)
        {
            var campaigns = new List<BaseCampaign>();
            var offset = (pageNumber - 1) * pageSize;

            string query = @"
    SELECT C.Id, C.Title, C.Picture, C.CategoryId, COUNT(L.CampaignID) AS RecentLikes
    FROM Campaigns C
    JOIN Likes L ON C.Id = L.CampaignID
    WHERE C.ApprovalStatus = 'Approved' AND C.Status = 'Active' AND L.LikedAt >= DATEADD(HOUR, @HoursAgo, GETDATE())
    GROUP BY C.Id, C.Title, C.Picture, C.CategoryId
    ORDER BY RecentLikes DESC
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@HoursAgo", -hours); // Use negative to adjust for hours in the past
                    cmd.Parameters.AddWithValue("@Offset", offset);
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var campaign = new BaseCampaign
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Title = reader["Title"].ToString(),
                                Picture = reader["Picture"].ToString(),
                                RecentLikes = Convert.ToInt32(reader["RecentLikes"]),
                                Description = $"{reader["RecentLikes"]} likes in the last {hours} hours.",
                                Category = (CampaignCategory)(int)reader["CategoryId"]
                            };
                            campaigns.Add(campaign);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error occurred while retrieving trending campaigns: {ex.Message}");
                return new List<BaseCampaign>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return new List<BaseCampaign>();
            }

            return campaigns;
        }

        public int GetTotalLikesForCampaign(int campaignId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    string query = "SELECT COUNT(*) FROM Likes WHERE CampaignID = @CampaignID";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@CampaignID", campaignId);

                    connection.Open();
                    return (int)command.ExecuteScalar();
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error occurred while retrieving total likes for campaign {campaignId}: {ex.Message}");
                return 0; 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while retrieving total likes for campaign {campaignId}: {ex.Message}");
                return 0; 
            }
        }

        public Dictionary<int, List<int>> GetLikesForAllUsers()
        {
            var likesDictionary = new Dictionary<int, List<int>>();

            try
            {
                string query = "SELECT UserID, CampaignID FROM Likes ORDER BY UserID;";

                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int userId = reader.GetInt32(0);
                                int campaignId = reader.GetInt32(1);

                                // add CampaignID to the respective UserID list
                                if (!likesDictionary.ContainsKey(userId))
                                {
                                    likesDictionary[userId] = new List<int>();
                                }
                                likesDictionary[userId].Add(campaignId);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error occurred while retrieving likes for all users: {ex.Message}");
                return new Dictionary<int, List<int>>(); 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while retrieving likes for all users: {ex.Message}");
                return new Dictionary<int, List<int>>(); 
            }

            return likesDictionary;
        }

        public List<BaseCampaign> GetCampaignsByIds(List<int> campaignIds)
        {
            var campaigns = new List<BaseCampaign>();

            try
            {
                foreach (var id in campaignIds)
                {
                    var campaign = GetCampaignById(id);
                    if (campaign != null)
                    {
                        campaigns.Add(campaign);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while retrieving campaigns: {ex.Message}");
            }

            return campaigns;
        }

        public List<Contribution> GetTopDonationsByCampaignId(int campaignId, int count)
        {
            var topDonations = new List<Contribution>();

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    string query = "SELECT TOP (@Count) * FROM Contributions WHERE CampaignId = @CampaignId ORDER BY Amount DESC";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(new SqlParameter("@CampaignId", campaignId));
                        command.Parameters.Add(new SqlParameter("@Count", count));

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var contribution = new Contribution
                                {
                                    CampaignId = reader.GetInt32(reader.GetOrdinal("CampaignId")),
                                    UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                                    Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                                    ContributionDate = reader.GetDateTime(reader.GetOrdinal("ContributionDate"))
                                };
                                topDonations.Add(contribution);
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"SQL Error occurred while retrieving top donations: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while retrieving top donations: {ex.Message}");
            }

            return topDonations;
        }

    }
}