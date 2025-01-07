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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.listBoxCampaigns = new System.Windows.Forms.ListBox();
            this.labelProjects = new System.Windows.Forms.Label();
            this.radioButtonWeeklyStart = new System.Windows.Forms.RadioButton();
            this.radioButtonMonthlyStart = new System.Windows.Forms.RadioButton();
            this.radioButtonYearlyStart = new System.Windows.Forms.RadioButton();
            this.buttonViewPayments = new System.Windows.Forms.Button();
            this.monthCalendarStart = new System.Windows.Forms.MonthCalendar();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.listBoxPayments = new System.Windows.Forms.ListBox();
            this.monthCalendarEnd = new System.Windows.Forms.MonthCalendar();
            this.chartStatistics = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartStatistics)).BeginInit();
            this.SuspendLayout();
            // 
            // listBoxCampaigns
            // 
            this.listBoxCampaigns.FormattingEnabled = true;
            this.listBoxCampaigns.ItemHeight = 25;
            this.listBoxCampaigns.Location = new System.Drawing.Point(12, 57);
            this.listBoxCampaigns.Name = "listBoxCampaigns";
            this.listBoxCampaigns.Size = new System.Drawing.Size(391, 529);
            this.listBoxCampaigns.TabIndex = 0;
            // 
            // labelProjects
            // 
            this.labelProjects.AutoSize = true;
            this.labelProjects.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelProjects.Location = new System.Drawing.Point(118, 23);
            this.labelProjects.Name = "labelProjects";
            this.labelProjects.Size = new System.Drawing.Size(220, 31);
            this.labelProjects.TabIndex = 8;
            this.labelProjects.Text = "Select Campaign";
            // 
            // radioButtonWeeklyStart
            // 
            this.radioButtonWeeklyStart.AutoSize = true;
            this.radioButtonWeeklyStart.Location = new System.Drawing.Point(492, 889);
            this.radioButtonWeeklyStart.Name = "radioButtonWeeklyStart";
            this.radioButtonWeeklyStart.Size = new System.Drawing.Size(114, 29);
            this.radioButtonWeeklyStart.TabIndex = 18;
            this.radioButtonWeeklyStart.TabStop = true;
            this.radioButtonWeeklyStart.Text = "Weekly";
            this.radioButtonWeeklyStart.UseVisualStyleBackColor = true;
            this.radioButtonWeeklyStart.Click += new System.EventHandler(this.radioButtonWeekly_Click);
            // 
            // radioButtonMonthlyStart
            // 
            this.radioButtonMonthlyStart.AutoSize = true;
            this.radioButtonMonthlyStart.Location = new System.Drawing.Point(492, 956);
            this.radioButtonMonthlyStart.Name = "radioButtonMonthlyStart";
            this.radioButtonMonthlyStart.Size = new System.Drawing.Size(119, 29);
            this.radioButtonMonthlyStart.TabIndex = 19;
            this.radioButtonMonthlyStart.TabStop = true;
            this.radioButtonMonthlyStart.Text = "Monthly";
            this.radioButtonMonthlyStart.UseVisualStyleBackColor = true;
            this.radioButtonMonthlyStart.Click += new System.EventHandler(this.radioButtonMonthly_Click);
            // 
            // radioButtonYearlyStart
            // 
            this.radioButtonYearlyStart.AutoSize = true;
            this.radioButtonYearlyStart.Location = new System.Drawing.Point(493, 1029);
            this.radioButtonYearlyStart.Name = "radioButtonYearlyStart";
            this.radioButtonYearlyStart.Size = new System.Drawing.Size(105, 29);
            this.radioButtonYearlyStart.TabIndex = 20;
            this.radioButtonYearlyStart.TabStop = true;
            this.radioButtonYearlyStart.Text = "Yearly";
            this.radioButtonYearlyStart.UseVisualStyleBackColor = true;
            this.radioButtonYearlyStart.Click += new System.EventHandler(this.radioButtonYearly_Click);
            // 
            // buttonViewPayments
            // 
            this.buttonViewPayments.Location = new System.Drawing.Point(49, 637);
            this.buttonViewPayments.Name = "buttonViewPayments";
            this.buttonViewPayments.Size = new System.Drawing.Size(254, 75);
            this.buttonViewPayments.TabIndex = 21;
            this.buttonViewPayments.Text = "View Payments";
            this.buttonViewPayments.UseVisualStyleBackColor = true;
            this.buttonViewPayments.Click += new System.EventHandler(this.buttonViewPayments_Click);
            // 
            // monthCalendarStart
            // 
            this.monthCalendarStart.Location = new System.Drawing.Point(34, 801);
            this.monthCalendarStart.Name = "monthCalendarStart";
            this.monthCalendarStart.TabIndex = 22;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.listBoxPayments);
            this.groupBox1.Location = new System.Drawing.Point(368, 9);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(772, 591);
            this.groupBox1.TabIndex = 23;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "groupBox1";
            // 
            // listBoxPayments
            // 
            this.listBoxPayments.FormattingEnabled = true;
            this.listBoxPayments.ItemHeight = 25;
            this.listBoxPayments.Location = new System.Drawing.Point(44, 42);
            this.listBoxPayments.Name = "listBoxPayments";
            this.listBoxPayments.Size = new System.Drawing.Size(689, 529);
            this.listBoxPayments.TabIndex = 24;
            // 
            // monthCalendarEnd
            // 
            this.monthCalendarEnd.Location = new System.Drawing.Point(687, 801);
            this.monthCalendarEnd.Name = "monthCalendarEnd";
            this.monthCalendarEnd.TabIndex = 24;
            // 
            // chartStatistics
            // 
            chartArea1.Name = "ChartArea1";
            this.chartStatistics.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartStatistics.Legends.Add(legend1);
            this.chartStatistics.Location = new System.Drawing.Point(1385, 357);
            this.chartStatistics.Name = "chartStatistics";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartStatistics.Series.Add(series1);
            this.chartStatistics.Size = new System.Drawing.Size(1187, 701);
            this.chartStatistics.TabIndex = 25;
            this.chartStatistics.Text = "chart1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1863, 312);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 25);
            this.label1.TabIndex = 26;
            this.label1.Text = "Title";
            // 
            // Manage_Contributions_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2763, 1283);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.chartStatistics);
            this.Controls.Add(this.monthCalendarEnd);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.monthCalendarStart);
            this.Controls.Add(this.buttonViewPayments);
            this.Controls.Add(this.radioButtonYearlyStart);
            this.Controls.Add(this.radioButtonMonthlyStart);
            this.Controls.Add(this.radioButtonWeeklyStart);
            this.Controls.Add(this.labelProjects);
            this.Controls.Add(this.listBoxCampaigns);
            this.Name = "Manage_Contributions_Form";
            this.Text = "Manage Contributions";
            this.Load += new System.EventHandler(this.Manage_Contributions_Form_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartStatistics)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxCampaigns;
        private System.Windows.Forms.Label labelProjects;
        private System.Windows.Forms.RadioButton radioButtonWeeklyStart;
        private System.Windows.Forms.RadioButton radioButtonMonthlyStart;
        private System.Windows.Forms.RadioButton radioButtonYearlyStart;
        private System.Windows.Forms.Button buttonViewPayments;
        private System.Windows.Forms.MonthCalendar monthCalendarStart;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListBox listBoxPayments;
        private System.Windows.Forms.MonthCalendar monthCalendarEnd;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartStatistics;
        private System.Windows.Forms.Label label1;
    }
}