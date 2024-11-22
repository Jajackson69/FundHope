using FundHopeBLL.Interface;
using FundHopeShared.BaseUser;
using System;
using System.Windows.Forms;

namespace FundHope_Desktop_
{
    public partial class EditUserForm : Form
    {
        private readonly IUserService _userService;
        private RegularUser _userToEdit;

        public EditUserForm(IUserService userService, RegularUser regularUser)
        {
            _userService = userService;
            _userToEdit = regularUser;
            InitializeComponent();
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            
            _userToEdit.Username = textBoxUsername.Text;
            _userToEdit.Email = textBoxEmail.Text;
            

            if (_userService.UpdateRegularUser(_userToEdit))
            {
                MessageBox.Show("User updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK; 
            }
            else
            {
                MessageBox.Show("An error occurred while updating the user.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EditUserForm_Load(object sender, EventArgs e)
        {
            
            textBoxUsername.Text = _userToEdit.Username;
            textBoxEmail.Text = _userToEdit.Email;

            
            textBoxPassword.Enabled = false; 
        }
    }
}
