using FundHopeDAL;
using FundHopeDAL.Interface;
using FundHopeShared.Campaign;
using System.Collections.Generic;
using System.Linq;

namespace FundHopeBLL.Campaign
{
    public class CampaignService : ICampaignService
    {
        private readonly ICampaignRepository _campaignDataAccess;

        public CampaignService(ICampaignRepository campaignDataAccess)
        {
            _campaignDataAccess = campaignDataAccess;
        }

        public void CreateCampaign(BaseCampaign campaign)
        {
            _campaignDataAccess.CreateCampaign(campaign);
        }

        public List<BaseCampaign> GetUserCampaigns(string username)
        {
            return _campaignDataAccess.GetUserCampaigns(username);
        }

        public void UpdateCampaign(BaseCampaign campaign)
        {
            _campaignDataAccess.UpdateCampaign(campaign);
        }

        public void DeleteCampaign(int id)
        {
            _campaignDataAccess.DeleteCampaign(id);
        }

        public BaseCampaign GetCampaignById(int id)
        {
            var campaign = _campaignDataAccess.GetCampaignById(id);

            return campaign;
        }

        public List<BaseCampaign> GetAllCampaignsForDisplay()
        {
            return _campaignDataAccess.GetAllCampaignsForDisplay();
        }

        public List<BaseCampaign> GetPagedCampaigns(int pageNumber, int pageSize)
        {
            return _campaignDataAccess.GetPagedCampaigns(pageNumber, pageSize);
        }

        public int GetCampaignsCount()
        {
            return _campaignDataAccess.GetCampaignsCount();
        }

        public void LikeCampaign(int userId, int campaignId, int categoryId)
        {
            bool hasAlreadyLiked = _campaignDataAccess.HasUserLiked(userId, campaignId, categoryId);

            if (hasAlreadyLiked)
            {
                return;
            }

            _campaignDataAccess.AddLike(userId, campaignId, categoryId);

            int currentScore = _campaignDataAccess.GetUserCategoryScore(userId, categoryId);
            _campaignDataAccess.UpdateUserCategoryScore(userId, categoryId, currentScore + 1);
        }

        public void RemoveLike(int userId, int campaignId, int categoryId)
        {
            // Check if the user has already liked the campaign
            bool hasAlreadyLiked = _campaignDataAccess.HasUserLiked(userId, campaignId, categoryId);

            // If the user hasn't liked the campaign, no need to proceed
            if (!hasAlreadyLiked)
            {
                return;
            }

            // Remove the like
            _campaignDataAccess.RemoveLike(userId, campaignId, categoryId);

            // Update the user's category score by decrementing it
            int currentScore = _campaignDataAccess.GetUserCategoryScore(userId, categoryId);
            _campaignDataAccess.UpdateUserCategoryScore(userId, categoryId, currentScore - 1);
        }

        public bool HasUserLiked(int userId, int campaignId, int category)
        {
            return _campaignDataAccess.HasUserLiked(userId, campaignId, category);
        }

        public List<BaseCampaign> GetRecommendedCampaigns(int userId)
        {
            // Step 1: get likes for all users
            var userLikes = GetLikesForAllUsers();

            // Step 2: get campaigns liked by the current user
            if (!userLikes.ContainsKey(userId))
                return new List<BaseCampaign>(); // If no likes, return an empty list

            var currentUserLikes = userLikes[userId];
            var campaignScores = new Dictionary<int, double>();

            // Step 3: compare with other users
            foreach (var user in userLikes)
            {
                int otherUserId = user.Key;
                var otherUserLikes = user.Value;

                if (otherUserId == userId) continue; // skip current user

                // calculate similarity (number of shared likes)
                var sharedLikes = currentUserLikes.Intersect(otherUserLikes).Count();
                if (sharedLikes == 0) continue; // skip if no overlap

                // add campaigns the current user hasn't liked yet
                var potentialCampaigns = otherUserLikes.Except(currentUserLikes);
                foreach (var campaign in potentialCampaigns)
                {
                    if (!campaignScores.ContainsKey(campaign))
                        campaignScores[campaign] = 0;

                    // weight campaigns by similarity
                    campaignScores[campaign] += sharedLikes;
                }
            }

            // Step 4: sort campaigns by score and retrieve campaign details
            var recommendedCampaignIds = campaignScores
                .OrderByDescending(c => c.Value) //sort scores
                .Select(c => c.Key) //select ids
                .Take(10) //max 10 recommendations
                .ToList();

            return _campaignDataAccess.GetCampaignsByIds(recommendedCampaignIds);
        }

        public List<BaseCampaign> GetTrendingCampaigns(int hours, int pageNumber, int pageSize)
        {
            return _campaignDataAccess.GetTrendingCampaigns(hours, pageNumber, pageSize);
        }

        public int GetTotalLikesForCampaign(int campaignId)
        {
            return _campaignDataAccess.GetTotalLikesForCampaign(campaignId);
        }

        public List<BaseCampaign> GetTopLikedCampaigns(int pageNumber, int pageSize)
        {
            return _campaignDataAccess.GetTopLikedCampaigns(pageNumber, pageSize);
        }

        public Dictionary<int, List<int>> GetLikesForAllUsers()
        {
            return _campaignDataAccess.GetLikesForAllUsers();
        }

        public List<int> GetLikedCampaignsForUser(int userId)
        {
            return _campaignDataAccess.GetLikedCampaignsForUser(userId);
        }

        public List<Contribution> GetTopDonationsByCampaignId(int campaignId, int count)
        {
            return _campaignDataAccess.GetTopDonationsByCampaignId(campaignId, count);
        }
    }
}
