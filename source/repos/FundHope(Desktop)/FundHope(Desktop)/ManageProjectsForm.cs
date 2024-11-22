using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using FundHopeBLL;
using FundHopeBLL.Interface;
using FundHopeShared.BaseUser;
using FundHopeShared.Campaign;

namespace FundHope_Desktop_
{
    public partial class Manage_Projects_Form : Form
    {
        private readonly ICampaignManagementService _campaignManagementService;
        public Manage_Projects_Form(ICampaignManagementService campaignManagementService)
        {
            InitializeComponent();
            _campaignManagementService = campaignManagementService;


        }

        private void buttonApproveProject_Click(object sender, EventArgs e)
        {
            var selectedCampaignId = GetSelectedCampaignId();

            if (selectedCampaignId > 0)
            {
                _campaignManagementService.ApproveCampaign(selectedCampaignId);
                MessageBox.Show("Campaign Approved.");
                LoadCampaigns(selectedCampaignId);
                LoadForm(); 
            }
            else
            {
                MessageBox.Show("Please select a valid campaign.");
            }
        }
        private void Manage_Projects_Form_Load(object sender, EventArgs e)
        {
            LoadCampaigns();
        }

        private int GetSelectedCampaignId()
        {
            if (dataGridViewProject.SelectedRows.Count > 0)
            {
                
                return Convert.ToInt32(dataGridViewProject.SelectedRows[0].Cells[0].Value);
            }
            return -1; 
        }

        private void LoadCampaigns(int? selectedCampaignId = null)
        {
            try
            {
                DataTable campaign = _campaignManagementService.GetAllCampaigns();

                if (campaign.Rows.Count > 0)
                {
                    dataGridViewProject.AutoGenerateColumns = true;
                    dataGridViewProject.DataSource = campaign;

                    // Format ProgressPercentage
                    if (dataGridViewProject.Columns["ProgressPercentage"] != null)
                    {
                        dataGridViewProject.Columns["ProgressPercentage"].DefaultCellStyle.Format = "0.##";
                    }

                    // Format AmountToRaise
                    if (dataGridViewProject.Columns["AmountToRaise"] != null)
                    {
                        dataGridViewProject.Columns["AmountToRaise"].DefaultCellStyle.Format = "C2";
                        dataGridViewProject.Columns["AmountToRaise"].DefaultCellStyle.FormatProvider =
                            System.Globalization.CultureInfo.GetCultureInfo("en-IE"); // Euro symbol
                    }

                    // re-select same row
                    if (selectedCampaignId.HasValue)
                    {
                        foreach (DataGridViewRow row in dataGridViewProject.Rows)
                        {
                            if (Convert.ToInt32(row.Cells["Id"].Value) == selectedCampaignId.Value)
                            {
                                row.Selected = true;
                                break;
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("No campaigns found.");
                    dataGridViewProject.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading campaigns: {ex.Message}");
            }
        }

        private void LoadDeletedCampaigns(int? selectedCampaignId = null)
        {
            try
            {
                DataTable deletedcampaign = _campaignManagementService.GetAllDeletedCampaigns();

                if (deletedcampaign.Rows.Count > 0)
                {
                    dataGridViewProject.AutoGenerateColumns = true;
                    dataGridViewProject.DataSource = deletedcampaign;

                    
                    if (dataGridViewProject.Columns["ProgressPercentage"] != null)
                    {
                        dataGridViewProject.Columns["ProgressPercentage"].DefaultCellStyle.Format = "0.##";
                    }

                    
                    if (dataGridViewProject.Columns["AmountToRaise"] != null)
                    {
                        dataGridViewProject.Columns["AmountToRaise"].DefaultCellStyle.Format = "C2";
                        dataGridViewProject.Columns["AmountToRaise"].DefaultCellStyle.FormatProvider =
                            System.Globalization.CultureInfo.GetCultureInfo("en-IE"); // Euro symbol
                    }

                    
                    if (selectedCampaignId.HasValue)
                    {
                        foreach (DataGridViewRow row in dataGridViewProject.Rows)
                        {
                            if (Convert.ToInt32(row.Cells["Id"].Value) == selectedCampaignId.Value)
                            {
                                row.Selected = true;
                                break;
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("No campaigns found.");
                    dataGridViewProject.DataSource = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading campaigns: {ex.Message}");
            }
        }

        private void buttonDisaproveProject_Click(object sender, EventArgs e)
        {
            var selectedCampaignId = GetSelectedCampaignId();

            if (selectedCampaignId > 0)
            {
                _campaignManagementService.DisapproveCampaign(selectedCampaignId);
                MessageBox.Show("Campaign Disapproved.");
                LoadCampaigns(selectedCampaignId);
                LoadForm(); 
            }
            else
            {
                MessageBox.Show("Please select a valid campaign.");
            }
        }

        private void LoadForm()
        {
            if (dataGridViewProject.SelectedRows.Count > 0)
            {
                
                DataGridViewRow selectedRow = dataGridViewProject.SelectedRows[0];
                string valid = selectedRow.Cells["ApprovalStatus"].Value.ToString();
                labelTitle.Text = selectedRow.Cells["Title"].Value.ToString();
                FundingGoalValue.Text = selectedRow.Cells["AmountToRaise"].Value.ToString();
                FundsRaisedValue.Text = selectedRow.Cells["AmountRaised"].Value.ToString();
                textBoxCategory.Text = selectedRow.Cells["Category"].Value.ToString();
                textBoxDescription.Text = selectedRow.Cells["Description"].Value.ToString();
                textBoxName.Text = selectedRow.Cells["UserName"].Value.ToString();
                textBoxEmail.Text = selectedRow.Cells["Email"].Value.ToString();
                StatusValue.Text = selectedRow.Cells["Status"].Value.ToString();

                // European Datetime (DD/MM/YYYY)
                if (DateTime.TryParse(selectedRow.Cells["StartDate"].Value.ToString(), out DateTime startDate))
                {
                    labelStartDateValue.Text = startDate.ToString("dd/MM/yyyy");
                }
                else
                {
                    labelStartDateValue.Text = "Invalid Date";
                }

                if (DateTime.TryParse(selectedRow.Cells["DateLimit"].Value.ToString(), out DateTime endDate))
                {
                    labelEndDateValue.Text = endDate.ToString("dd/MM/yyyy");
                }
                else
                {
                    labelEndDateValue.Text = "Invalid Date";
                }

                labelPercentageValue.Text = $"{Convert.ToDecimal(selectedRow.Cells["ProgressPercentage"].Value):0.00}%";
                if (valid == "Approved")
                { checkBoxApproved.Checked = true; }
                else { checkBoxApproved.Checked = false; }
            }
        }

        private void buttonReactivateProject_Click(object sender, EventArgs e)
        {
            var selectedCampaignId = GetSelectedCampaignId();

            if (selectedCampaignId > 0)
            {
                _campaignManagementService.SetActiveStatus(selectedCampaignId);
                MessageBox.Show("Campaign Status is now Active.");
                LoadCampaigns(selectedCampaignId);
                LoadForm();
            }
            else
            {
                MessageBox.Show("Please select a valid campaign.");
            }
        }

        private void buttonDeactivate_Click(object sender, EventArgs e)
        {
            var selectedCampaignId = GetSelectedCampaignId();

            if (selectedCampaignId > 0)
            {
                _campaignManagementService.SetInactiveStatus(selectedCampaignId);
                MessageBox.Show("Campaign Status is now Inactive.");
                LoadCampaigns(selectedCampaignId);
                LoadForm(); 
            }
            else
            {
                MessageBox.Show("Please select a valid campaign.");
            }
        }


        private void buttonDeleteProject_Click(object sender, EventArgs e)
        {
            if (dataGridViewProject.SelectedRows.Count > 0)
            {
                int campaignid = Convert.ToInt32(dataGridViewProject.SelectedRows[0].Cells[0].Value);
                string deletionReason = Interaction.InputBox("Enter reason for deletion:", "Deletion Reason", string.Empty);

                if (string.IsNullOrWhiteSpace(deletionReason))
                {
                    MessageBox.Show("Deletion reason is required.");
                    return;
                }

                try
                {
                    _campaignManagementService.DeleteSpecificCampaign(campaignid, deletionReason);
                    MessageBox.Show("Campaign deleted successfully!");
                    LoadCampaigns();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Please select a campaign to delete.");
            }
        }


        private bool isSwitchingUser = true;
        private void buttonSwitch_Click(object sender, EventArgs e)
        {
            if (isSwitchingUser)
            {
                LoadDeletedCampaigns();
                label1.Text = "Currently Showing 'DeletedCampaignss' list";
                buttonSwitch.Text = "Switch to Campaigns";
                buttonApproveProject.Visible = false;
                buttonDeleteProject.Visible = false;
            }
            else
            {
                label1.Text = "Currently Showing 'Campaigns' list";
                LoadCampaigns();
                buttonSwitch.Text = "Switch to Deleted Campaigns";
                buttonApproveProject.Visible = true;
                buttonDeleteProject.Visible = true;
            }
            isSwitchingUser = !isSwitchingUser;
        }

        private void dataGridViewProject_SelectionChanged(object sender, EventArgs e)
        {
            LoadForm();
        }
    }
}