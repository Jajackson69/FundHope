namespace FundHope_Desktop_
{
    partial class Manage_Users_Form
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.labelTitle = new System.Windows.Forms.Label();
            this.dataGridViewUsers = new System.Windows.Forms.DataGridView();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.SearchButton = new System.Windows.Forms.Button();
            this.buttonEditUser = new System.Windows.Forms.Button();
            this.buttonDeleteUser = new System.Windows.Forms.Button();
            this.groupBox = new System.Windows.Forms.GroupBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.TotalFundsRaisedValue = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.listViewAnnouncements = new System.Windows.Forms.ListView();
            this.panel1 = new System.Windows.Forms.Panel();
            this.ProjectsCreatedNumber = new System.Windows.Forms.Label();
            this.labelTotalFunds = new System.Windows.Forms.Label();
            this.labelAnnouncements = new System.Windows.Forms.Label();
            this.labelCampaignsCreated = new System.Windows.Forms.Label();
            this.buttonAddUser = new System.Windows.Forms.Button();
            this.buttonFilter = new System.Windows.Forms.Button();
            this.labelCampaigns = new System.Windows.Forms.Label();
            this.labelFundsRaised = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUsers)).BeginInit();
            this.groupBox.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.Location = new System.Drawing.Point(12, 9);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(480, 79);
            this.labelTitle.TabIndex = 1;
            this.labelTitle.Text = "Manage Users";
            // 
            // dataGridViewUsers
            // 
            this.dataGridViewUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewUsers.Location = new System.Drawing.Point(26, 113);
            this.dataGridViewUsers.Name = "dataGridViewUsers";
            this.dataGridViewUsers.RowHeadersWidth = 82;
            this.dataGridViewUsers.RowTemplate.Height = 33;
            this.dataGridViewUsers.Size = new System.Drawing.Size(2040, 499);
            this.dataGridViewUsers.TabIndex = 2;
            this.dataGridViewUsers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewUsers_CellClick);
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Location = new System.Drawing.Point(1744, 12);
            this.textBoxSearch.Multiline = true;
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(311, 56);
            this.textBoxSearch.TabIndex = 3;
            // 
            // SearchButton
            // 
            this.SearchButton.Location = new System.Drawing.Point(1744, 78);
            this.SearchButton.Name = "SearchButton";
            this.SearchButton.Size = new System.Drawing.Size(311, 29);
            this.SearchButton.TabIndex = 4;
            this.SearchButton.Text = "Search";
            this.SearchButton.UseVisualStyleBackColor = true;
            // 
            // buttonEditUser
            // 
            this.buttonEditUser.Location = new System.Drawing.Point(427, 656);
            this.buttonEditUser.Name = "buttonEditUser";
            this.buttonEditUser.Size = new System.Drawing.Size(297, 108);
            this.buttonEditUser.TabIndex = 6;
            this.buttonEditUser.Text = "Edit User";
            this.buttonEditUser.UseVisualStyleBackColor = true;
            this.buttonEditUser.Click += new System.EventHandler(this.buttonEditUser_Click);
            // 
            // buttonDeleteUser
            // 
            this.buttonDeleteUser.Location = new System.Drawing.Point(790, 656);
            this.buttonDeleteUser.Name = "buttonDeleteUser";
            this.buttonDeleteUser.Size = new System.Drawing.Size(297, 108);
            this.buttonDeleteUser.TabIndex = 7;
            this.buttonDeleteUser.Text = "Delete User";
            this.buttonDeleteUser.UseVisualStyleBackColor = true;
            this.buttonDeleteUser.Click += new System.EventHandler(this.buttonDeleteUser_Click);
            // 
            // groupBox
            // 
            this.groupBox.Controls.Add(this.panel4);
            this.groupBox.Controls.Add(this.panel3);
            this.groupBox.Controls.Add(this.panel1);
            this.groupBox.Controls.Add(this.labelTotalFunds);
            this.groupBox.Controls.Add(this.labelAnnouncements);
            this.groupBox.Controls.Add(this.labelCampaignsCreated);
            this.groupBox.Location = new System.Drawing.Point(52, 815);
            this.groupBox.Name = "groupBox";
            this.groupBox.Size = new System.Drawing.Size(1976, 447);
            this.groupBox.TabIndex = 13;
            this.groupBox.TabStop = false;
            this.groupBox.Text = "groupBox1";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel4.Controls.Add(this.labelFundsRaised);
            this.panel4.Controls.Add(this.TotalFundsRaisedValue);
            this.panel4.Location = new System.Drawing.Point(1653, 165);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(294, 176);
            this.panel4.TabIndex = 5;
            // 
            // TotalFundsRaisedValue
            // 
            this.TotalFundsRaisedValue.AutoSize = true;
            this.TotalFundsRaisedValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalFundsRaisedValue.Location = new System.Drawing.Point(96, 63);
            this.TotalFundsRaisedValue.Name = "TotalFundsRaisedValue";
            this.TotalFundsRaisedValue.Size = new System.Drawing.Size(0, 51);
            this.TotalFundsRaisedValue.TabIndex = 20;
            this.TotalFundsRaisedValue.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel3.Controls.Add(this.listViewAnnouncements);
            this.panel3.Location = new System.Drawing.Point(316, 165);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1262, 268);
            this.panel3.TabIndex = 5;
            // 
            // listViewAnnouncements
            // 
            this.listViewAnnouncements.HideSelection = false;
            this.listViewAnnouncements.Location = new System.Drawing.Point(3, 3);
            this.listViewAnnouncements.Name = "listViewAnnouncements";
            this.listViewAnnouncements.Size = new System.Drawing.Size(1256, 262);
            this.listViewAnnouncements.TabIndex = 0;
            this.listViewAnnouncements.UseCompatibleStateImageBehavior = false;
            this.listViewAnnouncements.View = System.Windows.Forms.View.List;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel1.Controls.Add(this.labelCampaigns);
            this.panel1.Controls.Add(this.ProjectsCreatedNumber);
            this.panel1.Location = new System.Drawing.Point(52, 165);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 176);
            this.panel1.TabIndex = 4;
            // 
            // ProjectsCreatedNumber
            // 
            this.ProjectsCreatedNumber.AutoSize = true;
            this.ProjectsCreatedNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProjectsCreatedNumber.Location = new System.Drawing.Point(77, 63);
            this.ProjectsCreatedNumber.Name = "ProjectsCreatedNumber";
            this.ProjectsCreatedNumber.Size = new System.Drawing.Size(0, 51);
            this.ProjectsCreatedNumber.TabIndex = 18;
            this.ProjectsCreatedNumber.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // labelTotalFunds
            // 
            this.labelTotalFunds.AutoSize = true;
            this.labelTotalFunds.Location = new System.Drawing.Point(1702, 100);
            this.labelTotalFunds.Name = "labelTotalFunds";
            this.labelTotalFunds.Size = new System.Drawing.Size(205, 25);
            this.labelTotalFunds.TabIndex = 3;
            this.labelTotalFunds.Text = "Total Funds Raised:";
            // 
            // labelAnnouncements
            // 
            this.labelAnnouncements.AutoSize = true;
            this.labelAnnouncements.Location = new System.Drawing.Point(862, 100);
            this.labelAnnouncements.Name = "labelAnnouncements";
            this.labelAnnouncements.Size = new System.Drawing.Size(158, 25);
            this.labelAnnouncements.TabIndex = 1;
            this.labelAnnouncements.Text = "List of projects:";
            // 
            // labelCampaignsCreated
            // 
            this.labelCampaignsCreated.AutoSize = true;
            this.labelCampaignsCreated.Location = new System.Drawing.Point(62, 100);
            this.labelCampaignsCreated.Name = "labelCampaignsCreated";
            this.labelCampaignsCreated.Size = new System.Drawing.Size(208, 25);
            this.labelCampaignsCreated.TabIndex = 0;
            this.labelCampaignsCreated.Text = "Campaigns Created:";
            // 
            // buttonAddUser
            // 
            this.buttonAddUser.Location = new System.Drawing.Point(62, 656);
            this.buttonAddUser.Name = "buttonAddUser";
            this.buttonAddUser.Size = new System.Drawing.Size(297, 108);
            this.buttonAddUser.TabIndex = 5;
            this.buttonAddUser.Text = "Add User";
            this.buttonAddUser.UseVisualStyleBackColor = true;
            this.buttonAddUser.Click += new System.EventHandler(this.buttonAddUser_Click);
            // 
            // buttonFilter
            // 
            this.buttonFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonFilter.Location = new System.Drawing.Point(1347, 628);
            this.buttonFilter.Name = "buttonFilter";
            this.buttonFilter.Size = new System.Drawing.Size(568, 136);
            this.buttonFilter.TabIndex = 14;
            this.buttonFilter.Text = "Switch to Deleted Users";
            this.buttonFilter.UseVisualStyleBackColor = true;
            this.buttonFilter.Click += new System.EventHandler(this.buttonFilter_Click);
            // 
            // labelCampaigns
            // 
            this.labelCampaigns.AutoSize = true;
            this.labelCampaigns.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCampaigns.Location = new System.Drawing.Point(32, 75);
            this.labelCampaigns.Name = "labelCampaigns";
            this.labelCampaigns.Size = new System.Drawing.Size(0, 51);
            this.labelCampaigns.TabIndex = 19;
            // 
            // labelFundsRaised
            // 
            this.labelFundsRaised.AutoSize = true;
            this.labelFundsRaised.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelFundsRaised.Location = new System.Drawing.Point(81, 63);
            this.labelFundsRaised.Name = "labelFundsRaised";
            this.labelFundsRaised.Size = new System.Drawing.Size(0, 51);
            this.labelFundsRaised.TabIndex = 20;
            // 
            // Manage_Users_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2078, 1283);
            this.Controls.Add(this.buttonFilter);
            this.Controls.Add(this.groupBox);
            this.Controls.Add(this.buttonDeleteUser);
            this.Controls.Add(this.buttonEditUser);
            this.Controls.Add(this.buttonAddUser);
            this.Controls.Add(this.SearchButton);
            this.Controls.Add(this.textBoxSearch);
            this.Controls.Add(this.dataGridViewUsers);
            this.Controls.Add(this.labelTitle);
            this.Name = "Manage_Users_Form";
            this.Text = "ManageUsersForm";
            this.Load += new System.EventHandler(this.Manage_Users_Form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUsers)).EndInit();
            this.groupBox.ResumeLayout(false);
            this.groupBox.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.DataGridView dataGridViewUsers;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.Button SearchButton;
        private System.Windows.Forms.Button buttonEditUser;
        private System.Windows.Forms.Button buttonDeleteUser;
        private System.Windows.Forms.GroupBox groupBox;
        private System.Windows.Forms.Label labelTotalFunds;
        private System.Windows.Forms.Label labelAnnouncements;
        private System.Windows.Forms.Label labelCampaignsCreated;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label ProjectsCreatedNumber;
        private System.Windows.Forms.Label TotalFundsRaisedValue;
        private System.Windows.Forms.ListView listViewAnnouncements;
        private System.Windows.Forms.Button buttonAddUser;
        private System.Windows.Forms.Button buttonFilter;
        private System.Windows.Forms.Label labelFundsRaised;
        private System.Windows.Forms.Label labelCampaigns;
    }
}