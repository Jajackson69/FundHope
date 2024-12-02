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

            string connectionString = "Server=mssqlstud.fhict.local;Database=dbi526275_fhpj;User ID=dbi526275_fhpj;Password=69100GANG";
            IUserRepository userDataAccess = new UserRepository(connectionString);
            IUserService userService = new UserService(userDataAccess);
            ICampaignRepository campaignDataAccess = new CampaignRepository(connectionString);
            ICampaignService campaignService = new CampaignService(campaignDataAccess);
            IAdminPanelRepository adminPanelRepository = new AdminPanelRepository(connectionString);
            IAdminPanelService adminPanelService = new AdminPanelService(adminPanelRepository);
            ICampaignManagementRepository campaignManagementRepository = new CampaignManagementRepository();
            ICampaignManagementService campaignManagementService = new CampaignManagementService(campaignManagementRepository); 

            
            Application.Run(new LoginForm(userService,campaignService, adminPanelService,campaignManagementService));
        }
    }
}
