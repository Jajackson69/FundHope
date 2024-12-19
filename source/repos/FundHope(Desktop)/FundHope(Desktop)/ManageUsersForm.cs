using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using FundHopeBLL;
using FundHopeShared.BaseUser;
using FundHopeShared.Campaign;
using FundHopeBLL.Campaign;
using FundHopeBLL.User;

namespace FundHope_Desktop_
{
    public partial class Manage_Users_Form : Form
    {
        private readonly IUserService _userService;
        private readonly ICampaignService _campaignService;

        public Manage_Users_Form(IUserService userService, ICampaignService campaignService)
        {
            _userService = userService;
            _campaignService = campaignService;
            InitializeComponent();
        }

        private void Manage_Users_Form_Load(object sender, EventArgs e)
        {
            LoadUserList();
        }

        private void LoadUserList()
        {
            DataTable Users = _userService.GetAllRegularUsers();
            if (Users.Rows.Count > 0)
            {
                dataGridViewUsers.DataSource = Users;
            }
            else
            {
                MessageBox.Show("No Users found.");
                dataGridViewUsers.DataSource = null;
            }
        }

        private void LoadDeletedUsersList()
        {
            DataTable DeletedUsers = _userService.GetAllDeletedRegularUsers();
            if (DeletedUsers.Rows.Count > 0)
            {
                dataGridViewUsers.DataSource = DeletedUsers;
            }
            else
            {
                MessageBox.Show("No Deleted Users found.");
                dataGridViewUsers.DataSource = null;
            }
        }

        private void buttonAddUser_Click(object sender, EventArgs e)
        {
            using (var addUserForm = new AddUserForm(_userService))
            {
                var result = addUserForm.ShowDialog();
                if (result == DialogResult.OK)
                {
                    LoadUserList();
                }
            }
        }

        private void buttonEditUser_Click(object sender, EventArgs e)
        {
            try
            {
                // Ensure a row is selected
                if (dataGridViewUsers.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a user to edit.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get user details from the selected row
                int userId = Convert.ToInt32(dataGridViewUsers.SelectedRows[0].Cells["UserID"].Value);
                string username = dataGridViewUsers.SelectedRows[0].Cells["Username"].Value.ToString();
                string email = dataGridViewUsers.SelectedRows[0].Cells["Email"].Value.ToString();

                // Create a RegularUser object for editing
                RegularUser userToEdit = new RegularUser
                {
                    Id = userId,
                    Username = username,
                    Email = email
                };

                // Open the EditUserForm with the selected user details
                using (var editUserForm = new EditUserForm(_userService, userToEdit))
                {
                    if (editUserForm.ShowDialog() == DialogResult.OK)
                    {
                        // Reload the user list after successful update
                        LoadUserList();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error editing user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private string ShowDeletionReasonInputBox(string username)
        {
            return Interaction.InputBox($"Why are you deleting the user '{username}'?", "Delete User");
        }

        private int GetCurrentAdminId()
        {
            return 1;
        }

        private void LoadCampaignsForUser(string username)
        {
            List<BaseCampaign> userCampaigns = _campaignService.GetUserCampaigns(username);
            listViewAnnouncements.Items.Clear();

            if (userCampaigns.Count == 0)
            {
                listViewAnnouncements.Items.Add("No campaigns found for this user.");
                labelCampaigns.Text = "0";
                labelFundsRaised.Text = "0€";
            }
            else
            {
                decimal totalFundsRaised = 0;

                foreach (var campaign in userCampaigns)
                {
                    listViewAnnouncements.Items.Add(campaign.Title);
                    totalFundsRaised += campaign.AmountRaised;
                }

                labelCampaigns.Text = $"{userCampaigns.Count}";
                labelFundsRaised.Text = $"{totalFundsRaised:F2}€";
            }
        }

        private void dataGridViewUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string username = dataGridViewUsers.Rows[e.RowIndex].Cells["Username"].Value.ToString();
                LoadCampaignsForUser(username);
            }
        }

        private bool isshowingUser = true;
        private void buttonFilter_Click(object sender, EventArgs e)
        {
            if (isshowingUser)
            {
                LoadDeletedUsersList();
                buttonFilter.Text = "Switch to Users";
                buttonAddUser.Visible = false;
                buttonDeleteUser.Visible = false;
            }
            else
            {
                LoadUserList();
                buttonFilter.Text = "Switch to Deleted Users";
                buttonAddUser.Visible = true;
                buttonDeleteUser.Visible = true;
            }
            isshowingUser = !isshowingUser;
        }

        private void buttonDeleteUser_Click(object sender, EventArgs e)
        {
            try
            {
                // Ensure a row is selected
                if (dataGridViewUsers.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a user to delete.");
                    return;
                }

                // Get UserID from the selected row
                int userId = Convert.ToInt32(dataGridViewUsers.SelectedRows[0].Cells["UserID"].Value);

                
                string deletionReason = Interaction.InputBox("Enter reason for users's deletion:");
                if (string.IsNullOrWhiteSpace(deletionReason))
                {
                    MessageBox.Show("Please provide a reason for deletion.");
                    return;
                }

               
                _userService.DeleteRegularUser(userId, deletionReason);

                MessageBox.Show("User deleted successfully.");
                LoadUserList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting user: {ex.Message}");
            }
        }
    }
}
