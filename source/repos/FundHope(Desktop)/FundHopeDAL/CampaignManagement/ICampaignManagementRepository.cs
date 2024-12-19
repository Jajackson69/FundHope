using System.Collections.Generic;
using System.Data;
using System.Security.Cryptography;
using FundHopeShared.Campaign;

namespace FundHopeDAL.CampaignManagement
{
    public interface ICampaignManagementRepository
    {
        DataTable GetAllCampaigns();
        void ApproveCampaign(int campaignId);
        void DisapproveCampaign(int campaignId);
        DataTable GetAllDeletedCampaigns();
        void SetInactiveStatus(int campaignId);
        void SetActiveStatus(int campaignId);
        void DeleteSpecificCampaign(int CampaignId, string DeletedReason);
        void DisapproveDeletedCampaign(int campaignId);
        void SetDeletedCampaignInactiveStatus(int campaignId);
        void SetDeletedCampaignActiveStatus(int campaignId);
        DataTable GetFilteredCampaigns(string category = null, string status = null, decimal? minAmount = null, decimal? maxAmount = null, decimal? minRaisedAmount = null, decimal? maxRaisedAmount = null);
    }
}
