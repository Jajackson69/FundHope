using FundHopeShared.Campaign;
using System.Collections.Generic;
using System.Data;

namespace FundHopeDAL.Interface
{
    public interface ICampaignRepository
    {
        void CreateCampaign(BaseCampaign campaign);
        List<BaseCampaign> GetUserCampaigns(string username);
        DataTable GetAllCampaigns();
        void UpdateCampaign(BaseCampaign campaign);
        void DeleteCampaign(int id);
        BaseCampaign GetCampaignById(int id);
        List<BaseCampaign> GetAllCampaignsForDisplay();
        List<BaseCampaign> GetPagedCampaigns(int pageNumber, int pageSize);
        int GetCampaignsCount();
        void AddLike(int userId, int campaignId, int category);
        int GetUserCategoryScore(int userId, int category);
        void UpdateUserCategoryScore(int userId, int categoryId, int score);        
        List<BaseCampaign> GetCampaignsByUserPreferences(int userId);
        bool HasUserLiked(int userId, int campaignId, int category); 
        List<BaseCampaign> GetTrendingCampaigns(int hours);
        int GetTotalLikesForCampaign(int campaignId);
        List<BaseCampaign> GetTopLikedCampaigns();
        Dictionary<int, List<int>> GetLikesForAllUsers();
        List<BaseCampaign> GetCampaignsByIds(List<int> campaignIds);
    }
}
