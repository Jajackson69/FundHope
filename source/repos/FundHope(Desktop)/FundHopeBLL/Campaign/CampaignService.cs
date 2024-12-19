using FundHopeDAL;
using FundHopeDAL.Interface;
using FundHopeShared.Campaign;
using System.Collections.Generic;
using System.Data;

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
        { return _campaignDataAccess.GetAllCampaignsForDisplay(); }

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
            //1. check if liked
            bool hasAlreadyLiked = _campaignDataAccess.HasUserLiked(userId, campaignId, categoryId);

            if (hasAlreadyLiked)
            {
                
                return; 
            }

            // 2. add to likes table
            _campaignDataAccess.AddLike(userId, campaignId, categoryId);

            // 3. get score
            int currentScore = _campaignDataAccess.GetUserCategoryScore(userId, categoryId);

            // 4. update score
            _campaignDataAccess.UpdateUserCategoryScore(userId, categoryId, currentScore + 1);
        }


        public bool HasUserLiked(int userId, int campaignId, int category)
        {
            return _campaignDataAccess.HasUserLiked(userId, campaignId, category);
        }

        public List<BaseCampaign> GetRecommendedCampaigns(int userId)
        {
            
            return _campaignDataAccess.GetCampaignsByUserPreferences(userId);
        }

        public List<BaseCampaign> GetTrendingCampaigns(int hours)
        {
            return _campaignDataAccess.GetTrendingCampaigns(hours);
        }

        public int GetTotalLikesForCampaign(int campaignId)
        { return _campaignDataAccess.GetTotalLikesForCampaign(campaignId); }
        public List<BaseCampaign> GetTopLikedCampaigns()
        {
            return _campaignDataAccess.GetTopLikedCampaigns();
        }

    }
}
