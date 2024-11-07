using System.Collections.Generic;
using FundHopeBLL.Interface;
using FundHopeDAL.Interface;
using FundHopeShared;

namespace FundHopeBLL
{
    public class CampaignService : ICampaignService
    {
        private readonly ICampaignDataAccess _campaignDataAccess;

        public CampaignService(ICampaignDataAccess campaignDataAccess)
        {
            _campaignDataAccess = campaignDataAccess;
        }

        public void CreateCampaign(BaseCampaign campaign) => _campaignDataAccess.CreateCampaign(campaign);
        public List<BaseCampaign> GetUserCampaigns(string username) => _campaignDataAccess.GetUserCampaigns(username);
        public void UpdateCampaign(BaseCampaign campaign) => _campaignDataAccess.UpdateCampaign(campaign);
        public void DeleteCampaign(int id) => _campaignDataAccess.DeleteCampaign(id);
        public BaseCampaign GetCampaignById(int id) => _campaignDataAccess.GetCampaignById(id);
    }
}
