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
            this.listBoxCampaigns = new System.Windows.Forms.ListBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.buttonClear = new System.Windows.Forms.Button();
            this.listBoxUsers = new System.Windows.Forms.ListBox();
            this.labelProjects = new System.Windows.Forms.Label();
            this.labelDonors = new System.Windows.Forms.Label();
            this.comboBoxCategory = new System.Windows.Forms.ComboBox();
            this.radioButtonWeekly = new System.Windows.Forms.RadioButton();
            this.radioButtonMonthly = new System.Windows.Forms.RadioButton();
            this.radioButtonYearly = new System.Windows.Forms.RadioButton();
            this.buttonViewPayments = new System.Windows.Forms.Button();
            this.monthCalendar = new System.Windows.Forms.MonthCalendar();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // listBoxCampaigns
            // 
            this.listBoxCampaigns.FormattingEnabled = true;
            this.listBoxCampaigns.ItemHeight = 25;
            this.listBoxCampaigns.Location = new System.Drawing.Point(420, 60);
            this.listBoxCampaigns.Name = "listBoxCampaigns";
            this.listBoxCampaigns.Size = new System.Drawing.Size(391, 529);
            this.listBoxCampaigns.TabIndex = 0;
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
            // listBoxUsers
            // 
            this.listBoxUsers.FormattingEnabled = true;
            this.listBoxUsers.ItemHeight = 25;
            this.listBoxUsers.Location = new System.Drawing.Point(12, 60);
            this.listBoxUsers.Name = "listBoxUsers";
            this.listBoxUsers.Size = new System.Drawing.Size(391, 529);
            this.listBoxUsers.TabIndex = 14;
            // 
            // labelProjects
            // 
            this.labelProjects.AutoSize = true;
            this.labelProjects.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelProjects.Location = new System.Drawing.Point(526, 26);
            this.labelProjects.Name = "labelProjects";
            this.labelProjects.Size = new System.Drawing.Size(182, 31);
            this.labelProjects.TabIndex = 8;
            this.labelProjects.Text = "Select Project";
            // 
            // labelDonors
            // 
            this.labelDonors.AutoSize = true;
            this.labelDonors.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelDonors.Location = new System.Drawing.Point(100, 26);
            this.labelDonors.Name = "labelDonors";
            this.labelDonors.Size = new System.Drawing.Size(171, 31);
            this.labelDonors.TabIndex = 16;
            this.labelDonors.Text = "Select Donor";
            // 
            // comboBoxCategory
            // 
            this.comboBoxCategory.FormattingEnabled = true;
            this.comboBoxCategory.Items.AddRange(new object[] {
            "User",
            "Campaigns"});
            this.comboBoxCategory.Location = new System.Drawing.Point(34, 647);
            this.comboBoxCategory.Name = "comboBoxCategory";
            this.comboBoxCategory.Size = new System.Drawing.Size(237, 33);
            this.comboBoxCategory.TabIndex = 17;
            // 
            // radioButtonWeekly
            // 
            this.radioButtonWeekly.AutoSize = true;
            this.radioButtonWeekly.Location = new System.Drawing.Point(796, 952);
            this.radioButtonWeekly.Name = "radioButtonWeekly";
            this.radioButtonWeekly.Size = new System.Drawing.Size(114, 29);
            this.radioButtonWeekly.TabIndex = 18;
            this.radioButtonWeekly.TabStop = true;
            this.radioButtonWeekly.Text = "Weekly";
            this.radioButtonWeekly.UseVisualStyleBackColor = true;
            // 
            // radioButtonMonthly
            // 
            this.radioButtonMonthly.AutoSize = true;
            this.radioButtonMonthly.Location = new System.Drawing.Point(960, 952);
            this.radioButtonMonthly.Name = "radioButtonMonthly";
            this.radioButtonMonthly.Size = new System.Drawing.Size(119, 29);
            this.radioButtonMonthly.TabIndex = 19;
            this.radioButtonMonthly.TabStop = true;
            this.radioButtonMonthly.Text = "Monthly";
            this.radioButtonMonthly.UseVisualStyleBackColor = true;
            // 
            // radioButtonYearly
            // 
            this.radioButtonYearly.AutoSize = true;
            this.radioButtonYearly.Location = new System.Drawing.Point(1127, 952);
            this.radioButtonYearly.Name = "radioButtonYearly";
            this.radioButtonYearly.Size = new System.Drawing.Size(105, 29);
            this.radioButtonYearly.TabIndex = 20;
            this.radioButtonYearly.TabStop = true;
            this.radioButtonYearly.Text = "Yearly";
            this.radioButtonYearly.UseVisualStyleBackColor = true;
            // 
            // buttonViewPayments
            // 
            this.buttonViewPayments.Location = new System.Drawing.Point(384, 647);
            this.buttonViewPayments.Name = "buttonViewPayments";
            this.buttonViewPayments.Size = new System.Drawing.Size(254, 75);
            this.buttonViewPayments.TabIndex = 21;
            this.buttonViewPayments.Text = "View Payments";
            this.buttonViewPayments.UseVisualStyleBackColor = true;
            this.buttonViewPayments.Click += new System.EventHandler(this.buttonViewPayments_Click);
            // 
            // monthCalendar
            // 
            this.monthCalendar.Location = new System.Drawing.Point(34, 801);
            this.monthCalendar.Name = "monthCalendar";
            this.monthCalendar.TabIndex = 22;
            // 
            // Manage_Contributions_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2078, 1283);
            this.Controls.Add(this.monthCalendar);
            this.Controls.Add(this.buttonViewPayments);
            this.Controls.Add(this.radioButtonYearly);
            this.Controls.Add(this.radioButtonMonthly);
            this.Controls.Add(this.radioButtonWeekly);
            this.Controls.Add(this.comboBoxCategory);
            this.Controls.Add(this.labelDonors);
            this.Controls.Add(this.labelProjects);
            this.Controls.Add(this.listBoxUsers);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.listBoxCampaigns);
            this.Name = "Manage_Contributions_Form";
            this.Text = "Manage Contributions";
            this.Load += new System.EventHandler(this.Manage_Contributions_Form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxCampaigns;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.ListBox listBoxUsers;
        private System.Windows.Forms.Label labelProjects;
        private System.Windows.Forms.Label labelDonors;
        private System.Windows.Forms.ComboBox comboBoxCategory;
        private System.Windows.Forms.RadioButton radioButtonWeekly;
        private System.Windows.Forms.RadioButton radioButtonMonthly;
        private System.Windows.Forms.RadioButton radioButtonYearly;
        private System.Windows.Forms.Button buttonViewPayments;
        private System.Windows.Forms.MonthCalendar monthCalendar;
    }
}