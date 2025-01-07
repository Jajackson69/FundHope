using FundHopeBLL.AdminPanel;
using FundHopeBLL.Campaign;
using FundHopeBLL.CampaignManagement;
using FundHopeBLL.User;
using System;
using System.Windows.Forms;

namespace FundHope_Desktop_
{
    public partial class AdminDashboardForm : Form
    {
        private readonly IUserService _userService;
        private readonly ICampaignService _campaignService;
        private readonly IAdminPanelService _adminPanelService;
        private readonly ICampaignManagementService _campaignManagementService;

        public AdminDashboardForm(IUserService userService, ICampaignService campaignService, IAdminPanelService adminPanelService, ICampaignManagementService campaignManagementService)
        {
            _userService = userService;
            _campaignService = campaignService;
            _adminPanelService = adminPanelService;
            InitializeComponent();
            _campaignManagementService = campaignManagementService; 
        }

        private void buttonViewReports_Click(object sender, EventArgs e)
        {
            Manage_Contributions_Form reports_And_Analytics_Form = new Manage_Contributions_Form(_campaignManagementService);
            reports_And_Analytics_Form.Show();
        }

        private void NotifNumberLabel_Click(object sender, EventArgs e)
        {

        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            int totalActiveCampaigns = _adminPanelService.GetTotalActiveCampaigns();
            int totalCampaigns = _adminPanelService.GetTotalCampaigns();
            int totalActiveUsers = _adminPanelService.GetTotalActiveUsers();
            int totalUsers = _adminPanelService.GetTotalUsers();
            labelTotalProjects.Text = totalCampaigns.ToString();
            labelTotalUsers.Text = totalUsers.ToString();
            labelActiveUsers.Text = totalActiveUsers.ToString();
            labelActiveProjects.Text = totalActiveCampaigns.ToString();

        }

        private void buttonManageProjects_Click(object sender, EventArgs e)
        {
            Manage_Projects_Form manage_Projects_Form = new Manage_Projects_Form(_campaignManagementService);
            manage_Projects_Form.WindowState = FormWindowState.Maximized; 
            manage_Projects_Form.Show();
        }

        private void buttonManageUsers_Click(object sender, EventArgs e)
        {
            Manage_Users_Form manage_Users_Form = new Manage_Users_Form(_userService, _campaignService);
            manage_Users_Form.WindowState = FormWindowState.Maximized;  
            manage_Users_Form.Show();
        }
    }
}
