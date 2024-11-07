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
    public partial class AdminDashboardForm : Form
    {
        public AdminDashboardForm()
        {
            InitializeComponent();
        }

        private void buttonViewReports_Click(object sender, EventArgs e)
        {
            Reports_and_Analytics_Form reports_And_Analytics_Form = new Reports_and_Analytics_Form();
            reports_And_Analytics_Form.Show();
        }

        private void NotifNumberLabel_Click(object sender, EventArgs e)
        {

        }

        private void AdminDashboardForm_Load(object sender, EventArgs e)
        {
            
        }

        private void buttonManageProjects_Click(object sender, EventArgs e)
        {
            Manage_Projects_Form manage_Projects_Form = new Manage_Projects_Form();
            manage_Projects_Form.Show();
        }

        private void buttonManageUsers_Click(object sender, EventArgs e)
        {
            Manage_Users_Form manage_Users_Forms = new Manage_Users_Form();
            manage_Users_Forms.Show();
        }
    }
}
