using System;
using System.Collections.Generic;
using FundHopeDAL.AdminPanel;

namespace FundHopeBLL.AdminPanel
{
    public class AdminPanelService : IAdminPanelService
    {
        private readonly IAdminPanelRepository _adminPanelRepository;
        private readonly Dictionary<string, int> _statistics;

        public AdminPanelService(IAdminPanelRepository adminPanelRepository)
        {
            _adminPanelRepository = adminPanelRepository;
            _statistics = new Dictionary<string, int>();
            LoadStatistics();
        }

        // Load statistics from the DAL and store them in the dictionary
        private void LoadStatistics()
        {
            _statistics["TotalCampaigns"] = _adminPanelRepository.GetTotalCampaigns();
            _statistics["TotalUsers"] = _adminPanelRepository.GetTotalUsers();
            _statistics["TotalActiveUsers"] = _adminPanelRepository.GetTotalActiveUsers();
            _statistics["TotalActiveCampaigns"] = _adminPanelRepository.GetTotalActiveCampaigns();
            _statistics["TotalAmountRaised"] = _adminPanelRepository.GetTotalAmountRaised();
            _statistics["TotalDonors"] = _adminPanelRepository.GetTotalDonors();
        }

        // Method to get the total number of campaigns from the dictionary
        public int GetTotalCampaigns()
        {
            return _statistics.ContainsKey("TotalCampaigns") ? _statistics["TotalCampaigns"] : 0;
        }

        // Method to get the total number of users from the dictionary
        public int GetTotalUsers()
        {
            return _statistics.ContainsKey("TotalUsers") ? _statistics["TotalUsers"] : 0;
        }

        public int GetTotalActiveUsers()
        {
            return _statistics.ContainsKey("TotalActiveUsers") ? _statistics["TotalActiveUsers"] : 0;
        }

        public int GetTotalActiveCampaigns()
        {
            return _statistics.ContainsKey("TotalActiveCampaigns") ? _statistics["TotalActiveCampaigns"] : 0;
        }

        public int GetTotalAmountRaised()
        {
            return _statistics.ContainsKey("TotalAmountRaised") ? _statistics["TotalAmountRaised"] : 0;
        }
        public int  GetTotalDonors()
        {
            return _statistics.ContainsKey("TotalDonors") ? _statistics["TotalDonors"] : 0;
        }
    }
}
