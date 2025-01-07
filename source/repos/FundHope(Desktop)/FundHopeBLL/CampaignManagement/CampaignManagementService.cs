using FundHopeDAL.CampaignManagement;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace FundHopeBLL.CampaignManagement
{
    public class CampaignManagementService : ICampaignManagementService
    {
        private readonly ICampaignManagementRepository _campaignManagementDataAccess;

        public CampaignManagementService(ICampaignManagementRepository campaignManagementDataAccess)
        {
            _campaignManagementDataAccess = campaignManagementDataAccess;
        }

        public DataTable GetPaymentsByCampaignAndDateRange(int campaignId, DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate)
            {
                throw new ArgumentException("Start date cannot be later than the end date.");
            }
            return _campaignManagementDataAccess.GetPaymentsByCampaignAndDateRange(campaignId, startDate, endDate);
        }

        public DataTable GetAllCampaigns()
        { return _campaignManagementDataAccess.GetAllCampaigns(); }
        public void ApproveCampaign(int campaignId)
        { _campaignManagementDataAccess.ApproveCampaign(campaignId); }
        public void DisapproveCampaign(int campaignId)
        { _campaignManagementDataAccess.DisapproveCampaign(campaignId); }
        public DataTable GetAllDeletedCampaigns()
        { return _campaignManagementDataAccess.GetAllDeletedCampaigns(); }
        public void SetInactiveStatus(int campaignId)
        { _campaignManagementDataAccess.SetInactiveStatus(campaignId); }
        public void SetActiveStatus(int campaignId)
        { _campaignManagementDataAccess.SetActiveStatus(campaignId); }
        public void DeleteSpecificCampaign(int CampaignId, string DeletedReason)
        { _campaignManagementDataAccess.DeleteSpecificCampaign(CampaignId, DeletedReason); }
        public void DisapproveDeletedCampaign(int campaignId)
        { _campaignManagementDataAccess.DisapproveDeletedCampaign(campaignId); }
        public void SetDeletedCampaignInactiveStatus(int campaignId)
        { _campaignManagementDataAccess.SetDeletedCampaignInactiveStatus(campaignId); }
        public void SetDeletedCampaignActiveStatus(int campaignId)
        { _campaignManagementDataAccess.SetDeletedCampaignActiveStatus(campaignId); }
        public DataTable GetFilteredCampaigns(string category = null, string status = null, decimal? minAmount = null, decimal? maxAmount = null, decimal? minRaisedAmount = null, decimal? maxRaisedAmount = null)
        { return _campaignManagementDataAccess.GetFilteredCampaigns(category, status, minAmount, maxAmount, minRaisedAmount, maxRaisedAmount); }
    }
}
