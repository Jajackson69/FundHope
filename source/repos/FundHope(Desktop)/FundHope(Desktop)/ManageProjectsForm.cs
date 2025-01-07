using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using FundHopeBLL;
using FundHopeShared.BaseUser;
using FundHopeShared.Campaign;
using FundHopeBLL.CampaignManagement;

namespace FundHope_Desktop_
{
    public partial class Manage_Projects_Form : Form
    {
        private readonly ICampaignManagementService _campaignManagementService;
        public Manage_Projects_Form(ICampaignManagementService campaignManagementService)
        {
            InitializeComponent();
            _campaignManagementService = campaignManagementService;
            PopulateComboBoxes();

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

                if (decimal.TryParse(selectedRow.Cells["AmountToRaise"].Value.ToString(), out decimal amountToRaise))
                {
                    FundingGoalValue.Text = $"{amountToRaise:N2} €"; // Format with the euro symbol on the right
                }

                if (decimal.TryParse(selectedRow.Cells["AmountRaised"].Value.ToString(), out decimal amountRaised))
                {
                    FundsRaisedValue.Text = $"{amountRaised:N2} €"; // Format with the euro symbol on the right
                }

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

                decimal newPercentage = Convert.ToDecimal(selectedRow.Cells["ProgressPercentage"].Value);
                if (labelPercentageValue.Text != $"{newPercentage:0.00}%")
                {
                    labelPercentageValue.Text = $"{newPercentage:0.00}%";
                }
                checkBoxApproved.Checked = valid == "Approved";
            }
        }

        private void PopulateComboBoxes()
        {
            // Populate Category ComboBox
            comboBoxCategory.Items.Clear();
            foreach (var category in Enum.GetValues(typeof(FundHopeShared.Campaign.CampaignCategory)))
            {
                comboBoxCategory.Items.Add(category);
            }

            // Add a default option for "All"
            comboBoxCategory.Items.Insert(0, "All Categories");
            comboBoxCategory.SelectedIndex = 0; // Default selection

            // Populate Status ComboBox
            comboBoxStatus.Items.Clear();
            comboBoxStatus.Items.AddRange(new string[] { "All Statuses", "Active", "Inactive", "Approved", "Disapproved" });
            comboBoxStatus.SelectedIndex = 0; // Default selection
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

        private void FilterButton_Click(object sender, EventArgs e)
        {
            // retrieves filter inputs
            string category = comboBoxCategory.SelectedItem?.ToString();
            string status = comboBoxStatus.SelectedItem?.ToString();

            // handles "All" selections
            if (category == "All Categories")
                category = null; // no category filter
            if (status == "All Statuses")
                status = null; // no status filter

            decimal? minAmount = null, maxAmount = null;
            decimal? minRaisedAmount = null, maxRaisedAmount = null;

            if (decimal.TryParse(textBoxMinAmount.Text, out var parsedMin))
                minAmount = parsedMin;

            if (decimal.TryParse(textBoxMaxAmount.Text, out var parsedMax))
                maxAmount = parsedMax;

            if (decimal.TryParse(textBoxMinRaisedAmount.Text, out var parsedMinRaised))
                minRaisedAmount = parsedMinRaised;

            if (decimal.TryParse(textBoxMaxRaisedAmount.Text, out var parsedMaxRaised))
                maxRaisedAmount = parsedMaxRaised;

            // Validate Min/Max Amount ranges
            if (minAmount.HasValue && maxAmount.HasValue && minAmount > maxAmount)
            {
                MessageBox.Show("Minimum Amount to Raise cannot be greater than the Maximum Amount to Raise.", "Validation Error");
                return;
            }

            if (minRaisedAmount.HasValue && maxRaisedAmount.HasValue && minRaisedAmount > maxRaisedAmount)
            {
                MessageBox.Show("Minimum Raised Amount cannot be greater than the Maximum Raised Amount.", "Validation Error");
                return;
            }

            try
            {
                // fetch filter info
                DataTable filteredCampaigns = _campaignManagementService.GetFilteredCampaigns(
                    category, status, minAmount, maxAmount, minRaisedAmount, maxRaisedAmount);

                // display
                UpdateDataGrid(filteredCampaigns);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error applying filters: {ex.Message}", "Error");
            }
        }


        private void UpdateDataGrid(DataTable campaigns)
        {
            if (campaigns?.Rows.Count > 0)
            {
                dataGridViewProject.AutoGenerateColumns = true;
                dataGridViewProject.DataSource = campaigns;

                // Clear existing selections
                if (dataGridViewProject.Rows.Count > 0)
                {
                    dataGridViewProject.ClearSelection();
                    dataGridViewProject.Rows[0].Selected = true;
                }
            }
            else
            {
                MessageBox.Show("No campaigns match the selected criteria.", "No Results");
                dataGridViewProject.DataSource = null;
            }
        }

    }
}