namespace FundHope_Desktop_
{
    partial class Manage_Contributions_Form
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
            this.listBoxProjects = new System.Windows.Forms.ListBox();
            this.dateTimePickerFrom = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerTo = new System.Windows.Forms.DateTimePicker();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.buttonClear = new System.Windows.Forms.Button();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.listBoxDonors = new System.Windows.Forms.ListBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.labelDateofContribution = new System.Windows.Forms.Label();
            this.labelContributionAmount = new System.Windows.Forms.Label();
            this.labelUsername = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelProjectName = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.labelContributionStatus = new System.Windows.Forms.Label();
            this.textBoxUsername = new System.Windows.Forms.TextBox();
            this.textBoxProjectName = new System.Windows.Forms.TextBox();
            this.textBoxDateofContribution = new System.Windows.Forms.TextBox();
            this.textBoxContributionAmount = new System.Windows.Forms.TextBox();
            this.textBoxContributionStatus = new System.Windows.Forms.TextBox();
            this.labelProjects = new System.Windows.Forms.Label();
            this.labelDonors = new System.Windows.Forms.Label();
            this.labelFromDate = new System.Windows.Forms.Label();
            this.labelToDate = new System.Windows.Forms.Label();
            this.buttonRefund = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel5.SuspendLayout();
            this.SuspendLayout();
            // 
            // listBoxProjects
            // 
            this.listBoxProjects.FormattingEnabled = true;
            this.listBoxProjects.ItemHeight = 25;
            this.listBoxProjects.Location = new System.Drawing.Point(41, 60);
            this.listBoxProjects.Name = "listBoxProjects";
            this.listBoxProjects.Size = new System.Drawing.Size(248, 529);
            this.listBoxProjects.TabIndex = 0;
            // 
            // dateTimePickerFrom
            // 
            this.dateTimePickerFrom.Location = new System.Drawing.Point(681, 76);
            this.dateTimePickerFrom.Name = "dateTimePickerFrom";
            this.dateTimePickerFrom.Size = new System.Drawing.Size(200, 31);
            this.dateTimePickerFrom.TabIndex = 1;
            // 
            // dateTimePickerTo
            // 
            this.dateTimePickerTo.Location = new System.Drawing.Point(988, 76);
            this.dateTimePickerTo.Name = "dateTimePickerTo";
            this.dateTimePickerTo.Size = new System.Drawing.Size(200, 31);
            this.dateTimePickerTo.TabIndex = 2;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "All",
            "Pending",
            "Completed"});
            this.comboBox1.Location = new System.Drawing.Point(760, 197);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 33);
            this.comboBox1.TabIndex = 3;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(1226, 34);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 82;
            this.dataGridView1.RowTemplate.Height = 33;
            this.dataGridView1.Size = new System.Drawing.Size(816, 441);
            this.dataGridView1.TabIndex = 4;
            // 
            // buttonClear
            // 
            this.buttonClear.Location = new System.Drawing.Point(1527, 485);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(249, 67);
            this.buttonClear.TabIndex = 13;
            this.buttonClear.Text = "Clear";
            this.buttonClear.UseVisualStyleBackColor = true;
            // 
            // buttonSearch
            // 
            this.buttonSearch.Location = new System.Drawing.Point(779, 339);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Size = new System.Drawing.Size(249, 67);
            this.buttonSearch.TabIndex = 12;
            this.buttonSearch.Text = "Search";
            this.buttonSearch.UseVisualStyleBackColor = true;
            // 
            // listBoxDonors
            // 
            this.listBoxDonors.FormattingEnabled = true;
            this.listBoxDonors.ItemHeight = 25;
            this.listBoxDonors.Location = new System.Drawing.Point(383, 60);
            this.listBoxDonors.Name = "listBoxDonors";
            this.listBoxDonors.Size = new System.Drawing.Size(248, 529);
            this.listBoxDonors.TabIndex = 14;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.panel5);
            this.groupBox1.Controls.Add(this.labelContributionStatus);
            this.groupBox1.Controls.Add(this.labelProjectName);
            this.groupBox1.Controls.Add(this.panel1);
            this.groupBox1.Controls.Add(this.panel4);
            this.groupBox1.Controls.Add(this.panel3);
            this.groupBox1.Controls.Add(this.panel2);
            this.groupBox1.Controls.Add(this.labelDateofContribution);
            this.groupBox1.Controls.Add(this.labelContributionAmount);
            this.groupBox1.Controls.Add(this.labelUsername);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(1226, 558);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(721, 699);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Summary Statistics";
            // 
            // labelDateofContribution
            // 
            this.labelDateofContribution.AutoSize = true;
            this.labelDateofContribution.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDateofContribution.Location = new System.Drawing.Point(18, 447);
            this.labelDateofContribution.Name = "labelDateofContribution";
            this.labelDateofContribution.Size = new System.Drawing.Size(264, 31);
            this.labelDateofContribution.TabIndex = 2;
            this.labelDateofContribution.Text = "Date of Contribution:";
            // 
            // labelContributionAmount
            // 
            this.labelContributionAmount.AutoSize = true;
            this.labelContributionAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelContributionAmount.Location = new System.Drawing.Point(18, 327);
            this.labelContributionAmount.Name = "labelContributionAmount";
            this.labelContributionAmount.Size = new System.Drawing.Size(269, 31);
            this.labelContributionAmount.TabIndex = 1;
            this.labelContributionAmount.Text = "Contribution Amount:";
            // 
            // labelUsername
            // 
            this.labelUsername.AutoSize = true;
            this.labelUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelUsername.Location = new System.Drawing.Point(135, 90);
            this.labelUsername.Name = "labelUsername";
            this.labelUsername.Size = new System.Drawing.Size(147, 31);
            this.labelUsername.TabIndex = 0;
            this.labelUsername.Text = "Username:";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.textBoxContributionAmount);
            this.panel2.Location = new System.Drawing.Point(346, 286);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(320, 100);
            this.panel2.TabIndex = 4;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.textBoxUsername);
            this.panel3.Location = new System.Drawing.Point(346, 48);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(320, 100);
            this.panel3.TabIndex = 4;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.textBoxDateofContribution);
            this.panel4.Location = new System.Drawing.Point(346, 406);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(320, 100);
            this.panel4.TabIndex = 5;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.textBoxProjectName);
            this.panel1.Location = new System.Drawing.Point(346, 168);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(320, 100);
            this.panel1.TabIndex = 5;
            // 
            // labelProjectName
            // 
            this.labelProjectName.AutoSize = true;
            this.labelProjectName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelProjectName.Location = new System.Drawing.Point(96, 212);
            this.labelProjectName.Name = "labelProjectName";
            this.labelProjectName.Size = new System.Drawing.Size(186, 31);
            this.labelProjectName.TabIndex = 6;
            this.labelProjectName.Text = "Project Name:";
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.textBoxContributionStatus);
            this.panel5.Location = new System.Drawing.Point(346, 527);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(320, 100);
            this.panel5.TabIndex = 7;
            // 
            // labelContributionStatus
            // 
            this.labelContributionStatus.AutoSize = true;
            this.labelContributionStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelContributionStatus.Location = new System.Drawing.Point(28, 570);
            this.labelContributionStatus.Name = "labelContributionStatus";
            this.labelContributionStatus.Size = new System.Drawing.Size(254, 31);
            this.labelContributionStatus.TabIndex = 6;
            this.labelContributionStatus.Text = "Contribution Status:";
            // 
            // textBoxUsername
            // 
            this.textBoxUsername.Location = new System.Drawing.Point(17, 18);
            this.textBoxUsername.Multiline = true;
            this.textBoxUsername.Name = "textBoxUsername";
            this.textBoxUsername.Size = new System.Drawing.Size(287, 67);
            this.textBoxUsername.TabIndex = 0;
            // 
            // textBoxProjectName
            // 
            this.textBoxProjectName.Location = new System.Drawing.Point(17, 21);
            this.textBoxProjectName.Multiline = true;
            this.textBoxProjectName.Name = "textBoxProjectName";
            this.textBoxProjectName.Size = new System.Drawing.Size(287, 67);
            this.textBoxProjectName.TabIndex = 1;
            // 
            // textBoxDateofContribution
            // 
            this.textBoxDateofContribution.Location = new System.Drawing.Point(17, 20);
            this.textBoxDateofContribution.Multiline = true;
            this.textBoxDateofContribution.Name = "textBoxDateofContribution";
            this.textBoxDateofContribution.Size = new System.Drawing.Size(287, 67);
            this.textBoxDateofContribution.TabIndex = 2;
            // 
            // textBoxContributionAmount
            // 
            this.textBoxContributionAmount.Location = new System.Drawing.Point(17, 18);
            this.textBoxContributionAmount.Multiline = true;
            this.textBoxContributionAmount.Name = "textBoxContributionAmount";
            this.textBoxContributionAmount.Size = new System.Drawing.Size(287, 67);
            this.textBoxContributionAmount.TabIndex = 3;
            // 
            // textBoxContributionStatus
            // 
            this.textBoxContributionStatus.Location = new System.Drawing.Point(17, 21);
            this.textBoxContributionStatus.Multiline = true;
            this.textBoxContributionStatus.Name = "textBoxContributionStatus";
            this.textBoxContributionStatus.Size = new System.Drawing.Size(287, 67);
            this.textBoxContributionStatus.TabIndex = 3;
            // 
            // labelProjects
            // 
            this.labelProjects.AutoSize = true;
            this.labelProjects.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelProjects.Location = new System.Drawing.Point(35, 26);
            this.labelProjects.Name = "labelProjects";
            this.labelProjects.Size = new System.Drawing.Size(182, 31);
            this.labelProjects.TabIndex = 8;
            this.labelProjects.Text = "Select Project";
            // 
            // labelDonors
            // 
            this.labelDonors.AutoSize = true;
            this.labelDonors.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDonors.Location = new System.Drawing.Point(377, 26);
            this.labelDonors.Name = "labelDonors";
            this.labelDonors.Size = new System.Drawing.Size(171, 31);
            this.labelDonors.TabIndex = 16;
            this.labelDonors.Text = "Select Donor";
            // 
            // labelFromDate
            // 
            this.labelFromDate.AutoSize = true;
            this.labelFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelFromDate.Location = new System.Drawing.Point(675, 26);
            this.labelFromDate.Name = "labelFromDate";
            this.labelFromDate.Size = new System.Drawing.Size(77, 31);
            this.labelFromDate.TabIndex = 17;
            this.labelFromDate.Text = "From";
            // 
            // labelToDate
            // 
            this.labelToDate.AutoSize = true;
            this.labelToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelToDate.Location = new System.Drawing.Point(982, 26);
            this.labelToDate.Name = "labelToDate";
            this.labelToDate.Size = new System.Drawing.Size(46, 31);
            this.labelToDate.TabIndex = 18;
            this.labelToDate.Text = "To";
            // 
            // buttonRefund
            // 
            this.buttonRefund.Location = new System.Drawing.Point(917, 862);
            this.buttonRefund.Name = "buttonRefund";
            this.buttonRefund.Size = new System.Drawing.Size(249, 67);
            this.buttonRefund.TabIndex = 19;
            this.buttonRefund.Text = "Refund";
            this.buttonRefund.UseVisualStyleBackColor = true;
            // 
            // Manage_Contributions_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2078, 1283);
            this.Controls.Add(this.buttonRefund);
            this.Controls.Add(this.labelToDate);
            this.Controls.Add(this.labelFromDate);
            this.Controls.Add(this.labelDonors);
            this.Controls.Add(this.labelProjects);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.listBoxDonors);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.buttonSearch);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.dateTimePickerTo);
            this.Controls.Add(this.dateTimePickerFrom);
            this.Controls.Add(this.listBoxProjects);
            this.Name = "Manage_Contributions_Form";
            this.Text = "Manage Contributions";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxProjects;
        private System.Windows.Forms.DateTimePicker dateTimePickerFrom;
        private System.Windows.Forms.DateTimePicker dateTimePickerTo;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.Button buttonSearch;
        private System.Windows.Forms.ListBox listBoxDonors;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label labelDateofContribution;
        private System.Windows.Forms.Label labelContributionAmount;
        private System.Windows.Forms.Label labelUsername;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label labelProjectName;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.TextBox textBoxContributionStatus;
        private System.Windows.Forms.Label labelContributionStatus;
        private System.Windows.Forms.TextBox textBoxProjectName;
        private System.Windows.Forms.TextBox textBoxDateofContribution;
        private System.Windows.Forms.TextBox textBoxUsername;
        private System.Windows.Forms.TextBox textBoxContributionAmount;
        private System.Windows.Forms.Label labelProjects;
        private System.Windows.Forms.Label labelDonors;
        private System.Windows.Forms.Label labelFromDate;
        private System.Windows.Forms.Label labelToDate;
        private System.Windows.Forms.Button buttonRefund;
    }
}