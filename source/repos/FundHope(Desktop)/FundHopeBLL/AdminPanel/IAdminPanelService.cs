using System;
using System.Collections.Generic;
using System.Text;

namespace FundHopeBLL.AdminPanel
{
    public interface IAdminPanelService
    {
        int GetTotalCampaigns();
        int GetTotalUsers();
        int GetTotalActiveUsers();
        int GetTotalActiveCampaigns();
        int GetTotalAmountRaised();
        int GetTotalDonors();
    }
}
