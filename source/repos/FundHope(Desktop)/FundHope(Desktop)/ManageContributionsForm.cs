using FundHopeBLL.Campaign;
using FundHopeDAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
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
            monthCalendar.MaxSelectionCount = 1;

            listBoxCampaigns.Items.Clear(); 

            monthCalendar.SelectionStart = DateTime.Now;
        }
        
        private void buttonViewPayments_Click(object sender, EventArgs e)
        {
            
        }

        private void radioButtonWeekly_Click(object sender, EventArgs e)
        {
            DateTime startDate = monthCalendar.SelectionStart;
            monthCalendar.SetSelectionRange(startDate, startDate.AddDays(7));
        }

        private void radioButtonMonthly_Click(object sender, EventArgs e)
        {
            DateTime startDate = monthCalendar.SelectionStart;
            monthCalendar.SetSelectionRange(startDate, startDate.AddMonths(1));
        }

        private void radioButtonYearly_Click(object sender, EventArgs e)
        {
            DateTime startDate = monthCalendar.SelectionStart;
            monthCalendar.SetSelectionRange(startDate, startDate.AddYears(1));
        }
    }
}
