namespace FundHope_Desktop_
{
    partial class Manage_Projects_Form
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
            this.dataGridViewProject = new System.Windows.Forms.DataGridView();
            this.ProjectID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProjectName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Creator = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FundingGoal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.FundsRaised = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CreationDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SearchButton = new System.Windows.Forms.Button();
            this.textBoxSearch = new System.Windows.Forms.TextBox();
            this.buttonReactivateProject = new System.Windows.Forms.Button();
            this.buttonDisableProject = new System.Windows.Forms.Button();
            this.buttonApproveProject = new System.Windows.Forms.Button();
            this.comboBoxStatus = new System.Windows.Forms.ComboBox();
            this.groupBoxInfo = new System.Windows.Forms.GroupBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelCreatorDetails = new System.Windows.Forms.Label();
            this.labelFundingDetails = new System.Windows.Forms.Label();
            this.labelProjectDescription = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.labelName = new System.Windows.Forms.Label();
            this.textBoxDescription = new System.Windows.Forms.TextBox();
            this.labelEmail = new System.Windows.Forms.Label();
            this.textBoxEmail = new System.Windows.Forms.TextBox();
            this.labelFundingGoal = new System.Windows.Forms.Label();
            this.labelFundsRaised = new System.Windows.Forms.Label();
            this.labelCreatedSince = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.labelStatus = new System.Windows.Forms.Label();
            this.StatusValue = new System.Windows.Forms.Label();
            this.textBoxReason = new System.Windows.Forms.TextBox();
            this.buttonDeleteProject = new System.Windows.Forms.Button();
            this.FundsRaisedValue = new System.Windows.Forms.Label();
            this.FundingGoalValue = new System.Windows.Forms.Label();
            this.labelPhone = new System.Windows.Forms.Label();
            this.textBoxPhone = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProject)).BeginInit();
            this.groupBoxInfo.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel6.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.Location = new System.Drawing.Point(12, 9);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(549, 79);
            this.labelTitle.TabIndex = 2;
            this.labelTitle.Text = "Manage Projects";
            // 
            // dataGridViewProject
            // 
            this.dataGridViewProject.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewProject.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ProjectID,
            this.ProjectName,
            this.Creator,
            this.FundingGoal,
            this.FundsRaised,
            this.Status,
            this.CreationDate});
            this.dataGridViewProject.Location = new System.Drawing.Point(12, 113);
            this.dataGridViewProject.Name = "dataGridViewProject";
            this.dataGridViewProject.RowHeadersWidth = 82;
            this.dataGridViewProject.RowTemplate.Height = 33;
            this.dataGridViewProject.Size = new System.Drawing.Size(2040, 499);
            this.dataGridViewProject.TabIndex = 3;
            // 
            // ProjectID
            // 
            this.ProjectID.HeaderText = "Project ID";
            this.ProjectID.MinimumWidth = 10;
            this.ProjectID.Name = "ProjectID";
            this.ProjectID.ReadOnly = true;
            this.ProjectID.Width = 200;
            // 
            // ProjectName
            // 
            this.ProjectName.HeaderText = "Project Name\n";
            this.ProjectName.MinimumWidth = 10;
            this.ProjectName.Name = "ProjectName";
            this.ProjectName.ReadOnly = true;
            this.ProjectName.Width = 200;
            // 
            // Creator
            // 
            this.Creator.HeaderText = "Creator (Username)\n";
            this.Creator.MinimumWidth = 10;
            this.Creator.Name = "Creator";
            this.Creator.Width = 200;
            // 
            // FundingGoal
            // 
            this.FundingGoal.HeaderText = "Funding Goal\n";
            this.FundingGoal.MinimumWidth = 10;
            this.FundingGoal.Name = "FundingGoal";
            this.FundingGoal.Width = 200;
            // 
            // FundsRaised
            // 
            this.FundsRaised.HeaderText = "Funds Raised\n";
            this.FundsRaised.MinimumWidth = 10;
            this.FundsRaised.Name = "FundsRaised";
            this.FundsRaised.Width = 200;
            // 
            // Status
            // 
            this.Status.HeaderText = "Status";
            this.Status.MinimumWidth = 10;
            this.Status.Name = "Status";
            this.Status.Width = 200;
            // 
            // CreationDate
            // 
            this.CreationDate.HeaderText = "Creation Date\n";
            this.CreationDate.MinimumWidth = 10;
            this.CreationDate.Name = "CreationDate";
            this.CreationDate.Width = 200;
            // 
            // SearchButton
            // 
            this.SearchButton.Location = new System.Drawing.Point(1730, 713);
            this.SearchButton.Name = "SearchButton";
            this.SearchButton.Size = new System.Drawing.Size(311, 29);
            this.SearchButton.TabIndex = 6;
            this.SearchButton.Text = "Search";
            this.SearchButton.UseVisualStyleBackColor = true;
            // 
            // textBoxSearch
            // 
            this.textBoxSearch.Location = new System.Drawing.Point(1730, 647);
            this.textBoxSearch.Multiline = true;
            this.textBoxSearch.Name = "textBoxSearch";
            this.textBoxSearch.Size = new System.Drawing.Size(311, 56);
            this.textBoxSearch.TabIndex = 5;
            // 
            // buttonReactivateProject
            // 
            this.buttonReactivateProject.Location = new System.Drawing.Point(746, 647);
            this.buttonReactivateProject.Name = "buttonReactivateProject";
            this.buttonReactivateProject.Size = new System.Drawing.Size(297, 108);
            this.buttonReactivateProject.TabIndex = 11;
            this.buttonReactivateProject.Text = "Reactivate Project";
            this.buttonReactivateProject.UseVisualStyleBackColor = true;
            // 
            // buttonDisableProject
            // 
            this.buttonDisableProject.Location = new System.Drawing.Point(383, 647);
            this.buttonDisableProject.Name = "buttonDisableProject";
            this.buttonDisableProject.Size = new System.Drawing.Size(297, 108);
            this.buttonDisableProject.TabIndex = 10;
            this.buttonDisableProject.Text = "Disable Project";
            this.buttonDisableProject.UseVisualStyleBackColor = true;
            // 
            // buttonApproveProject
            // 
            this.buttonApproveProject.Location = new System.Drawing.Point(18, 647);
            this.buttonApproveProject.Name = "buttonApproveProject";
            this.buttonApproveProject.Size = new System.Drawing.Size(297, 108);
            this.buttonApproveProject.TabIndex = 9;
            this.buttonApproveProject.Text = "Approve Project";
            this.buttonApproveProject.UseVisualStyleBackColor = true;
            // 
            // comboBoxStatus
            // 
            this.comboBoxStatus.FormattingEnabled = true;
            this.comboBoxStatus.Location = new System.Drawing.Point(1545, 670);
            this.comboBoxStatus.Name = "comboBoxStatus";
            this.comboBoxStatus.Size = new System.Drawing.Size(121, 33);
            this.comboBoxStatus.TabIndex = 13;
            // 
            // groupBoxInfo
            // 
            this.groupBoxInfo.Controls.Add(this.labelStatus);
            this.groupBoxInfo.Controls.Add(this.panel4);
            this.groupBoxInfo.Controls.Add(this.panel3);
            this.groupBoxInfo.Controls.Add(this.panel2);
            this.groupBoxInfo.Controls.Add(this.panel1);
            this.groupBoxInfo.Controls.Add(this.labelCreatorDetails);
            this.groupBoxInfo.Controls.Add(this.labelFundingDetails);
            this.groupBoxInfo.Controls.Add(this.labelProjectDescription);
            this.groupBoxInfo.Location = new System.Drawing.Point(58, 840);
            this.groupBoxInfo.Name = "groupBoxInfo";
            this.groupBoxInfo.Size = new System.Drawing.Size(1994, 400);
            this.groupBoxInfo.TabIndex = 14;
            this.groupBoxInfo.TabStop = false;
            this.groupBoxInfo.Text = "More Info";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel2.Controls.Add(this.textBoxPhone);
            this.panel2.Controls.Add(this.labelPhone);
            this.panel2.Controls.Add(this.textBoxEmail);
            this.panel2.Controls.Add(this.labelEmail);
            this.panel2.Controls.Add(this.labelName);
            this.panel2.Controls.Add(this.textBoxName);
            this.panel2.Location = new System.Drawing.Point(506, 128);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(479, 261);
            this.panel2.TabIndex = 5;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel1.Controls.Add(this.textBoxDescription);
            this.panel1.Location = new System.Drawing.Point(6, 128);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(479, 261);
            this.panel1.TabIndex = 4;
            // 
            // labelCreatorDetails
            // 
            this.labelCreatorDetails.AutoSize = true;
            this.labelCreatorDetails.Location = new System.Drawing.Point(658, 81);
            this.labelCreatorDetails.Name = "labelCreatorDetails";
            this.labelCreatorDetails.Size = new System.Drawing.Size(155, 25);
            this.labelCreatorDetails.TabIndex = 2;
            this.labelCreatorDetails.Text = "Creator Details";
            // 
            // labelFundingDetails
            // 
            this.labelFundingDetails.AutoSize = true;
            this.labelFundingDetails.Location = new System.Drawing.Point(1167, 81);
            this.labelFundingDetails.Name = "labelFundingDetails";
            this.labelFundingDetails.Size = new System.Drawing.Size(141, 25);
            this.labelFundingDetails.TabIndex = 1;
            this.labelFundingDetails.Text = "Funding Goal";
            // 
            // labelProjectDescription
            // 
            this.labelProjectDescription.AutoSize = true;
            this.labelProjectDescription.Location = new System.Drawing.Point(139, 81);
            this.labelProjectDescription.Name = "labelProjectDescription";
            this.labelProjectDescription.Size = new System.Drawing.Size(193, 25);
            this.labelProjectDescription.TabIndex = 0;
            this.labelProjectDescription.Text = "Project Description";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel3.Controls.Add(this.panel6);
            this.panel3.Controls.Add(this.panel5);
            this.panel3.Controls.Add(this.labelCreatedSince);
            this.panel3.Controls.Add(this.labelFundsRaised);
            this.panel3.Controls.Add(this.labelFundingGoal);
            this.panel3.Location = new System.Drawing.Point(1006, 128);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(479, 261);
            this.panel3.TabIndex = 6;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel4.Controls.Add(this.textBoxReason);
            this.panel4.Controls.Add(this.StatusValue);
            this.panel4.Location = new System.Drawing.Point(1504, 128);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(479, 261);
            this.panel4.TabIndex = 7;
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(182, 25);
            this.textBoxName.Multiline = true;
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.ReadOnly = true;
            this.textBoxName.Size = new System.Drawing.Size(268, 39);
            this.textBoxName.TabIndex = 0;
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelName.Location = new System.Drawing.Point(12, 33);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(86, 31);
            this.labelName.TabIndex = 8;
            this.labelName.Text = "Name";
            // 
            // textBoxDescription
            // 
            this.textBoxDescription.Location = new System.Drawing.Point(3, 3);
            this.textBoxDescription.Multiline = true;
            this.textBoxDescription.Name = "textBoxDescription";
            this.textBoxDescription.ReadOnly = true;
            this.textBoxDescription.Size = new System.Drawing.Size(473, 255);
            this.textBoxDescription.TabIndex = 9;
            // 
            // labelEmail
            // 
            this.labelEmail.AutoSize = true;
            this.labelEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEmail.Location = new System.Drawing.Point(12, 93);
            this.labelEmail.Name = "labelEmail";
            this.labelEmail.Size = new System.Drawing.Size(81, 31);
            this.labelEmail.TabIndex = 9;
            this.labelEmail.Text = "Email";
            // 
            // textBoxEmail
            // 
            this.textBoxEmail.Location = new System.Drawing.Point(182, 85);
            this.textBoxEmail.Multiline = true;
            this.textBoxEmail.Name = "textBoxEmail";
            this.textBoxEmail.ReadOnly = true;
            this.textBoxEmail.Size = new System.Drawing.Size(268, 39);
            this.textBoxEmail.TabIndex = 10;
            // 
            // labelFundingGoal
            // 
            this.labelFundingGoal.AutoSize = true;
            this.labelFundingGoal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelFundingGoal.Location = new System.Drawing.Point(32, 137);
            this.labelFundingGoal.Name = "labelFundingGoal";
            this.labelFundingGoal.Size = new System.Drawing.Size(176, 31);
            this.labelFundingGoal.TabIndex = 11;
            this.labelFundingGoal.Text = "Funding Goal";
            // 
            // labelFundsRaised
            // 
            this.labelFundsRaised.AutoSize = true;
            this.labelFundsRaised.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelFundsRaised.Location = new System.Drawing.Point(32, 33);
            this.labelFundsRaised.Name = "labelFundsRaised";
            this.labelFundsRaised.Size = new System.Drawing.Size(182, 31);
            this.labelFundsRaised.TabIndex = 12;
            this.labelFundsRaised.Text = "Funds Raised";
            // 
            // labelCreatedSince
            // 
            this.labelCreatedSince.AutoSize = true;
            this.labelCreatedSince.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCreatedSince.Location = new System.Drawing.Point(3, 230);
            this.labelCreatedSince.Name = "labelCreatedSince";
            this.labelCreatedSince.Size = new System.Drawing.Size(168, 29);
            this.labelCreatedSince.TabIndex = 13;
            this.labelCreatedSince.Text = "Created since ";
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.Peru;
            this.panel5.Controls.Add(this.FundsRaisedValue);
            this.panel5.Location = new System.Drawing.Point(244, 15);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(232, 76);
            this.panel5.TabIndex = 14;
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.Peru;
            this.panel6.Controls.Add(this.FundingGoalValue);
            this.panel6.Location = new System.Drawing.Point(244, 117);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(232, 76);
            this.panel6.TabIndex = 15;
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new System.Drawing.Point(1715, 81);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(73, 25);
            this.labelStatus.TabIndex = 8;
            this.labelStatus.Text = "Status";
            // 
            // StatusValue
            // 
            this.StatusValue.AutoSize = true;
            this.StatusValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StatusValue.Location = new System.Drawing.Point(184, 15);
            this.StatusValue.Name = "StatusValue";
            this.StatusValue.Size = new System.Drawing.Size(112, 42);
            this.StatusValue.TabIndex = 16;
            this.StatusValue.Text = "None";
            this.StatusValue.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // textBoxReason
            // 
            this.textBoxReason.Location = new System.Drawing.Point(3, 60);
            this.textBoxReason.Multiline = true;
            this.textBoxReason.Name = "textBoxReason";
            this.textBoxReason.ReadOnly = true;
            this.textBoxReason.Size = new System.Drawing.Size(473, 198);
            this.textBoxReason.TabIndex = 10;
            // 
            // buttonDeleteProject
            // 
            this.buttonDeleteProject.Location = new System.Drawing.Point(1114, 647);
            this.buttonDeleteProject.Name = "buttonDeleteProject";
            this.buttonDeleteProject.Size = new System.Drawing.Size(297, 108);
            this.buttonDeleteProject.TabIndex = 15;
            this.buttonDeleteProject.Text = "Delete Project";
            this.buttonDeleteProject.UseVisualStyleBackColor = true;
            // 
            // FundsRaisedValue
            // 
            this.FundsRaisedValue.AutoSize = true;
            this.FundsRaisedValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FundsRaisedValue.Location = new System.Drawing.Point(3, 10);
            this.FundsRaisedValue.Name = "FundsRaisedValue";
            this.FundsRaisedValue.Size = new System.Drawing.Size(47, 51);
            this.FundsRaisedValue.TabIndex = 17;
            this.FundsRaisedValue.Text = "1";
            this.FundsRaisedValue.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // FundingGoalValue
            // 
            this.FundingGoalValue.AutoSize = true;
            this.FundingGoalValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FundingGoalValue.Location = new System.Drawing.Point(3, 5);
            this.FundingGoalValue.Name = "FundingGoalValue";
            this.FundingGoalValue.Size = new System.Drawing.Size(47, 51);
            this.FundingGoalValue.TabIndex = 18;
            this.FundingGoalValue.Text = "1";
            this.FundingGoalValue.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // labelPhone
            // 
            this.labelPhone.AutoSize = true;
            this.labelPhone.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPhone.Location = new System.Drawing.Point(12, 162);
            this.labelPhone.Name = "labelPhone";
            this.labelPhone.Size = new System.Drawing.Size(92, 31);
            this.labelPhone.TabIndex = 11;
            this.labelPhone.Text = "Phone";
            // 
            // textBoxPhone
            // 
            this.textBoxPhone.Location = new System.Drawing.Point(182, 154);
            this.textBoxPhone.Multiline = true;
            this.textBoxPhone.Name = "textBoxPhone";
            this.textBoxPhone.ReadOnly = true;
            this.textBoxPhone.Size = new System.Drawing.Size(268, 39);
            this.textBoxPhone.TabIndex = 12;
            // 
            // Manage_Projects_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2078, 1283);
            this.Controls.Add(this.buttonDeleteProject);
            this.Controls.Add(this.groupBoxInfo);
            this.Controls.Add(this.comboBoxStatus);
            this.Controls.Add(this.buttonReactivateProject);
            this.Controls.Add(this.buttonDisableProject);
            this.Controls.Add(this.buttonApproveProject);
            this.Controls.Add(this.SearchButton);
            this.Controls.Add(this.textBoxSearch);
            this.Controls.Add(this.dataGridViewProject);
            this.Controls.Add(this.labelTitle);
            this.Name = "Manage_Projects_Form";
            this.Text = "Manage Projects";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProject)).EndInit();
            this.groupBoxInfo.ResumeLayout(false);
            this.groupBoxInfo.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.DataGridView dataGridViewProject;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProjectID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProjectName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Creator;
        private System.Windows.Forms.DataGridViewTextBoxColumn FundingGoal;
        private System.Windows.Forms.DataGridViewTextBoxColumn FundsRaised;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreationDate;
        private System.Windows.Forms.Button SearchButton;
        private System.Windows.Forms.TextBox textBoxSearch;
        private System.Windows.Forms.Button buttonReactivateProject;
        private System.Windows.Forms.Button buttonDisableProject;
        private System.Windows.Forms.Button buttonApproveProject;
        private System.Windows.Forms.ComboBox comboBoxStatus;
        private System.Windows.Forms.GroupBox groupBoxInfo;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label labelCreatorDetails;
        private System.Windows.Forms.Label labelFundingDetails;
        private System.Windows.Forms.Label labelProjectDescription;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label labelEmail;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.TextBox textBoxDescription;
        private System.Windows.Forms.TextBox textBoxEmail;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label labelCreatedSince;
        private System.Windows.Forms.Label labelFundsRaised;
        private System.Windows.Forms.Label labelFundingGoal;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.TextBox textBoxReason;
        private System.Windows.Forms.Label StatusValue;
        private System.Windows.Forms.Button buttonDeleteProject;
        private System.Windows.Forms.Label FundingGoalValue;
        private System.Windows.Forms.Label FundsRaisedValue;
        private System.Windows.Forms.TextBox textBoxPhone;
        private System.Windows.Forms.Label labelPhone;
    }
}