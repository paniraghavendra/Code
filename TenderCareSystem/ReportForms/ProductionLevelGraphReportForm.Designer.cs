namespace TenderCareSystem.ReportForms
{
    partial class ProductionLevelGraphReportForm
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
            this.components = new System.ComponentModel.Container();
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnClose = new CustomControls.CustomButton(this.components);
            this.btnOK = new CustomControls.CustomButton(this.components);
            this.dtpToDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblToDate = new CustomControls.CustomLabel(this.components);
            this.grpOptions = new System.Windows.Forms.GroupBox();
            this.cboDepartment = new CustomControls.CustomComboBox(this.components);
            this.lblDepartment = new CustomControls.CustomLabel(this.components);
            this.cboDays = new CustomControls.CustomComboBox(this.components);
            this.lblStartingDayoftheWeek = new CustomControls.CustomLabel(this.components);
            this.cboDivision = new CustomControls.CustomComboBox(this.components);
            this.lblDivision = new CustomControls.CustomLabel(this.components);
            this.grpReasonabilityTest = new System.Windows.Forms.GroupBox();
            this.rdoTable = new CustomControls.CustomRadioButton(this.components);
            this.rdoGraph = new CustomControls.CustomRadioButton(this.components);
            this.lblType = new CustomControls.CustomLabel(this.components);
            this.cboCustomer = new CustomControls.CustomComboBox(this.components);
            this.lblCustomer = new CustomControls.CustomLabel(this.components);
            this.dtpFromDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblFromDate = new CustomControls.CustomLabel(this.components);
            this.grpButtons.SuspendLayout();
            this.grpOptions.SuspendLayout();
            this.grpReasonabilityTest.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnClose);
            this.grpButtons.Controls.Add(this.btnOK);
            this.grpButtons.Location = new System.Drawing.Point(12, 234);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Size = new System.Drawing.Size(492, 55);
            this.grpButtons.TabIndex = 1;
            this.grpButtons.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnClose.Location = new System.Drawing.Point(249, 19);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "&Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnOK
            // 
            this.btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnOK.Location = new System.Drawing.Point(169, 19);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(75, 23);
            this.btnOK.TabIndex = 0;
            this.btnOK.Text = "&OK";
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // dtpToDate
            // 
            this.dtpToDate.CustomFormat = "MM/dd/yyyy";
            this.dtpToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(383, 20);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(92, 21);
            this.dtpToDate.TabIndex = 3;
            this.dtpToDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpToDate_KeyDown);
            this.dtpToDate.Validated += new System.EventHandler(this.dtpToDate_Validated);
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblToDate.Location = new System.Drawing.Point(323, 23);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(56, 15);
            this.lblToDate.TabIndex = 2;
            this.lblToDate.Text = "To Date :";
            // 
            // grpOptions
            // 
            this.grpOptions.Controls.Add(this.cboDepartment);
            this.grpOptions.Controls.Add(this.lblDepartment);
            this.grpOptions.Controls.Add(this.cboDays);
            this.grpOptions.Controls.Add(this.lblStartingDayoftheWeek);
            this.grpOptions.Controls.Add(this.cboDivision);
            this.grpOptions.Controls.Add(this.lblDivision);
            this.grpOptions.Controls.Add(this.grpReasonabilityTest);
            this.grpOptions.Controls.Add(this.lblType);
            this.grpOptions.Controls.Add(this.cboCustomer);
            this.grpOptions.Controls.Add(this.lblCustomer);
            this.grpOptions.Controls.Add(this.dtpToDate);
            this.grpOptions.Controls.Add(this.lblToDate);
            this.grpOptions.Controls.Add(this.dtpFromDate);
            this.grpOptions.Controls.Add(this.lblFromDate);
            this.grpOptions.Location = new System.Drawing.Point(12, 12);
            this.grpOptions.Name = "grpOptions";
            this.grpOptions.Size = new System.Drawing.Size(492, 216);
            this.grpOptions.TabIndex = 0;
            this.grpOptions.TabStop = false;
            // 
            // cboDepartment
            // 
            this.cboDepartment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDepartment.FormattingEnabled = true;
            this.cboDepartment.Items.AddRange(new object[] {
            "<All>",
            "Flatwork",
            "Full-dry",
            "Dry Clean"});
            this.cboDepartment.Location = new System.Drawing.Point(351, 99);
            this.cboDepartment.Name = "cboDepartment";
            this.cboDepartment.Size = new System.Drawing.Size(124, 23);
            this.cboDepartment.TabIndex = 9;
            // 
            // lblDepartment
            // 
            this.lblDepartment.AutoSize = true;
            this.lblDepartment.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDepartment.Location = new System.Drawing.Point(271, 102);
            this.lblDepartment.Name = "lblDepartment";
            this.lblDepartment.Size = new System.Drawing.Size(78, 15);
            this.lblDepartment.TabIndex = 8;
            this.lblDepartment.Text = "Department :";
            // 
            // cboDays
            // 
            this.cboDays.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDays.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDays.FormattingEnabled = true;
            this.cboDays.Items.AddRange(new object[] {
            "Sunday",
            "Monday",
            "Tuesday",
            "Wednesday",
            "Thursday",
            "Friday",
            "Saturday"});
            this.cboDays.Location = new System.Drawing.Point(163, 137);
            this.cboDays.Name = "cboDays";
            this.cboDays.Size = new System.Drawing.Size(136, 23);
            this.cboDays.TabIndex = 11;
            // 
            // lblStartingDayoftheWeek
            // 
            this.lblStartingDayoftheWeek.AutoSize = true;
            this.lblStartingDayoftheWeek.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblStartingDayoftheWeek.Location = new System.Drawing.Point(11, 141);
            this.lblStartingDayoftheWeek.Name = "lblStartingDayoftheWeek";
            this.lblStartingDayoftheWeek.Size = new System.Drawing.Size(146, 15);
            this.lblStartingDayoftheWeek.TabIndex = 10;
            this.lblStartingDayoftheWeek.Text = "Starting Day of the Week :";
            // 
            // cboDivision
            // 
            this.cboDivision.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboDivision.FormattingEnabled = true;
            this.cboDivision.Location = new System.Drawing.Point(163, 99);
            this.cboDivision.Name = "cboDivision";
            this.cboDivision.Size = new System.Drawing.Size(107, 23);
            this.cboDivision.TabIndex = 7;
            this.cboDivision.SelectionChangeCommitted += new System.EventHandler(this.cboDivision_SelectionChangeCommitted);
            // 
            // lblDivision
            // 
            this.lblDivision.AutoSize = true;
            this.lblDivision.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblDivision.Location = new System.Drawing.Point(101, 102);
            this.lblDivision.Name = "lblDivision";
            this.lblDivision.Size = new System.Drawing.Size(56, 15);
            this.lblDivision.TabIndex = 6;
            this.lblDivision.Text = "Division :";
            // 
            // grpReasonabilityTest
            // 
            this.grpReasonabilityTest.Controls.Add(this.rdoTable);
            this.grpReasonabilityTest.Controls.Add(this.rdoGraph);
            this.grpReasonabilityTest.Location = new System.Drawing.Point(163, 162);
            this.grpReasonabilityTest.Name = "grpReasonabilityTest";
            this.grpReasonabilityTest.Size = new System.Drawing.Size(162, 43);
            this.grpReasonabilityTest.TabIndex = 13;
            this.grpReasonabilityTest.TabStop = false;
            // 
            // rdoTable
            // 
            this.rdoTable.AutoSize = true;
            this.rdoTable.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoTable.Location = new System.Drawing.Point(80, 15);
            this.rdoTable.Name = "rdoTable";
            this.rdoTable.Size = new System.Drawing.Size(56, 19);
            this.rdoTable.TabIndex = 1;
            this.rdoTable.Text = "Table";
            this.rdoTable.UseVisualStyleBackColor = true;
            // 
            // rdoGraph
            // 
            this.rdoGraph.AutoSize = true;
            this.rdoGraph.Checked = true;
            this.rdoGraph.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.rdoGraph.Location = new System.Drawing.Point(6, 15);
            this.rdoGraph.Name = "rdoGraph";
            this.rdoGraph.Size = new System.Drawing.Size(59, 19);
            this.rdoGraph.TabIndex = 0;
            this.rdoGraph.TabStop = true;
            this.rdoGraph.Text = "Graph";
            this.rdoGraph.UseVisualStyleBackColor = true;
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblType.Location = new System.Drawing.Point(118, 179);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(39, 15);
            this.lblType.TabIndex = 12;
            this.lblType.Text = "Type :";
            this.lblType.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cboCustomer
            // 
            this.cboCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboCustomer.FormattingEnabled = true;
            this.cboCustomer.Location = new System.Drawing.Point(163, 59);
            this.cboCustomer.Name = "cboCustomer";
            this.cboCustomer.Size = new System.Drawing.Size(312, 23);
            this.cboCustomer.TabIndex = 5;
            this.cboCustomer.SelectionChangeCommitted += new System.EventHandler(this.cboCustomer_SelectionChangeCommitted);
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblCustomer.Location = new System.Drawing.Point(91, 62);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(66, 15);
            this.lblCustomer.TabIndex = 4;
            this.lblCustomer.Text = "Customer :";
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.CustomFormat = "MM/dd/yyyy";
            this.dtpFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDate.Location = new System.Drawing.Point(163, 20);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(92, 21);
            this.dtpFromDate.TabIndex = 1;
            this.dtpFromDate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpFromDate_KeyDown);
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFromDate.Location = new System.Drawing.Point(86, 23);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(71, 15);
            this.lblFromDate.TabIndex = 0;
            this.lblFromDate.Text = "From Date :";
            // 
            // ProductionLevelGraphReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(516, 302);
            this.Controls.Add(this.grpButtons);
            this.Controls.Add(this.grpOptions);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProductionLevelGraphReportForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Delivery Volume by Net Weight";
            this.Load += new System.EventHandler(this.ProductionLevelGraphReportForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ProductionLevelGraphReportForm_KeyDown);
            this.grpButtons.ResumeLayout(false);
            this.grpOptions.ResumeLayout(false);
            this.grpOptions.PerformLayout();
            this.grpReasonabilityTest.ResumeLayout(false);
            this.grpReasonabilityTest.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnClose;
        private CustomControls.CustomButton btnOK;
        private CustomControls.CustomDateTimePicker dtpToDate;
        private CustomControls.CustomLabel lblToDate;
        private System.Windows.Forms.GroupBox grpOptions;
        private CustomControls.CustomDateTimePicker dtpFromDate;
        private CustomControls.CustomLabel lblFromDate;
        private CustomControls.CustomComboBox cboCustomer;
        private CustomControls.CustomLabel lblCustomer;
        private System.Windows.Forms.GroupBox grpReasonabilityTest;
        private CustomControls.CustomRadioButton rdoTable;
        private CustomControls.CustomRadioButton rdoGraph;
        private CustomControls.CustomLabel lblType;
        private CustomControls.CustomComboBox cboDivision;
        private CustomControls.CustomLabel lblDivision;
        private CustomControls.CustomComboBox cboDays;
        private CustomControls.CustomLabel lblStartingDayoftheWeek;
        private CustomControls.CustomComboBox cboDepartment;
        private CustomControls.CustomLabel lblDepartment;
    }
}