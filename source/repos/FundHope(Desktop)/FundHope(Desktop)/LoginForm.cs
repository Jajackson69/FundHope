using System;
using System.Windows.Forms;
using FundHopeBLL.Interface;

namespace FundHope_Desktop_
{
    public partial class LoginForm : Form
    {
        private readonly IUserService _userService;

        public LoginForm(IUserService userService)
        {
            InitializeComponent();
            _userService = userService;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string username = textBoxUsername.Text;
            string password = textBoxPassword.Text;

            try
            {
                if (_userService.AuthenticateAdminUser(username, password)) // checks if user is admin
                {
                    MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK);
                    this.Hide();
                    var adminDashboard = new AdminDashboardForm();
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
