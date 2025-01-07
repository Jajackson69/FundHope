using FundHopeBLL.CampaignManagement;
using FundHopeShared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms.DataVisualization.Charting;
using System.Windows.Forms;
using System.Drawing;

namespace FundHope_Desktop_
{
    public partial class Manage_Contributions_Form : Form
    {
        private readonly ICampaignManagementService _campaignManagementService;
        public Manage_Contributions_Form(ICampaignManagementService campaignManagementService)
        {
            InitializeComponent();
            _campaignManagementService = campaignManagementService;

        }

        private void Manage_Contributions_Form_Load(object sender, EventArgs e)
        {
            monthCalendarStart.MaxSelectionCount = 1; 
            monthCalendarEnd.MaxSelectionCount = 1;   
            listBoxCampaigns.Items.Clear();
            monthCalendarStart.SelectionStart = DateTime.Now;
            monthCalendarEnd.SelectionStart = DateTime.Now; 
            LoadCampaigns();
        }

        private void LoadCampaigns()
        {
            try
            {
                var campaigns = _campaignManagementService.GetAllCampaigns();

                listBoxCampaigns.Items.Clear();
                foreach (DataRow row in campaigns.Rows)
                {
                    listBoxCampaigns.Items.Add(new ListBoxItem
                    {
                        Text = row["Title"].ToString(),
                        Value = Convert.ToInt32(row["Id"])
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load campaigns: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool isTitleSet = false;
        private void buttonViewPayments_Click(object sender, EventArgs e)
    {
        if (listBoxCampaigns.SelectedItem is ListBoxItem selectedCampaign)
        {
            int campaignId = selectedCampaign.Value; // campaign id
            DateTime startDate = monthCalendarStart.SelectionStart;
            DateTime endDate = monthCalendarEnd.SelectionEnd;
            chartStatistics.Titles.Clear();
                // Set the X-axis title and move it closer to the end
                chartStatistics.ChartAreas[0].AxisX.Title = "Date";
                chartStatistics.ChartAreas[0].AxisX.TitleFont = new Font("Arial", 10, FontStyle.Bold);
                chartStatistics.ChartAreas[0].AxisX.TitleAlignment = StringAlignment.Far; // right-align the title

                // Set the Y-axis title and move it closer to the end
                chartStatistics.ChartAreas[0].AxisY.Title = "Amount (€)";
                chartStatistics.ChartAreas[0].AxisY.TitleFont = new Font("Arial", 10, FontStyle.Bold);
                chartStatistics.ChartAreas[0].AxisY.TitleAlignment = StringAlignment.Far; // top-align the title
                endDate = endDate.AddHours(23).AddMinutes(59).AddSeconds(59); // adjusted end date to get whole day

                try
            {
                // method to get campaigns and date range
                DataTable contributions = _campaignManagementService.GetPaymentsByCampaignAndDateRange(campaignId, startDate, endDate);
                // clear
                listBoxPayments.Items.Clear();
                chartStatistics.Series.Clear();

                if (contributions.Rows.Count > 0)
                {
                    // step 1 to calculate analytics
                    decimal totalContributed = contributions.AsEnumerable().Sum(row => row.Field<decimal>("Amount")); //converts to enumerable to be used in rows
                    int totalContributions = contributions.Rows.Count;
                    DateTime firstContribution = contributions.AsEnumerable().Min(row => row.Field<DateTime>("ContributionDate"));
                    DateTime lastContribution = contributions.AsEnumerable().Max(row => row.Field<DateTime>("ContributionDate"));

                    // display
                    listBoxPayments.Items.Add($"Total Contributed: {totalContributed:N2}€");
                    listBoxPayments.Items.Add($"Total Contributions: {totalContributions}");
                    listBoxPayments.Items.Add($"First Contribution: {firstContribution.ToShortDateString() ?? "N/A"}");
                    listBoxPayments.Items.Add($"Last Contribution: {lastContribution.ToShortDateString() ?? "N/A"}");

                        // step 2 chart data
                        var dateRange = new List<DateTime>();
                        for (var date = startDate.Date; date <= endDate.Date; date = date.AddDays(1))
                        {dateRange.Add(date);}

                        var aggregatedContributions = new Dictionary<DateTime, decimal>(); //groups data by date, amount

                        foreach (DataRow row in contributions.Rows)
                        {
                            var contributionDate = row.Field<DateTime>("ContributionDate").Date; //key date
                            var amount = row.Field<decimal>("Amount"); //value total cash

                            if (aggregatedContributions.ContainsKey(contributionDate))
                            {aggregatedContributions[contributionDate] += amount;}
                            
                            else
                            {aggregatedContributions[contributionDate] = amount;}
                        }

                        // step 3 populate chart
                        var series = new Series("Contributions")
                        {
                            ChartType = SeriesChartType.Column,
                            BorderWidth = 3,
                            XValueType = ChartValueType.DateTime,
                            YValueType = ChartValueType.Double
                        };

                        foreach (var date in dateRange)
                        {
                            double totalAmount;
                            if (aggregatedContributions.TryGetValue(date.Date, out var amount))
                            {totalAmount = (double)amount;}
                            else
                            {totalAmount = 0;}
                            series.Points.AddXY(date, totalAmount);
                        }

                    string title = $"{selectedCampaign.Text} graph From {startDate:MM/dd/yyyy} to {endDate:MM/dd/yyyy}";
                    chartStatistics.Series.Add(series);
                        chartStatistics.Titles.Add(title);
                        chartStatistics.ChartAreas[0].AxisX.LabelStyle.Format = "MM/dd/yyyy";
                    chartStatistics.ChartAreas[0].AxisX.IntervalType = DateTimeIntervalType.Days;
                    chartStatistics.ChartAreas[0].AxisY.LabelStyle.Format = "{0:N2}";
                    chartStatistics.Invalidate(); // Refresh the chart

                    
                }
                else
                {
                    listBoxPayments.Items.Add("No contributions found for the selected range.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load contributions: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        else
        {
            MessageBox.Show("Please select a campaign first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }


        private void radioButtonWeekly_Click(object sender, EventArgs e)
        {
            DateTime endDate = monthCalendarEnd.SelectionStart;
            monthCalendarEnd.SetSelectionRange(endDate, endDate.AddDays(7));
        }

        private void radioButtonMonthly_Click(object sender, EventArgs e)
        {
            DateTime endDate = monthCalendarEnd.SelectionStart;
            monthCalendarEnd.SetSelectionRange(endDate, endDate.AddMonths(1));
        }

        private void radioButtonYearly_Click(object sender, EventArgs e)
        {
            DateTime endDate = monthCalendarEnd.SelectionStart;
            monthCalendarEnd.SetSelectionRange(endDate, endDate.AddYears(1));
        }
    }
}
