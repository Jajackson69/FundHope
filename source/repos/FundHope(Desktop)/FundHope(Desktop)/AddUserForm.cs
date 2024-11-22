using FundHopeBLL.Interface;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FundHope_Desktop_
{
    public partial class AddUserForm : Form
    {
        private readonly IUserService _userService;

        public AddUserForm(IUserService userService)
        {
            _userService = userService;
            InitializeComponent();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            string username = textBoxUsername.Text;
            string password = textBoxPassword.Text;
            string email = textBoxEmail.Text;

            // Ensure password field is filled before proceeding
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Password is required.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_userService.RegisterUser(username, password, email))
            {
                MessageBox.Show("User added successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK; 
            }
            else
            {
                MessageBox.Show("User already exists or invalid input.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
