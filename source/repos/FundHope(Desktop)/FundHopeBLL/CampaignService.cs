using FundHopeBLL.Interface;
using FundHopeDAL.Interface;
using FundHopeShared.Campaign;
using System.Collections.Generic;
using System.Data;

namespace FundHopeBLL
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
            return _campaignDataAccess.GetCampaignById(id);
        }
        public List<Category> GetCategories()
        { return _campaignDataAccess.GetCategories();}

        public DataTable GetAllCampaigns()
        {  return _campaignDataAccess.GetAllCampaigns();}
    }
}
