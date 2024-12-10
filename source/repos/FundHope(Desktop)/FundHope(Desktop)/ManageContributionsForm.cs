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
    public partial class Manage_Contributions_Form : Form
    {
        public Manage_Contributions_Form()
        {
            InitializeComponent();
        }

        private void Manage_Contributions_Form_Load(object sender, EventArgs e)
        {

        }

        private void buttonViewPayments_Click(object sender, EventArgs e)
        {
            //var selectedCampaign = listBoxCampaigns.SelectedItem as Campaign;
            //if (selectedCampaign != null)
            {
                // Get start date from MonthCalendar
                DateTime startDate = monthCalendar.SelectionStart.Date;

                // Set end date based on selected time range
                DateTime endDate = startDate;

                if (radioButtonWeekly.Checked)
                {
                    endDate = startDate.AddDays(7);
                }
                else if (radioButtonMonthly.Checked)
                {
                    endDate = startDate.AddMonths(1);
                }
                else if (radioButtonYearly.Checked)
                {
                    endDate = startDate.AddYears(1);
                }

                // Get payments for the selected campaign and time range
                //var totalPayments = _paymentService.GetPaymentsForCampaign(selectedCampaign.Id, startDate, endDate);
                //labelTotalPayments.Text = $"Total Payments: {totalPayments:C}";
            }
        }
    }
}
