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
            this.labelManageProjects = new System.Windows.Forms.Label();
            this.dataGridViewProject = new System.Windows.Forms.DataGridView();
            this.buttonReactivateProject = new System.Windows.Forms.Button();
            this.buttonDisaproveProject = new System.Windows.Forms.Button();
            this.buttonApproveProject = new System.Windows.Forms.Button();
            this.groupBoxInfo = new System.Windows.Forms.GroupBox();
            this.panel8 = new System.Windows.Forms.Panel();
            this.labelEndDate = new System.Windows.Forms.Label();
            this.labelEndDateValue = new System.Windows.Forms.Label();
            this.labelStartDate = new System.Windows.Forms.Label();
            this.labelStartDateValue = new System.Windows.Forms.Label();
            this.labelStatus = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.checkBoxApproved = new System.Windows.Forms.CheckBox();
            this.textBoxReason = new System.Windows.Forms.TextBox();
            this.StatusValue = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.panel9 = new System.Windows.Forms.Panel();
            this.labelPercentageValue = new System.Windows.Forms.Label();
            this.labelPercentage = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.FundingGoalValue = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.FundsRaisedValue = new System.Windows.Forms.Label();
            this.labelFundsRaised = new System.Windows.Forms.Label();
            this.labelFundingGoal = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.textBoxCategory = new System.Windows.Forms.TextBox();
            this.labelCategory = new System.Windows.Forms.Label();
            this.textBoxEmail = new System.Windows.Forms.TextBox();
            this.labelEmail = new System.Windows.Forms.Label();
            this.labelName = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.labelTitle = new System.Windows.Forms.Label();
            this.textBoxDescription = new System.Windows.Forms.TextBox();
            this.labelCreatorDetails = new System.Windows.Forms.Label();
            this.labelFundingDetails = new System.Windows.Forms.Label();
            this.labelProjectDescription = new System.Windows.Forms.Label();
            this.buttonDeleteProject = new System.Windows.Forms.Button();
            this.buttonDeactivate = new System.Windows.Forms.Button();
            this.buttonSwitch = new System.Windows.Forms.Button();
            this.comboBoxCategory = new System.Windows.Forms.ComboBox();
            this.comboBoxStatus = new System.Windows.Forms.ComboBox();
            this.textBoxMinAmount = new System.Windows.Forms.TextBox();
            this.textBoxMaxAmount = new System.Windows.Forms.TextBox();
            this.FilterButton = new System.Windows.Forms.Button();
            this.CategoryLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textBoxMaxRaisedAmount = new System.Windows.Forms.TextBox();
            this.textBoxMinRaisedAmount = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProject)).BeginInit();
            this.groupBoxInfo.SuspendLayout();
            this.panel8.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel7.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel9.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelManageProjects
            // 
            this.labelManageProjects.AutoSize = true;
            this.labelManageProjects.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelManageProjects.Location = new System.Drawing.Point(12, 9);
            this.labelManageProjects.Name = "labelManageProjects";
            this.labelManageProjects.Size = new System.Drawing.Size(549, 79);
            this.labelManageProjects.TabIndex = 2;
            this.labelManageProjects.Text = "Manage Projects";
            // 
            // dataGridViewProject
            // 
            this.dataGridViewProject.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewProject.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dataGridViewProject.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewProject.Location = new System.Drawing.Point(12, 18);
            this.dataGridViewProject.Name = "dataGridViewProject";
            this.dataGridViewProject.ReadOnly = true;
            this.dataGridViewProject.RowHeadersWidth = 82;
            this.dataGridViewProject.RowTemplate.Height = 33;
            this.dataGridViewProject.Size = new System.Drawing.Size(2352, 499);
            this.dataGridViewProject.TabIndex = 3;
            this.dataGridViewProject.SelectionChanged += new System.EventHandler(this.dataGridViewProject_SelectionChanged);
            // 
            // buttonReactivateProject
            // 
            this.buttonReactivateProject.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonReactivateProject.Location = new System.Drawing.Point(934, 553);
            this.buttonReactivateProject.Name = "buttonReactivateProject";
            this.buttonReactivateProject.Size = new System.Drawing.Size(374, 157);
            this.buttonReactivateProject.TabIndex = 11;
            this.buttonReactivateProject.Text = "Set Status to \'Active\'";
            this.buttonReactivateProject.UseVisualStyleBackColor = true;
            this.buttonReactivateProject.Click += new System.EventHandler(this.buttonReactivateProject_Click);
            // 
            // buttonDisaproveProject
            // 
            this.buttonDisaproveProject.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonDisaproveProject.Location = new System.Drawing.Point(503, 553);
            this.buttonDisaproveProject.Name = "buttonDisaproveProject";
            this.buttonDisaproveProject.Size = new System.Drawing.Size(374, 157);
            this.buttonDisaproveProject.TabIndex = 10;
            this.buttonDisaproveProject.Text = "Disapprove Project";
            this.buttonDisaproveProject.UseVisualStyleBackColor = true;
            this.buttonDisaproveProject.Click += new System.EventHandler(this.buttonDisaproveProject_Click);
            // 
            // buttonApproveProject
            // 
            this.buttonApproveProject.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonApproveProject.Location = new System.Drawing.Point(70, 554);
            this.buttonApproveProject.Name = "buttonApproveProject";
            this.buttonApproveProject.Size = new System.Drawing.Size(374, 156);
            this.buttonApproveProject.TabIndex = 9;
            this.buttonApproveProject.Text = "Approve Project";
            this.buttonApproveProject.UseVisualStyleBackColor = true;
            this.buttonApproveProject.Click += new System.EventHandler(this.buttonApproveProject_Click);
            // 
            // groupBoxInfo
            // 
            this.groupBoxInfo.Controls.Add(this.panel8);
            this.groupBoxInfo.Controls.Add(this.labelStatus);
            this.groupBoxInfo.Controls.Add(this.panel4);
            this.groupBoxInfo.Controls.Add(this.panel3);
            this.groupBoxInfo.Controls.Add(this.panel2);
            this.groupBoxInfo.Controls.Add(this.panel1);
            this.groupBoxInfo.Controls.Add(this.labelCreatorDetails);
            this.groupBoxInfo.Controls.Add(this.labelFundingDetails);
            this.groupBoxInfo.Controls.Add(this.labelProjectDescription);
            this.groupBoxInfo.Location = new System.Drawing.Point(12, 829);
            this.groupBoxInfo.Name = "groupBoxInfo";
            this.groupBoxInfo.Size = new System.Drawing.Size(2860, 813);
            this.groupBoxInfo.TabIndex = 14;
            this.groupBoxInfo.TabStop = false;
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel8.Controls.Add(this.labelEndDate);
            this.panel8.Controls.Add(this.labelEndDateValue);
            this.panel8.Controls.Add(this.labelStartDate);
            this.panel8.Controls.Add(this.labelStartDateValue);
            this.panel8.Location = new System.Drawing.Point(999, 607);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(1024, 172);
            this.panel8.TabIndex = 17;
            // 
            // labelEndDate
            // 
            this.labelEndDate.AutoSize = true;
            this.labelEndDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelEndDate.Location = new System.Drawing.Point(24, 104);
            this.labelEndDate.Name = "labelEndDate";
            this.labelEndDate.Size = new System.Drawing.Size(238, 55);
            this.labelEndDate.TabIndex = 18;
            this.labelEndDate.Text = "End Date:";
            // 
            // labelEndDateValue
            // 
            this.labelEndDateValue.AutoSize = true;
            this.labelEndDateValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.labelEndDateValue.Location = new System.Drawing.Point(328, 115);
            this.labelEndDateValue.Name = "labelEndDateValue";
            this.labelEndDateValue.Size = new System.Drawing.Size(0, 44);
            this.labelEndDateValue.TabIndex = 17;
            // 
            // labelStartDate
            // 
            this.labelStartDate.AutoSize = true;
            this.labelStartDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStartDate.Location = new System.Drawing.Point(16, 17);
            this.labelStartDate.Name = "labelStartDate";
            this.labelStartDate.Size = new System.Drawing.Size(253, 55);
            this.labelStartDate.TabIndex = 16;
            this.labelStartDate.Text = "Start Date:";
            // 
            // labelStartDateValue
            // 
            this.labelStartDateValue.AutoSize = true;
            this.labelStartDateValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.labelStartDateValue.Location = new System.Drawing.Point(328, 26);
            this.labelStartDateValue.Name = "labelStartDateValue";
            this.labelStartDateValue.Size = new System.Drawing.Size(0, 44);
            this.labelStartDateValue.TabIndex = 13;
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelStatus.Location = new System.Drawing.Point(2328, 56);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(229, 79);
            this.labelStatus.TabIndex = 8;
            this.labelStatus.Text = "Status";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel4.Controls.Add(this.panel7);
            this.panel4.Controls.Add(this.textBoxReason);
            this.panel4.Controls.Add(this.StatusValue);
            this.panel4.Location = new System.Drawing.Point(2044, 143);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(731, 461);
            this.panel4.TabIndex = 7;
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel7.Controls.Add(this.checkBoxApproved);
            this.panel7.Location = new System.Drawing.Point(3, 361);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(725, 100);
            this.panel7.TabIndex = 9;
            // 
            // checkBoxApproved
            // 
            this.checkBoxApproved.AutoSize = true;
            this.checkBoxApproved.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkBoxApproved.Location = new System.Drawing.Point(18, 27);
            this.checkBoxApproved.Name = "checkBoxApproved";
            this.checkBoxApproved.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.checkBoxApproved.Size = new System.Drawing.Size(239, 55);
            this.checkBoxApproved.TabIndex = 17;
            this.checkBoxApproved.Text = "Approved";
            this.checkBoxApproved.UseVisualStyleBackColor = true;
            // 
            // textBoxReason
            // 
            this.textBoxReason.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxReason.Location = new System.Drawing.Point(3, 76);
            this.textBoxReason.Multiline = true;
            this.textBoxReason.Name = "textBoxReason";
            this.textBoxReason.ReadOnly = true;
            this.textBoxReason.Size = new System.Drawing.Size(725, 288);
            this.textBoxReason.TabIndex = 10;
            // 
            // StatusValue
            // 
            this.StatusValue.AutoSize = true;
            this.StatusValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.StatusValue.Location = new System.Drawing.Point(276, 10);
            this.StatusValue.Name = "StatusValue";
            this.StatusValue.Size = new System.Drawing.Size(156, 63);
            this.StatusValue.TabIndex = 16;
            this.StatusValue.Text = "None";
            this.StatusValue.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel3.Controls.Add(this.panel9);
            this.panel3.Controls.Add(this.panel6);
            this.panel3.Controls.Add(this.panel5);
            this.panel3.Controls.Add(this.labelFundsRaised);
            this.panel3.Controls.Add(this.labelFundingGoal);
            this.panel3.Location = new System.Drawing.Point(1548, 143);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(475, 461);
            this.panel3.TabIndex = 6;
            // 
            // panel9
            // 
            this.panel9.BackColor = System.Drawing.Color.MediumPurple;
            this.panel9.Controls.Add(this.labelPercentageValue);
            this.panel9.Controls.Add(this.labelPercentage);
            this.panel9.Controls.Add(this.label1);
            this.panel9.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel9.Location = new System.Drawing.Point(3, 385);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(469, 76);
            this.panel9.TabIndex = 19;
            // 
            // labelPercentageValue
            // 
            this.labelPercentageValue.AutoSize = true;
            this.labelPercentageValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPercentageValue.Location = new System.Drawing.Point(273, 9);
            this.labelPercentageValue.Name = "labelPercentageValue";
            this.labelPercentageValue.Size = new System.Drawing.Size(0, 67);
            this.labelPercentageValue.TabIndex = 21;
            // 
            // labelPercentage
            // 
            this.labelPercentage.AutoSize = true;
            this.labelPercentage.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelPercentage.Location = new System.Drawing.Point(0, 22);
            this.labelPercentage.Name = "labelPercentage";
            this.labelPercentage.Size = new System.Drawing.Size(248, 51);
            this.labelPercentage.TabIndex = 20;
            this.labelPercentage.Text = "Current % :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 51);
            this.label1.TabIndex = 18;
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.Peru;
            this.panel6.Controls.Add(this.FundingGoalValue);
            this.panel6.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel6.Location = new System.Drawing.Point(240, 272);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(253, 76);
            this.panel6.TabIndex = 15;
            // 
            // FundingGoalValue
            // 
            this.FundingGoalValue.AutoSize = true;
            this.FundingGoalValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FundingGoalValue.Location = new System.Drawing.Point(3, 5);
            this.FundingGoalValue.Name = "FundingGoalValue";
            this.FundingGoalValue.Size = new System.Drawing.Size(0, 51);
            this.FundingGoalValue.TabIndex = 18;
            this.FundingGoalValue.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.Peru;
            this.panel5.Controls.Add(this.FundsRaisedValue);
            this.panel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel5.Location = new System.Drawing.Point(240, 85);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(247, 76);
            this.panel5.TabIndex = 14;
            // 
            // FundsRaisedValue
            // 
            this.FundsRaisedValue.AutoSize = true;
            this.FundsRaisedValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FundsRaisedValue.Location = new System.Drawing.Point(3, 10);
            this.FundsRaisedValue.Name = "FundsRaisedValue";
            this.FundsRaisedValue.Size = new System.Drawing.Size(0, 51);
            this.FundsRaisedValue.TabIndex = 17;
            this.FundsRaisedValue.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // labelFundsRaised
            // 
            this.labelFundsRaised.AutoSize = true;
            this.labelFundsRaised.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.labelFundsRaised.Location = new System.Drawing.Point(6, 19);
            this.labelFundsRaised.Name = "labelFundsRaised";
            this.labelFundsRaised.Size = new System.Drawing.Size(360, 63);
            this.labelFundsRaised.TabIndex = 12;
            this.labelFundsRaised.Text = "Funds Raised";
            // 
            // labelFundingGoal
            // 
            this.labelFundingGoal.AutoSize = true;
            this.labelFundingGoal.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.labelFundingGoal.Location = new System.Drawing.Point(6, 206);
            this.labelFundingGoal.Name = "labelFundingGoal";
            this.labelFundingGoal.Size = new System.Drawing.Size(352, 63);
            this.labelFundingGoal.TabIndex = 11;
            this.labelFundingGoal.Text = "Funding Goal";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel2.Controls.Add(this.textBoxCategory);
            this.panel2.Controls.Add(this.labelCategory);
            this.panel2.Controls.Add(this.textBoxEmail);
            this.panel2.Controls.Add(this.labelEmail);
            this.panel2.Controls.Add(this.labelName);
            this.panel2.Controls.Add(this.textBoxName);
            this.panel2.Location = new System.Drawing.Point(1010, 143);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(498, 461);
            this.panel2.TabIndex = 5;
            // 
            // textBoxCategory
            // 
            this.textBoxCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxCategory.Location = new System.Drawing.Point(18, 367);
            this.textBoxCategory.Multiline = true;
            this.textBoxCategory.Name = "textBoxCategory";
            this.textBoxCategory.ReadOnly = true;
            this.textBoxCategory.Size = new System.Drawing.Size(465, 76);
            this.textBoxCategory.TabIndex = 14;
            // 
            // labelCategory
            // 
            this.labelCategory.AutoSize = true;
            this.labelCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.labelCategory.Location = new System.Drawing.Point(12, 301);
            this.labelCategory.Name = "labelCategory";
            this.labelCategory.Size = new System.Drawing.Size(246, 63);
            this.labelCategory.TabIndex = 13;
            this.labelCategory.Text = "Category";
            // 
            // textBoxEmail
            // 
            this.textBoxEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F);
            this.textBoxEmail.Location = new System.Drawing.Point(18, 222);
            this.textBoxEmail.Multiline = true;
            this.textBoxEmail.Name = "textBoxEmail";
            this.textBoxEmail.ReadOnly = true;
            this.textBoxEmail.Size = new System.Drawing.Size(465, 76);
            this.textBoxEmail.TabIndex = 10;
            // 
            // labelEmail
            // 
            this.labelEmail.AutoSize = true;
            this.labelEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.labelEmail.Location = new System.Drawing.Point(12, 155);
            this.labelEmail.Name = "labelEmail";
            this.labelEmail.Size = new System.Drawing.Size(164, 63);
            this.labelEmail.TabIndex = 9;
            this.labelEmail.Text = "Email";
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.labelName.Location = new System.Drawing.Point(3, 10);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(171, 63);
            this.labelName.TabIndex = 8;
            this.labelName.Text = "Name";
            // 
            // textBoxName
            // 
            this.textBoxName.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F);
            this.textBoxName.Location = new System.Drawing.Point(18, 76);
            this.textBoxName.Multiline = true;
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.ReadOnly = true;
            this.textBoxName.Size = new System.Drawing.Size(465, 76);
            this.textBoxName.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.panel1.Controls.Add(this.labelTitle);
            this.panel1.Controls.Add(this.textBoxDescription);
            this.panel1.Location = new System.Drawing.Point(14, 143);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(967, 461);
            this.panel1.TabIndex = 4;
            // 
            // labelTitle
            // 
            this.labelTitle.AutoSize = true;
            this.labelTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelTitle.Location = new System.Drawing.Point(13, 0);
            this.labelTitle.Name = "labelTitle";
            this.labelTitle.Size = new System.Drawing.Size(129, 61);
            this.labelTitle.TabIndex = 15;
            this.labelTitle.Text = "Title";
            // 
            // textBoxDescription
            // 
            this.textBoxDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxDescription.Location = new System.Drawing.Point(3, 60);
            this.textBoxDescription.Multiline = true;
            this.textBoxDescription.Name = "textBoxDescription";
            this.textBoxDescription.ReadOnly = true;
            this.textBoxDescription.Size = new System.Drawing.Size(961, 398);
            this.textBoxDescription.TabIndex = 9;
            // 
            // labelCreatorDetails
            // 
            this.labelCreatorDetails.AutoSize = true;
            this.labelCreatorDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelCreatorDetails.Location = new System.Drawing.Point(1015, 56);
            this.labelCreatorDetails.Name = "labelCreatorDetails";
            this.labelCreatorDetails.Size = new System.Drawing.Size(493, 79);
            this.labelCreatorDetails.TabIndex = 2;
            this.labelCreatorDetails.Text = "Creator Details";
            // 
            // labelFundingDetails
            // 
            this.labelFundingDetails.AutoSize = true;
            this.labelFundingDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelFundingDetails.Location = new System.Drawing.Point(1562, 56);
            this.labelFundingDetails.Name = "labelFundingDetails";
            this.labelFundingDetails.Size = new System.Drawing.Size(446, 79);
            this.labelFundingDetails.TabIndex = 1;
            this.labelFundingDetails.Text = "Funding Goal";
            // 
            // labelProjectDescription
            // 
            this.labelProjectDescription.AutoSize = true;
            this.labelProjectDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 26F);
            this.labelProjectDescription.Location = new System.Drawing.Point(183, 56);
            this.labelProjectDescription.Name = "labelProjectDescription";
            this.labelProjectDescription.Size = new System.Drawing.Size(622, 79);
            this.labelProjectDescription.TabIndex = 0;
            this.labelProjectDescription.Text = "Project Description";
            // 
            // buttonDeleteProject
            // 
            this.buttonDeleteProject.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonDeleteProject.Location = new System.Drawing.Point(1800, 553);
            this.buttonDeleteProject.Name = "buttonDeleteProject";
            this.buttonDeleteProject.Size = new System.Drawing.Size(374, 157);
            this.buttonDeleteProject.TabIndex = 15;
            this.buttonDeleteProject.Text = "Delete Project";
            this.buttonDeleteProject.UseVisualStyleBackColor = true;
            this.buttonDeleteProject.Click += new System.EventHandler(this.buttonDeleteProject_Click);
            // 
            // buttonDeactivate
            // 
            this.buttonDeactivate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonDeactivate.Location = new System.Drawing.Point(1368, 553);
            this.buttonDeactivate.Name = "buttonDeactivate";
            this.buttonDeactivate.Size = new System.Drawing.Size(374, 157);
            this.buttonDeactivate.TabIndex = 16;
            this.buttonDeactivate.Text = "Set Status to \'Inactive\'";
            this.buttonDeactivate.UseVisualStyleBackColor = true;
            this.buttonDeactivate.Click += new System.EventHandler(this.buttonDeactivate_Click);
            // 
            // buttonSwitch
            // 
            this.buttonSwitch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buttonSwitch.Location = new System.Drawing.Point(2447, 18);
            this.buttonSwitch.Name = "buttonSwitch";
            this.buttonSwitch.Size = new System.Drawing.Size(374, 89);
            this.buttonSwitch.TabIndex = 17;
            this.buttonSwitch.Text = "Switch to Deleted Projects";
            this.buttonSwitch.UseVisualStyleBackColor = true;
            this.buttonSwitch.Click += new System.EventHandler(this.buttonSwitch_Click);
            // 
            // comboBoxCategory
            // 
            this.comboBoxCategory.FormattingEnabled = true;
            this.comboBoxCategory.Location = new System.Drawing.Point(2614, 252);
            this.comboBoxCategory.Name = "comboBoxCategory";
            this.comboBoxCategory.Size = new System.Drawing.Size(242, 33);
            this.comboBoxCategory.TabIndex = 18;
            // 
            // comboBoxStatus
            // 
            this.comboBoxStatus.FormattingEnabled = true;
            this.comboBoxStatus.Location = new System.Drawing.Point(2614, 340);
            this.comboBoxStatus.Name = "comboBoxStatus";
            this.comboBoxStatus.Size = new System.Drawing.Size(242, 33);
            this.comboBoxStatus.TabIndex = 19;
            // 
            // textBoxMinAmount
            // 
            this.textBoxMinAmount.Location = new System.Drawing.Point(2614, 425);
            this.textBoxMinAmount.Name = "textBoxMinAmount";
            this.textBoxMinAmount.Size = new System.Drawing.Size(242, 31);
            this.textBoxMinAmount.TabIndex = 20;
            // 
            // textBoxMaxAmount
            // 
            this.textBoxMaxAmount.Location = new System.Drawing.Point(2614, 504);
            this.textBoxMaxAmount.Name = "textBoxMaxAmount";
            this.textBoxMaxAmount.Size = new System.Drawing.Size(242, 31);
            this.textBoxMaxAmount.TabIndex = 21;
            // 
            // FilterButton
            // 
            this.FilterButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FilterButton.Location = new System.Drawing.Point(2539, 730);
            this.FilterButton.Name = "FilterButton";
            this.FilterButton.Size = new System.Drawing.Size(299, 93);
            this.FilterButton.TabIndex = 22;
            this.FilterButton.Text = "Filter";
            this.FilterButton.UseVisualStyleBackColor = true;
            this.FilterButton.Click += new System.EventHandler(this.FilterButton_Click);
            // 
            // CategoryLabel
            // 
            this.CategoryLabel.AutoSize = true;
            this.CategoryLabel.Location = new System.Drawing.Point(2492, 260);
            this.CategoryLabel.Name = "CategoryLabel";
            this.CategoryLabel.Size = new System.Drawing.Size(99, 25);
            this.CategoryLabel.TabIndex = 23;
            this.CategoryLabel.Text = "Category";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(2518, 348);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 25);
            this.label3.TabIndex = 24;
            this.label3.Text = "Status";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(2385, 431);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(206, 25);
            this.label4.TabIndex = 25;
            this.label4.Text = "Min AmountToRaise";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(2379, 510);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(212, 25);
            this.label5.TabIndex = 26;
            this.label5.Text = "Max AmountToRaise";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(2398, 588);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(193, 25);
            this.label6.TabIndex = 27;
            this.label6.Text = "Min AmountRaised";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(2392, 656);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(199, 25);
            this.label7.TabIndex = 28;
            this.label7.Text = "Max AmountRaised";
            // 
            // textBoxMaxRaisedAmount
            // 
            this.textBoxMaxRaisedAmount.Location = new System.Drawing.Point(2614, 653);
            this.textBoxMaxRaisedAmount.Name = "textBoxMaxRaisedAmount";
            this.textBoxMaxRaisedAmount.Size = new System.Drawing.Size(242, 31);
            this.textBoxMaxRaisedAmount.TabIndex = 30;
            // 
            // textBoxMinRaisedAmount
            // 
            this.textBoxMinRaisedAmount.Location = new System.Drawing.Point(2614, 582);
            this.textBoxMinRaisedAmount.Name = "textBoxMinRaisedAmount";
            this.textBoxMinRaisedAmount.Size = new System.Drawing.Size(242, 31);
            this.textBoxMinRaisedAmount.TabIndex = 29;
            // 
            // Manage_Projects_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2884, 1759);
            this.Controls.Add(this.textBoxMaxRaisedAmount);
            this.Controls.Add(this.textBoxMinRaisedAmount);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.CategoryLabel);
            this.Controls.Add(this.FilterButton);
            this.Controls.Add(this.textBoxMaxAmount);
            this.Controls.Add(this.textBoxMinAmount);
            this.Controls.Add(this.comboBoxStatus);
            this.Controls.Add(this.comboBoxCategory);
            this.Controls.Add(this.buttonSwitch);
            this.Controls.Add(this.buttonDeactivate);
            this.Controls.Add(this.buttonDeleteProject);
            this.Controls.Add(this.groupBoxInfo);
            this.Controls.Add(this.buttonReactivateProject);
            this.Controls.Add(this.buttonDisaproveProject);
            this.Controls.Add(this.buttonApproveProject);
            this.Controls.Add(this.dataGridViewProject);
            this.Controls.Add(this.labelManageProjects);
            this.Name = "Manage_Projects_Form";
            this.Text = "Manage Projects";
            this.Load += new System.EventHandler(this.Manage_Projects_Form_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewProject)).EndInit();
            this.groupBoxInfo.ResumeLayout(false);
            this.groupBoxInfo.PerformLayout();
            this.panel8.ResumeLayout(false);
            this.panel8.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel9.ResumeLayout(false);
            this.panel9.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelManageProjects;
        private System.Windows.Forms.DataGridView dataGridViewProject;
        private System.Windows.Forms.Button buttonReactivateProject;
        private System.Windows.Forms.Button buttonDisaproveProject;
        private System.Windows.Forms.Button buttonApproveProject;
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
        private System.Windows.Forms.Label labelFundsRaised;
        private System.Windows.Forms.Label labelFundingGoal;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.TextBox textBoxReason;
        private System.Windows.Forms.Label StatusValue;
        private System.Windows.Forms.Button buttonDeleteProject;
        private System.Windows.Forms.Label FundingGoalValue;
        private System.Windows.Forms.Label FundsRaisedValue;
        private System.Windows.Forms.TextBox textBoxCategory;
        private System.Windows.Forms.Label labelCategory;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.CheckBox checkBoxApproved;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Label labelStartDate;
        private System.Windows.Forms.Label labelStartDateValue;
        private System.Windows.Forms.Label labelEndDate;
        private System.Windows.Forms.Label labelEndDateValue;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.Label labelPercentageValue;
        private System.Windows.Forms.Label labelPercentage;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonDeactivate;
        private System.Windows.Forms.Button buttonSwitch;
        private System.Windows.Forms.ComboBox comboBoxCategory;
        private System.Windows.Forms.ComboBox comboBoxStatus;
        private System.Windows.Forms.TextBox textBoxMinAmount;
        private System.Windows.Forms.TextBox textBoxMaxAmount;
        private System.Windows.Forms.Button FilterButton;
        private System.Windows.Forms.Label CategoryLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBoxMaxRaisedAmount;
        private System.Windows.Forms.TextBox textBoxMinRaisedAmount;
    }
}