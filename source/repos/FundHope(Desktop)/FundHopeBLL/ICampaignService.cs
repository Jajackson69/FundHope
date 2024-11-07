using System.Collections.Generic;
using FundHopeShared;

namespace FundHopeBLL.Interface
{
    public interface ICampaignService
    {
        void CreateCampaign(BaseCampaign campaign);
        List<BaseCampaign> GetUserCampaigns(string username);
        void UpdateCampaign(BaseCampaign campaign);
        void DeleteCampaign(int id);
        BaseCampaign GetCampaignById(int id);
    }
}
