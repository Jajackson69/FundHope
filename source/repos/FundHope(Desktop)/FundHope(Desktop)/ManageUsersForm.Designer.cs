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
            this.UserID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Username = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Email = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DateJoined = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.SearchButton = new System.Windows.Forms.Button();
            this.buttonAddUser = new System.Windows.Forms.Button();
            this.buttonEditUser = new System.Windows.Forms.Button();
            this.buttonDeleteUser = new System.Windows.Forms.Button();
            this.buttonStatus = new System.Windows.Forms.Button();
            this.radioButtonOther = new System.Windows.Forms.RadioButton();
            this.radioButtonActive = new System.Windows.Forms.RadioButton();
            this.radioButtonInactive = new System.Windows.Forms.RadioButton();
            this.groupBox = new System.Windows.Forms.GroupBox();
            this.labelProjectsCreated = new System.Windows.Forms.Label();
            this.labelAnnouncements = new System.Windows.Forms.Label();
            this.labelTotalFunds = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.ProjectsCreatedNumber = new System.Windows.Forms.Label();
            this.listViewAnnouncements = new System.Windows.Forms.ListView();
            this.TotalFundsRaisedValue = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUsers)).BeginInit();
            this.groupBox.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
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
            this.dataGridViewUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewUsers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.UserID,
            this.Username,
            this.Email,
            this.Status,
            this.DateJoined});
            this.dataGridViewUsers.Location = new System.Drawing.Point(26, 113);
            this.dataGridViewUsers.Name = "dataGridViewUsers";
            this.dataGridViewUsers.RowHeadersWidth = 82;
            this.dataGridViewUsers.RowTemplate.Height = 33;
            this.dataGridViewUsers.Size = new System.Drawing.Size(2040, 499);
            this.dataGridViewUsers.TabIndex = 2;
            // 
            // UserID
            // 
            this.UserID.HeaderText = "UserID";
            this.UserID.MinimumWidth = 10;
            this.UserID.Name = "UserID";
            this.UserID.ReadOnly = true;
            this.UserID.Width = 200;
            // 
            // Username
            // 
            this.Username.HeaderText = "Username";
            this.Username.MinimumWidth = 10;
            this.Username.Name = "Username";
            this.Username.ReadOnly = true;
            this.Username.Width = 200;
            // 
            // Email
            // 
            this.Email.HeaderText = "Email";
            this.Email.MinimumWidth = 10;
            this.Email.Name = "Email";
            this.Email.Width = 200;
            // 
            // Status
            // 
            this.Status.HeaderText = "Status";
            this.Status.MinimumWidth = 10;
            this.Status.Name = "Status";
            this.Status.Width = 200;
            // 
            // DateJoined
            // 
            this.DateJoined.HeaderText = "Date Joined";
            this.DateJoined.MinimumWidth = 10;
            this.DateJoined.Name = "DateJoined";
            this.DateJoined.Width = 200;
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
            // buttonAddUser
            // 
            this.buttonAddUser.Location = new System.Drawing.Point(62, 656);
            this.buttonAddUser.Name = "buttonAddUser";
            this.buttonAddUser.Size = new System.Drawing.Size(297, 108);
            this.buttonAddUser.TabIndex = 5;
            this.buttonAddUser.Text = "Add User";
            this.buttonAddUser.UseVisualStyleBackColor = true;
            // 
            // buttonEditUser
            // 
            this.buttonEditUser.Location = new System.Drawing.Point(427, 656);
            this.buttonEditUser.Name = "buttonEditUser";
            this.buttonEditUser.Size = new System.Drawing.Size(297, 108);
            this.buttonEditUser.TabIndex = 6;
            this.buttonEditUser.Text = "Edit User";
            this.buttonEditUser.UseVisualStyleBackColor = true;
            // 
            // buttonDeleteUser
            // 
            this.buttonDeleteUser.Location = new System.Drawing.Point(790, 656);
            this.buttonDeleteUser.Name = "buttonDeleteUser";
            this.buttonDeleteUser.Size = new System.Drawing.Size(297, 108);
            this.buttonDeleteUser.TabIndex = 7;
            this.buttonDeleteUser.Text = "Delete User";
            this.buttonDeleteUser.UseVisualStyleBackColor = true;
            // 
            // buttonStatus
            // 
            this.buttonStatus.Location = new System.Drawing.Point(1151, 656);
            this.buttonStatus.Name = "buttonStatus";
            this.buttonStatus.Size = new System.Drawing.Size(297, 108);
            this.buttonStatus.TabIndex = 8;
            this.buttonStatus.Text = "Quick Status Change";
            this.buttonStatus.UseVisualStyleBackColor = true;
            // 
            // radioButtonOther
            // 
            this.radioButtonOther.AutoSize = true;
            this.radioButtonOther.Location = new System.Drawing.Point(1493, 696);
            this.radioButtonOther.Name = "radioButtonOther";
            this.radioButtonOther.Size = new System.Drawing.Size(96, 29);
            this.radioButtonOther.TabIndex = 10;
            this.radioButtonOther.TabStop = true;
            this.radioButtonOther.Text = "Other";
            this.radioButtonOther.UseVisualStyleBackColor = true;
            // 
            // radioButtonActive
            // 
            this.radioButtonActive.AutoSize = true;
            this.radioButtonActive.Location = new System.Drawing.Point(1493, 735);
            this.radioButtonActive.Name = "radioButtonActive";
            this.radioButtonActive.Size = new System.Drawing.Size(102, 29);
            this.radioButtonActive.TabIndex = 11;
            this.radioButtonActive.TabStop = true;
            this.radioButtonActive.Text = "Active";
            this.radioButtonActive.UseVisualStyleBackColor = true;
            // 
            // radioButtonInactive
            // 
            this.radioButtonInactive.AutoSize = true;
            this.radioButtonInactive.Location = new System.Drawing.Point(1493, 661);
            this.radioButtonInactive.Name = "radioButtonInactive";
            this.radioButtonInactive.Size = new System.Drawing.Size(117, 29);
            this.radioButtonInactive.TabIndex = 12;
            this.radioButtonInactive.TabStop = true;
            this.radioButtonInactive.Text = "Inactive";
            this.radioButtonInactive.UseVisualStyleBackColor = true;
            // 
            // groupBox
            // 
            this.groupBox.Controls.Add(this.panel4);
            this.groupBox.Controls.Add(this.panel3);
            this.groupBox.Controls.Add(this.panel1);
            this.groupBox.Controls.Add(this.labelTotalFunds);
            this.groupBox.Controls.Add(this.labelAnnouncements);
            this.groupBox.Controls.Add(this.labelProjectsCreated);
            this.groupBox.Location = new System.Drawing.Point(52, 815);
            this.groupBox.Name = "groupBox";
            this.groupBox.Size = new System.Drawing.Size(1976, 447);
            this.groupBox.TabIndex = 13;
            this.groupBox.TabStop = false;
            this.groupBox.Text = "groupBox1";
            // 
            // labelProjectsCreated
            // 
            this.labelProjectsCreated.AutoSize = true;
            this.labelProjectsCreated.Location = new System.Drawing.Point(62, 100);
            this.labelProjectsCreated.Name = "labelProjectsCreated";
            this.labelProjectsCreated.Size = new System.Drawing.Size(178, 25);
            this.labelProjectsCreated.TabIndex = 0;
            this.labelProjectsCreated.Text = "Projects Created:";
            // 
            // labelAnnouncements
            // 
            this.labelAnnouncements.AutoSize = true;
            this.labelAnnouncements.Location = new System.Drawing.Point(862, 100);
            this.labelAnnouncements.Name = "labelAnnouncements";
            this.labelAnnouncements.Size = new System.Drawing.Size(173, 25);
            this.labelAnnouncements.TabIndex = 1;
            this.labelAnnouncements.Text = "Announcements:";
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
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel1.Controls.Add(this.ProjectsCreatedNumber);
            this.panel1.Location = new System.Drawing.Point(52, 165);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 176);
            this.panel1.TabIndex = 4;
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
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel4.Controls.Add(this.TotalFundsRaisedValue);
            this.panel4.Location = new System.Drawing.Point(1653, 165);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(294, 176);
            this.panel4.TabIndex = 5;
            // 
            // ProjectsCreatedNumber
            // 
            this.ProjectsCreatedNumber.AutoSize = true;
            this.ProjectsCreatedNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ProjectsCreatedNumber.Location = new System.Drawing.Point(77, 63);
            this.ProjectsCreatedNumber.Name = "ProjectsCreatedNumber";
            this.ProjectsCreatedNumber.Size = new System.Drawing.Size(47, 51);
            this.ProjectsCreatedNumber.TabIndex = 18;
            this.ProjectsCreatedNumber.Text = "1";
            this.ProjectsCreatedNumber.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // listViewAnnouncements
            // 
            this.listViewAnnouncements.HideSelection = false;
            this.listViewAnnouncements.Location = new System.Drawing.Point(3, 3);
            this.listViewAnnouncements.Name = "listViewAnnouncements";
            this.listViewAnnouncements.Size = new System.Drawing.Size(1256, 262);
            this.listViewAnnouncements.TabIndex = 0;
            this.listViewAnnouncements.UseCompatibleStateImageBehavior = false;
            // 
            // TotalFundsRaisedValue
            // 
            this.TotalFundsRaisedValue.AutoSize = true;
            this.TotalFundsRaisedValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalFundsRaisedValue.Location = new System.Drawing.Point(96, 63);
            this.TotalFundsRaisedValue.Name = "TotalFundsRaisedValue";
            this.TotalFundsRaisedValue.Size = new System.Drawing.Size(97, 51);
            this.TotalFundsRaisedValue.TabIndex = 20;
            this.TotalFundsRaisedValue.Text = "100";
            this.TotalFundsRaisedValue.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // Manage_Users_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2078, 1283);
            this.Controls.Add(this.groupBox);
            this.Controls.Add(this.radioButtonInactive);
            this.Controls.Add(this.radioButtonActive);
            this.Controls.Add(this.radioButtonOther);
            this.Controls.Add(this.buttonStatus);
            this.Controls.Add(this.buttonDeleteUser);
            this.Controls.Add(this.buttonEditUser);
            this.Controls.Add(this.buttonAddUser);
            this.Controls.Add(this.SearchButton);
            this.Controls.Add(this.textBoxSearch);
            this.Controls.Add(this.dataGridViewUsers);
            this.Controls.Add(this.labelTitle);
            this.Name = "Manage_Users_Form";
            this.Text = "ManageUsersForm";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUsers)).EndInit();
            this.groupBox.ResumeLayout(false);
            this.groupBox.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.DataGridView dataGridViewUsers;
        private System.Windows.Forms.DataGridViewTextBoxColumn UserID;
        private System.Windows.Forms.DataGridViewTextBoxColumn Username;
        private System.Windows.Forms.DataGridViewTextBoxColumn Email;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn DateJoined;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.Button SearchButton;
        private System.Windows.Forms.Button buttonAddUser;
        private System.Windows.Forms.Button buttonEditUser;
        private System.Windows.Forms.Button buttonDeleteUser;
        private System.Windows.Forms.Button buttonStatus;
        private System.Windows.Forms.RadioButton radioButtonOther;
        private System.Windows.Forms.RadioButton radioButtonActive;
        private System.Windows.Forms.RadioButton radioButtonInactive;
        private System.Windows.Forms.GroupBox groupBox;
        private System.Windows.Forms.Label labelTotalFunds;
        private System.Windows.Forms.Label labelAnnouncements;
        private System.Windows.Forms.Label labelProjectsCreated;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label ProjectsCreatedNumber;
        private System.Windows.Forms.Label TotalFundsRaisedValue;
        private System.Windows.Forms.ListView listViewAnnouncements;
    }
}