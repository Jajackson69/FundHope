using System;
using System.Windows.Forms;
using FundHopeBLL;

namespace FundHope_Desktop_
{
    public partial class LoginForm : Form
    {
        private UserService userService = new UserService();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Close the application
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string username = textBoxUsername.Text;
            string password = textBoxPassword.Text;

            if (userService.AuthenticateUser(username, password))
            {
                MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK);
                // Open Admin Dashboard
                this.Hide(); // Hide the login form
                AdminDashboardForm adminDashboard = new AdminDashboardForm();
                adminDashboard.Show();
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
