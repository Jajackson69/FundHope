using FundHopeDAL;
using FundHopeDAL.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace FundHopeBLL
{
    public class AdminPanelService : IAdminPanelService
    {
        private readonly IAdminPanelRepository _adminPanelRepository;

        public AdminPanelService(IAdminPanelRepository adminPanelRepository)
        {
            _adminPanelRepository = adminPanelRepository;
        }
        public int GetTotalCampaigns()
        {
            return _adminPanelRepository.GetTotalCampaigns();
        }
        public int GetTotalUsers()
        {
            return _adminPanelRepository.GetTotalUsers();
        }
    }
}
