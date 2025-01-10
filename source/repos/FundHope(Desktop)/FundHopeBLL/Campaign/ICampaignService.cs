using System.Collections.Generic;
using System.Data;
using FundHopeShared.Campaign;

namespace FundHopeBLL.Campaign
{
    public interface ICampaignService
    {
        void CreateCampaign(BaseCampaign campaign);
        List<BaseCampaign> GetUserCampaigns(string username);
        void UpdateCampaign(BaseCampaign campaign);
        void DeleteCampaign(int id);
        BaseCampaign GetCampaignById(int id);
        List<BaseCampaign> GetAllCampaignsForDisplay();
        List<BaseCampaign> GetPagedCampaigns(int pageNumber, int pageSize);
        int GetCampaignsCount();
        void LikeCampaign(int userId, int campaignId, int category);
        void RemoveLike(int userId, int campaignId, int categoryId);
        bool HasUserLiked(int userId, int campaignId, int category);
        List<BaseCampaign> GetRecommendedCampaigns(int userId);
        List<BaseCampaign> GetTrendingCampaigns(int hours, int pageNumber, int pageSize);
        int GetTotalLikesForCampaign(int campaignId);
        List<BaseCampaign> GetTopLikedCampaigns(int pageNumber, int pageSize);
        Dictionary<int, List<int>> GetLikesForAllUsers();
        List<int> GetLikedCampaignsForUser(int userId);
        List<Contribution> GetTopDonationsByCampaignId(int campaignId, int count);


    }
}
