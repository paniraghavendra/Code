namespace TenderCareSystem.ReportForms
{
    partial class CartDumpingReportForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.grpOptions = new System.Windows.Forms.GroupBox();
            this.cboTodateMins = new CustomControls.CustomComboBox(this.components);
            this.cboTodateHrs = new CustomControls.CustomComboBox(this.components);
            this.dtpToDate = new CustomControls.CustomDateTimePicker(this.components);
            this.customLabel1 = new CustomControls.CustomLabel(this.components);
            this.cboFromDateTimeMins = new CustomControls.CustomComboBox(this.components);
            this.cboFromDateTimeHrs = new CustomControls.CustomComboBox(this.components);
            this.dtpFromDate = new CustomControls.CustomDateTimePicker(this.components);
            this.lblFromDate = new CustomControls.CustomLabel(this.components);
            this.grpButtons = new System.Windows.Forms.GroupBox();
            this.btnGenerateNewReport = new CustomControls.CustomButton(this.components);
            this.cmbFromAmPm = new CustomControls.CustomComboBox(this.components);
            this.cmbToAmPm = new CustomControls.CustomComboBox(this.components);
            this.panel1.SuspendLayout();
            this.grpOptions.SuspendLayout();
            this.grpButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.grpOptions);
            this.panel1.Controls.Add(this.grpButtons);
            this.panel1.Location = new System.Drawing.Point(12, 11);
            this.panel1.Margin = new System.Windows.Forms.Padding(4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(904, 212);
            this.panel1.TabIndex = 1;
            // 
            // grpOptions
            // 
            this.grpOptions.Controls.Add(this.cmbToAmPm);
            this.grpOptions.Controls.Add(this.cmbFromAmPm);
            this.grpOptions.Controls.Add(this.cboTodateMins);
            this.grpOptions.Controls.Add(this.cboTodateHrs);
            this.grpOptions.Controls.Add(this.dtpToDate);
            this.grpOptions.Controls.Add(this.customLabel1);
            this.grpOptions.Controls.Add(this.cboFromDateTimeMins);
            this.grpOptions.Controls.Add(this.cboFromDateTimeHrs);
            this.grpOptions.Controls.Add(this.dtpFromDate);
            this.grpOptions.Controls.Add(this.lblFromDate);
            this.grpOptions.Location = new System.Drawing.Point(11, 26);
            this.grpOptions.Margin = new System.Windows.Forms.Padding(4);
            this.grpOptions.Name = "grpOptions";
            this.grpOptions.Padding = new System.Windows.Forms.Padding(4);
            this.grpOptions.Size = new System.Drawing.Size(882, 100);
            this.grpOptions.TabIndex = 10;
            this.grpOptions.TabStop = false;
            // 
            // cboTodateMins
            // 
            this.cboTodateMins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTodateMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTodateMins.FormattingEnabled = true;
            this.cboTodateMins.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.cboTodateMins.Location = new System.Drawing.Point(737, 35);
            this.cboTodateMins.Margin = new System.Windows.Forms.Padding(4);
            this.cboTodateMins.Name = "cboTodateMins";
            this.cboTodateMins.Size = new System.Drawing.Size(56, 26);
            this.cboTodateMins.TabIndex = 40;
            // 
            // cboTodateHrs
            // 
            this.cboTodateHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTodateHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboTodateHrs.FormattingEnabled = true;
            this.cboTodateHrs.Location = new System.Drawing.Point(673, 35);
            this.cboTodateHrs.Margin = new System.Windows.Forms.Padding(4);
            this.cboTodateHrs.Name = "cboTodateHrs";
            this.cboTodateHrs.Size = new System.Drawing.Size(56, 26);
            this.cboTodateHrs.TabIndex = 39;
            // 
            // dtpToDate
            // 
            this.dtpToDate.CustomFormat = "MM/dd/yyyy";
            this.dtpToDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(542, 35);
            this.dtpToDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(121, 24);
            this.dtpToDate.TabIndex = 38;
            // 
            // customLabel1
            // 
            this.customLabel1.AutoSize = true;
            this.customLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.customLabel1.Location = new System.Drawing.Point(465, 38);
            this.customLabel1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.customLabel1.Name = "customLabel1";
            this.customLabel1.Size = new System.Drawing.Size(69, 18);
            this.customLabel1.TabIndex = 37;
            this.customLabel1.Text = "To Date :";
            // 
            // cboFromDateTimeMins
            // 
            this.cboFromDateTimeMins.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFromDateTimeMins.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboFromDateTimeMins.FormattingEnabled = true;
            this.cboFromDateTimeMins.Items.AddRange(new object[] {
            "00",
            "15",
            "30",
            "45"});
            this.cboFromDateTimeMins.Location = new System.Drawing.Point(297, 34);
            this.cboFromDateTimeMins.Margin = new System.Windows.Forms.Padding(4);
            this.cboFromDateTimeMins.Name = "cboFromDateTimeMins";
            this.cboFromDateTimeMins.Size = new System.Drawing.Size(56, 26);
            this.cboFromDateTimeMins.TabIndex = 36;
            // 
            // cboFromDateTimeHrs
            // 
            this.cboFromDateTimeHrs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFromDateTimeHrs.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cboFromDateTimeHrs.FormattingEnabled = true;
            this.cboFromDateTimeHrs.Location = new System.Drawing.Point(233, 34);
            this.cboFromDateTimeHrs.Margin = new System.Windows.Forms.Padding(4);
            this.cboFromDateTimeHrs.Name = "cboFromDateTimeHrs";
            this.cboFromDateTimeHrs.Size = new System.Drawing.Size(56, 26);
            this.cboFromDateTimeHrs.TabIndex = 35;
            // 
            // dtpFromDate
            // 
            this.dtpFromDate.CustomFormat = "MM/dd/yyyy";
            this.dtpFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpFromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFromDate.Location = new System.Drawing.Point(103, 34);
            this.dtpFromDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtpFromDate.Name = "dtpFromDate";
            this.dtpFromDate.Size = new System.Drawing.Size(121, 24);
            this.dtpFromDate.TabIndex = 20;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lblFromDate.Location = new System.Drawing.Point(8, 35);
            this.lblFromDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(87, 18);
            this.lblFromDate.TabIndex = 19;
            this.lblFromDate.Text = "From Date :";
            // 
            // grpButtons
            // 
            this.grpButtons.Controls.Add(this.btnGenerateNewReport);
            this.grpButtons.Location = new System.Drawing.Point(12, 133);
            this.grpButtons.Margin = new System.Windows.Forms.Padding(4);
            this.grpButtons.Name = "grpButtons";
            this.grpButtons.Padding = new System.Windows.Forms.Padding(4);
            this.grpButtons.Size = new System.Drawing.Size(881, 68);
            this.grpButtons.TabIndex = 11;
            this.grpButtons.TabStop = false;
            // 
            // btnGenerateNewReport
            // 
            this.btnGenerateNewReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.btnGenerateNewReport.Location = new System.Drawing.Point(311, 25);
            this.btnGenerateNewReport.Margin = new System.Windows.Forms.Padding(4);
            this.btnGenerateNewReport.Name = "btnGenerateNewReport";
            this.btnGenerateNewReport.Size = new System.Drawing.Size(163, 28);
            this.btnGenerateNewReport.TabIndex = 2;
            this.btnGenerateNewReport.Text = "Generate Report";
            this.btnGenerateNewReport.Click += new System.EventHandler(this.btnGenerateNewReport_Click);
            // 
            // cmbFromAmPm
            // 
            this.cmbFromAmPm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFromAmPm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmbFromAmPm.FormattingEnabled = true;
            this.cmbFromAmPm.Location = new System.Drawing.Point(361, 34);
            this.cmbFromAmPm.Margin = new System.Windows.Forms.Padding(4);
            this.cmbFromAmPm.Name = "cmbFromAmPm";
            this.cmbFromAmPm.Size = new System.Drawing.Size(56, 26);
            this.cmbFromAmPm.TabIndex = 41;
            // 
            // cmbToAmPm
            // 
            this.cmbToAmPm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbToAmPm.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.cmbToAmPm.FormattingEnabled = true;
            this.cmbToAmPm.Location = new System.Drawing.Point(801, 35);
            this.cmbToAmPm.Margin = new System.Windows.Forms.Padding(4);
            this.cmbToAmPm.Name = "cmbToAmPm";
            this.cmbToAmPm.Size = new System.Drawing.Size(56, 26);
            this.cmbToAmPm.TabIndex = 42;
            // 
            // CartDumpingReportForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(929, 229);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "CartDumpingReportForm";
            this.Text = "Soil Sort Cart Dumping By Hour Report";
            this.Load += new System.EventHandler(this.CartDumpingReportForm_Load);
            this.panel1.ResumeLayout(false);
            this.grpOptions.ResumeLayout(false);
            this.grpOptions.PerformLayout();
            this.grpButtons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.GroupBox grpOptions;
        private CustomControls.CustomDateTimePicker dtpFromDate;
        private CustomControls.CustomLabel lblFromDate;
        private System.Windows.Forms.GroupBox grpButtons;
        private CustomControls.CustomButton btnGenerateNewReport;
        private CustomControls.CustomComboBox cboFromDateTimeMins;
        private CustomControls.CustomComboBox cboFromDateTimeHrs;
        private CustomControls.CustomComboBox cboTodateMins;
        private CustomControls.CustomComboBox cboTodateHrs;
        private CustomControls.CustomDateTimePicker dtpToDate;
        private CustomControls.CustomLabel customLabel1;
        private CustomControls.CustomComboBox cmbToAmPm;
        private CustomControls.CustomComboBox cmbFromAmPm;

    }
}