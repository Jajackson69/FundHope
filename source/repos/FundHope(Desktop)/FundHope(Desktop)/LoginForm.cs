using System;
using System.Windows.Forms;
using FundHopeBLL.AdminPanel;
using FundHopeBLL.Campaign;
using FundHopeBLL.CampaignManagement;
using FundHopeBLL.User;

namespace FundHope_Desktop_
{
    public partial class LoginForm : Form
    {
        private readonly IUserService _userService;
        private readonly ICampaignService _campaignService;
        private readonly IAdminPanelService _adminPanelService;
        private readonly ICampaignManagementService _campaignManagementService;

        public LoginForm(IUserService userService, ICampaignService campaignService, IAdminPanelService adminPanelService, ICampaignManagementService campaignManagementService)
        {
            InitializeComponent();
            _userService = userService;
            _campaignService = campaignService;
            _adminPanelService = adminPanelService;
            _campaignManagementService = campaignManagementService;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string username = textBoxUsername.Text.ToLower();
            string password = textBoxPassword.Text;

            try
            {
                if (_userService.AuthenticateAdminUser(username, password)) // checks if user is admin
                {
                    MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK);
                    this.Hide();

                    // Create AdminDashboardForm and set it to full screen
                    var adminDashboard = new AdminDashboardForm(_userService, _campaignService, _adminPanelService, _campaignManagementService);
                    adminDashboard.WindowState = FormWindowState.Maximized; //full screen
                    adminDashboard.Show();
                }
                else
                {
                    MessageBox.Show("Invalid username or password, or you are not an admin.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
