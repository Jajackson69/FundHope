using System;
using System.Collections.Generic;
using System.Text;

namespace FundHopeDAL
{
    public interface IAdminPanelRepository
    {
        int GetTotalCampaigns();
        int GetTotalUsers();
        int GetTotalActiveUsers();
        int GetTotalActiveCampaigns();
    }
}
