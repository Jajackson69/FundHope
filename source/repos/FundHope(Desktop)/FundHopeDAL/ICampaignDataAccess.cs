using FundHopeShared;
using System.Collections.Generic;

namespace FundHopeDAL.Interface
{
    public interface ICampaignDataAccess
    {
        void CreateCampaign(BaseCampaign campaign);
        List<BaseCampaign> GetUserCampaigns(string username);
        void UpdateCampaign(BaseCampaign campaign);
        void DeleteCampaign(int id);
        BaseCampaign GetCampaignById(int id);
    }
}
