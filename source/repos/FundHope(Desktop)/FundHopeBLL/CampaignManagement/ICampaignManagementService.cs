using System;
using System.Collections.Generic;
using System.Data;
using FundHopeShared.Campaign;

namespace FundHopeBLL.CampaignManagement
{
    public interface ICampaignManagementService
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
        DataTable GetPaymentsByCampaignAndDateRange(int campaignId, DateTime startDate, DateTime endDate);
        DataTable GetFilteredCampaigns(string category = null, string status = null, decimal? minAmount = null, decimal? maxAmount = null, decimal? minRaisedAmount = null, decimal? maxRaisedAmount = null);
    }
}
