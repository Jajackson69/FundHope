using System;
using System.Windows.Forms;
using FundHopeBLL;
using FundHopeBLL.Interface;
using FundHopeDAL;
using FundHopeDAL.Interface;

namespace FundHope_Desktop_
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            IUserRepository userDataAccess = new UserRepository();
            IUserService userService = new UserService(userDataAccess);
            ICampaignRepository campaignDataAccess = new CampaignRepository();
            ICampaignService campaignService = new CampaignService(campaignDataAccess);
            IAdminPanelRepository adminPanelRepository = new AdminPanelRepository();
            IAdminPanelService adminPanelService = new AdminPanelService(adminPanelRepository);
            ICampaignManagementRepository campaignManagementRepository = new CampaignManagementRepository();
            ICampaignManagementService campaignManagementService = new CampaignManagementService(campaignManagementRepository); 

            
            Application.Run(new LoginForm(userService,campaignService, adminPanelService,campaignManagementService));
        }
    }
}
