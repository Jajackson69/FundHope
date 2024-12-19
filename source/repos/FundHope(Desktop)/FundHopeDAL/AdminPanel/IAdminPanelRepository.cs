using System;
using System.Collections.Generic;
using System.Text;

namespace FundHopeDAL.AdminPanel
{
    public interface IAdminPanelRepository
    {
        int GetTotalCampaigns();
        int GetTotalUsers();
        int GetTotalActiveUsers();
        int GetTotalActiveCampaigns();
        int GetTotalAmountRaised();
        int GetTotalDonors();
    }
}
